using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BphAutoAim;

[BepInPlugin("tpnx.bph.autoaim", "Auto Aim", "1.4.0")] // x-release-please-version
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        new Harmony("tpnx.bph.autoaim").PatchAll(typeof(AimPatch));
        Log.LogInfo("Auto aim loaded. Own input pauses it, F8 toggles.");
    }
}

// Moves the game's own cursor: a boss hammer that can be parried, then boss totems, then frozen heroes, then booster packs, boxes, spells and ice cubes, then monsters invisible to heroes,
// then the monster closest to the tower.
[HarmonyPatch]
internal static class AimPatch
{
    static bool _enabled = true;
    const float PauseSeconds = 3f;
    const float StickDeadzone = 0.25f;
    const float MouseThreshold = 2f;

    // With a healing cursor, a hero below this share of health goes before the loot.
    const float BadlyHurt = 0.5f;

    // A nearly dead monster wins against a healthy one up to 1 / 0.35 (about 2.9) times closer.
    const float WoundedWeight = 0.35f;
    const float ConfirmSeconds = 1.5f;

    static float _confirmAt;
    static float _resumeAt;
    static bool _errorLogged;
    static bool _invisibleLogged;
    static bool _totemLogged;
    static Vector2? _target;

    [HarmonyPostfix, HarmonyPatch(typeof(InputHandler), nameof(InputHandler.Update))]
    static void Update(InputHandler __instance)
    {
        try
        {
            if (Keyboard.current?.f8Key.wasPressedThisFrame == true)
            {
                _enabled = !_enabled;
                Plugin.Logger.LogInfo($"Auto aim {(_enabled ? "on" : "off")}");
            }
            // The player wins: any own input pauses auto aim, so spells can be picked up and placed.
            if (PlayerIsActive()) _resumeAt = Time.unscaledTime + PauseSeconds;
            _target = _enabled && Time.unscaledTime >= _resumeAt ? FindTarget() : null;
            if (_enabled) ClickSpell();
            if (_target is Vector2 p) __instance.pointerPosition = p;
        }
        catch (Exception e)
        {
            _target = null;
            if (!_errorLogged) { _errorLogged = true; Plugin.Logger.LogError(e); }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(InputHandler), nameof(InputHandler.GetPointerPosition))]
    static void GetPointerPosition(ref Vector2 __result)
    {
        if (_target is Vector2 p) __result = p;
    }

    // Plays cards from the hand and accepts the "use this spell?" panel after a short delay.
    // Spells that sacrifice heroes are left to the player.
    static void ClickSpell()
    {
        var hand = ConsumableHandUI.Instance;
        if (hand == null) return;

        bool choosing = hand.choosePanel != null && hand.choosePanel.activeInHierarchy;
        CardInHandUI card = choosing ? hand._presentedChooseCard : null;
        var cards = hand._cards;
        if (!choosing && !hand._usingCard && !hand._chooseBusy && Monster.All.Count > 0)
            for (int i = 0; card == null && i < cards.Count; i++)
                if (cards[i] != null && !cards[i].IsBusy && cards[i].Definition?.RequiresSacrifice == false)
                    card = cards[i];

        if (card?.Definition == null || card.Definition.RequiresSacrifice || Time.unscaledTime < _resumeAt ||
            (choosing && hand._chooseResult != ConsumableHandUI.ChooseResult.None))
        {
            _confirmAt = 0f;
            return;
        }
        if (_confirmAt == 0f) _confirmAt = Time.unscaledTime + ConfirmSeconds;
        else if (Time.unscaledTime >= _confirmAt)
        {
            _confirmAt = 0f;
            Plugin.Logger.LogInfo($"Spell: click {card.Definition.name}");
            if (choosing) hand.OnChooseUseClicked();
            else hand.UseCard(card);
        }
    }

    static bool PlayerIsActive()
    {
        var pad = Gamepad.current;
        if (pad != null && (pad.leftStick.ReadValue().magnitude > StickDeadzone ||
                            pad.rightStick.ReadValue().magnitude > StickDeadzone ||
                            pad.dpad.ReadValue().magnitude > StickDeadzone ||
                            pad.buttonSouth.isPressed || pad.buttonEast.isPressed ||
                            pad.buttonWest.isPressed || pad.buttonNorth.isPressed ||
                            pad.leftShoulder.isPressed || pad.rightShoulder.isPressed ||
                            pad.leftTrigger.isPressed || pad.rightTrigger.isPressed))
            return true;
        var mouse = Mouse.current;
        return mouse != null && (mouse.delta.ReadValue().magnitude > MouseThreshold ||
                                 mouse.leftButton.isPressed || mouse.rightButton.isPressed);
    }

