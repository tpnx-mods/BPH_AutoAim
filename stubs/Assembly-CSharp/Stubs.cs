// Signatures of the game members the plugin uses, nothing else. The game loads its own assembly.
using Il2CppSystem.Collections.Generic;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public Vector2 pointerPosition { get => throw null; set => throw null; }
    public void Update() => throw null;
    public Vector2 GetPointerPosition() => throw null;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance => throw null;
    public bool IsMainMenuOpen => throw null;
    public bool IsStatsModeOpen => throw null;
    public bool IsSurviveGameplayActive => throw null;
}

public class WaveSpawner : MonoBehaviour
{
    public static Vector3 GetTowerWorldPosition() => throw null;
}

public class BoosterPack : MonoBehaviour
{
    public static List<BoosterPack> All => throw null;
    public bool IsOpened => throw null;
    public bool IsDestroyedByMonsters => throw null;
}

public class BoosterBox : MonoBehaviour
{
    public static List<BoosterBox> All => throw null;
    public bool _opening => throw null;
    public bool IsDestroyedByMonsters => throw null;
}

public class Consumable : MonoBehaviour
{
    public static List<Consumable> All => throw null;
    public bool _opened => throw null;
}

public class Tome : MonoBehaviour
{
    public static List<Tome> All => throw null;
    public bool IsOpenedOrDestroyed => throw null;
}

public class Monster : MonoBehaviour
{
    public static List<Monster> All => throw null;
    public bool IsDying => throw null;
    public bool IsAbsentFromCombat => throw null;
    public bool IsInvisibleToHeroes => throw null;
    public float CurrentHP => throw null;
    public float CurrentHpNormalized => throw null;
}

public class ConsumableData : ScriptableObject
{
    public bool RequiresSacrifice => throw null;
}

public class CardInHandUI : MonoBehaviour
{
    public ConsumableData Definition => throw null;
    public bool IsBusy => throw null;
}

public class ConsumableHandUI : MonoBehaviour
{
    public enum ChooseResult { None = 0, Use = 1, Skip = 2 }

    public static ConsumableHandUI Instance => throw null;
    public GameObject choosePanel => throw null;
    public CardInHandUI _presentedChooseCard => throw null;
    public List<CardInHandUI> _cards => throw null;
    public bool _usingCard => throw null;
    public bool _chooseBusy => throw null;
    public ChooseResult _chooseResult => throw null;
    public void UseCard(CardInHandUI card) => throw null;
    public void OnChooseUseClicked() => throw null;
}

public class BossHammer : MonoBehaviour
{
    public static List<BossHammer> All => throw null;
    public bool IsParried => throw null;
    public bool IsInParryWindow => throw null;
}

public class BossTotem : MonoBehaviour
{
    public static List<BossTotem> All => throw null;
    public bool IsDestroyed => throw null;
}

public class BossGroundTotem : MonoBehaviour
{
    public static List<BossGroundTotem> All => throw null;
    public bool BeamLinked => throw null;
}

public class Hero : MonoBehaviour
{
    public static List<Hero> All => throw null;
    public bool IsDying => throw null;
    public float CurrentHP => throw null;
    public float MaxHP => throw null;
}

public class IceCube : MonoBehaviour
{
    public static List<IceCube> All => throw null;
    public bool CanBeHit => throw null;
    public bool IsBroken => throw null;
    public Hero _heldHero => throw null;
}

public class CursorDamagePerSecond : MonoBehaviour
{
    public static bool IsHealingCursor => throw null;
}
