# Veil — Shared Contracts (`Veil.Core`)

> **FROZEN SURFACE.** Everything in this document is a locked contract. All other
> agents (Player, Combat, Wardens, Progression) code *against* these signatures.
> Do not change names, parameters, return types, or field sets. Additive-only
> changes (new enum members appended at the end, new interfaces) are allowed only
> with team sign-off. Behaviour inside `HealthComponent` may evolve; its public
> API may not.
>
> Namespace for all of the below: **`Veil.Core`**

---

## Enums

### `DamageType`
```csharp
public enum DamageType
{
    Physical = 0,
}
```
Append-only. Never reorder or remove (serialized as int).

---

## Structs

### `DamageInfo` *(readonly struct)*
```csharp
public readonly struct DamageInfo
{
    public readonly float      Amount;    // raw damage before mitigation
    public readonly DamageType Type;      // damage category
    public readonly Vector3    HitPoint;  // world-space impact point
    public readonly GameObject Source;    // originator (may be null)
    public readonly bool       IsHeavy;   // heavy attack flag

    public DamageInfo(float amount, DamageType type, Vector3 hitPoint, GameObject source, bool isHeavy);
}
```
Passed to `IDamageable.TakeDamage` by `in` reference.

---

## Plain data

### `PlayerStats` *(plain C# class, `[Serializable]`)*
```csharp
public class PlayerStats
{
    public float MaxHealth;    // default 100
    public float AttackPower;  // default 10
    public float Defense;      // default 0
    public float MaxStamina;   // default 100

    public PlayerStats();                                                  // sensible defaults
    public PlayerStats(float maxHealth, float attackPower, float defense, float maxStamina);
}
```

---

## Interfaces

### `IDamageable`
```csharp
public interface IDamageable
{
    void TakeDamage(in DamageInfo info);
    bool IsAlive { get; }
}
```

### `IStaggerable`
```csharp
public interface IStaggerable
{
    void ApplyStagger(float amount);
}
```

### `IStatsProvider`
```csharp
public interface IStatsProvider
{
    PlayerStats CurrentStats { get; }     // live snapshot, read-only to consumers
    event System.Action OnStatsChanged;   // raised on any stat change
}
```

---

## ScriptableObject event channels

### `VoidEventChannelSO`  *(menu: `Veil/Events/Void Event Channel`)*
```csharp
public class VoidEventChannelSO : ScriptableObject
{
    public event Action OnEventRaised;
    public void RaiseEvent();
}
```

### `WardenEventChannelSO`  *(menu: `Veil/Events/Warden Event Channel`)*
```csharp
public class WardenEventChannelSO : ScriptableObject
{
    public event Action<string> OnEventRaised;   // payload = warden id
    public void RaiseEvent(string wardenId);
}
```

---

## Concrete shared component

### `HealthComponent : MonoBehaviour, IDamageable, IStaggerable`
Functional. Used by **both** the player and the Wardens.
```csharp
public class HealthComponent : MonoBehaviour, IDamageable, IStaggerable
{
    // --- locked public API ---
    public float CurrentHealth { get; }      // clamped [0, MaxHealth]
    public float MaxHealth     { get; }
    public bool  IsAlive       { get; }      // CurrentHealth > 0

    public event Action        OnDeath;      // fired once when health hits 0
    public event Action<float> OnDamaged;    // fired on non-fatal hit; arg = amount dealt

    public void Initialize(float maxHealth); // reset to full health at given max
    public void TakeDamage(in DamageInfo info);
    public void ApplyStagger(float amount);  // entry point only; logic owned by Combat
}
```
**Behaviour today:** `TakeDamage` subtracts `Amount` (clamped ≥ 0), clamps health to
zero, fires `OnDeath` once at 0 or `OnDamaged` otherwise; ignores hits when already
dead. `ApplyStagger` is a safe no-op stub pending the Combat agent. Defense
mitigation is intentionally **not** applied here yet — the Combat layer decides how
`PlayerStats.Defense` folds into `DamageInfo.Amount` before calling `TakeDamage`.

---

## Who implements / who consumes

| Contract              | Implemented by                                  | Consumed by                                                        |
|-----------------------|-------------------------------------------------|-------------------------------------------------------------------|
| `DamageType`          | — (enum)                                         | Combat (authoring hits), anyone building `DamageInfo`             |
| `DamageInfo`          | — (struct)                                       | Combat (produces), `HealthComponent`/`IDamageable` (consumes)     |
| `IDamageable`         | `HealthComponent`                               | Combat (hitboxes/weapons apply damage), Wardens AI                |
| `IStaggerable`        | `HealthComponent`                               | Combat (poise/stagger application)                                |
| `PlayerStats`         | — (data, owned by an `IStatsProvider`)          | Combat (reads Attack/Defense), Player UI, Progression             |
| `IStatsProvider`      | Player stats holder, Warden stats holder        | Combat, Progression, UI (subscribe to `OnStatsChanged`)           |
| `VoidEventChannelSO`  | — (SO asset instances)                          | Any system needing decoupled fire-and-forget signals             |
| `WardenEventChannelSO`| — (SO asset instances)                          | Wardens (raise lifecycle), Progression/UI/audio (listen by id)    |
| `HealthComponent`     | itself (`MonoBehaviour`)                         | Player (on player root), Wardens (on each warden), Combat (damage)|

### Producer → consumer flow (damage)
```
Combat weapon/hitbox
   ├─ reads attacker PlayerStats via IStatsProvider (AttackPower)
   ├─ reads target  PlayerStats via IStatsProvider (Defense)  → folds mitigation
   ├─ builds DamageInfo(amount, DamageType.Physical, hitPoint, source, isHeavy)
   └─ calls IDamageable.TakeDamage(in info)  → HealthComponent
            ├─ OnDamaged(amount)  → UI / hit reactions / audio
            └─ OnDeath()          → Wardens (raise WardenEventChannelSO), Progression, FX
```