    // Screen position to aim at, or null to leave the cursor to the player.
    static Vector2? FindTarget()
    {
        var game = GameManager.Instance;
        var cam = Camera.main;
        if (game == null || cam == null || game.IsMainMenuOpen || game.IsStatsModeOpen || Time.timeScale == 0f)
            return null;

        Vector3 tower = WaveSpawner.GetTowerWorldPosition();
        Vector2? best = null;
        float bestDistance = float.MaxValue;

        // weight below 1 makes a target count as closer to the tower than it is.
        void Consider(Component c, float weight = 1f)
        {
            if (c == null || !c.gameObject.activeInHierarchy) return;
            Vector3 world = c.transform.position;
            Vector3 screen = cam.WorldToScreenPoint(world);
            if (screen.x < 0 || screen.y < 0 || screen.x > Screen.width || screen.y > Screen.height) return;
            float distance = ((Vector2)(world - tower)).magnitude * weight;
            if (distance >= bestDistance) return;
            bestDistance = distance;
            best = new Vector2(screen.x, screen.y);
        }

        // A boss's returning hammer can only be parried for a moment, so it beats everything else.
        var hammers = BossHammer.All;
        for (int i = 0; i < hammers.Count; i++)
            if (hammers[i] != null && !hammers[i].IsParried && hammers[i].IsInParryWindow) Consider(hammers[i]);
        if (best != null) return best;

        // Boss totems make their boss immune, so they go before everything else.
        var totems = BossTotem.All;
        for (int i = 0; i < totems.Count; i++)
            if (totems[i] != null && !totems[i].IsDestroyed) Consider(totems[i]);
        var groundTotems = BossGroundTotem.All;
        for (int i = 0; i < groundTotems.Count; i++)
            if (groundTotems[i] != null && groundTotems[i].BeamLinked) Consider(groundTotems[i]);
        if (best != null)
        {
            if (!_totemLogged) { _totemLogged = true; Plugin.Logger.LogInfo($"Totems: {totems.Count} boss, {groundTotems.Count} ground"); }
            return best;
        }

        // A hero frozen in an ice cube cannot fight until the cube is broken.
        var cubes = IceCube.All;
        for (int i = 0; i < cubes.Count; i++)
            if (cubes[i] != null && cubes[i].CanBeHit && !cubes[i].IsBroken && cubes[i]._heldHero != null) Consider(cubes[i]);
        if (best != null) return best;

        // The healing cursor (nature realm) heals the heroes under it: the most hurt one counts.
        Hero hurt = null;
        float health = 1f;
        if (CursorDamagePerSecond.IsHealingCursor)
        {
            var heroes = Hero.All;
            for (int i = 0; i < heroes.Count; i++)
            {
                var h = heroes[i];
                if (h == null || h.IsDying || h.CurrentHP <= 0f || h.MaxHP <= 0f || h.CurrentHP / h.MaxHP >= health) continue;
                health = h.CurrentHP / h.MaxHP;
                hurt = h;
            }
            if (health < BadlyHurt) Consider(hurt);
            if (best != null) return best;
        }

        var packs = BoosterPack.All;
        for (int i = 0; i < packs.Count; i++)
            if (packs[i] != null && !packs[i].IsOpened && !packs[i].IsDestroyedByMonsters) Consider(packs[i]);
        var boxes = BoosterBox.All;
        for (int i = 0; i < boxes.Count; i++)
            if (boxes[i] != null && !boxes[i]._opening && !boxes[i].IsDestroyedByMonsters) Consider(boxes[i]);
        // Spells lying on the table are opened by cursor damage, like packs.
        var spells = Consumable.All;
        for (int i = 0; i < spells.Count; i++)
            if (spells[i] != null && !spells[i]._opened) Consider(spells[i]);
        // Spell books (tomes) lie on the field and open the same way.
        var tomes = Tome.All;
        for (int i = 0; i < tomes.Count; i++)
            if (tomes[i] != null && !tomes[i].IsOpenedOrDestroyed) Consider(tomes[i]);
        // Ice cubes without a hero break the same way.
        for (int i = 0; i < cubes.Count; i++)
            if (cubes[i] != null && cubes[i].CanBeHit && !cubes[i].IsBroken) Consider(cubes[i]);
        // No check for a running wave: the game does not flag every fight as one.
        if (best != null) return best;

        Consider(hurt);
        if (best != null) return best;

        // Monsters the heroes cannot see (bandits) can only be hit by the cursor, so they go first.
        var monsters = Monster.All;
        for (int pass = 0; pass < 2 && best == null; pass++)
            for (int i = 0; i < monsters.Count; i++)
            {
                var m = monsters[i];
                if (m == null || m.IsDying || m.CurrentHP <= 0f) continue;
                // The game may also count an invisible monster as absent from combat; the cursor still hits it.
                bool invisible = m.IsInvisibleToHeroes;
                if (pass == 0 ? !invisible : m.IsAbsentFromCombat) continue;
                if (invisible && !_invisibleLogged)
                {
                    _invisibleLogged = true;
                    Plugin.Logger.LogInfo($"Invisible monster: {m.name}, absent from combat: {m.IsAbsentFromCombat}");
                }
                Consider(m, Mathf.Lerp(WoundedWeight, 1f, m.CurrentHpNormalized));
            }
        return best;
    }
}
