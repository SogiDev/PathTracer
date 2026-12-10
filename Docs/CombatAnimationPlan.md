# Combat Animation Plan: Override Clips, Not Controllers

Goal: three combat states (Hand To Hand, Weapon, Ability), each with a Flight version. Ability Combat is built first.

## Problem with the current approach

`PlayerCombatManager` assigns `animator.runtimeAnimatorController = hit.animatorOV` on every hit (PlayerCombatManager.cs:103).
Assigning a controller rebuilds the animator:
- The state machine resets to its default state (one-frame pop out of locomotion or flight).
- Layer weights and transitions restart.
- It needs one AnimatorOverrideController asset per combo hit per mode; with 3 modes plus flight variants that is dozens of assets.

## Recommendation: override the clips

1. Keep ONE controller on the prefab. Give it a state machine per combat mode, selected by an int parameter `CombatMode` (Hand, Weapon, Ability). Each mode's attack state uses a placeholder clip, e.g. `Attack_A` and `Attack_B`.
2. In `Awake`, create one runtime `new AnimatorOverrideController(baseController)` and assign it once. Never reassign it.
3. Before an attack, write only that attack's clip into the placeholder slot. Cache the override list so it does not allocate per hit:

```csharp
overrides[slotIndex] = new(placeholderClip, attack.clip);
runtimeOverride.ApplyOverrides(overrides);
animator.SetTrigger(attackHash);
```

4. Alternate between the A and B slots on consecutive hits. Swapping the clip of the state that is currently playing causes a snap; alternating means you always overwrite the slot that is not playing.
5. Change `AttackSO` to hold clips (plus damage and timing) instead of an `animatorOV`. A full controller override is only worth it when the whole state graph changes (e.g. a transformation).

## Mapping to the four systems

- **Ability Combat:** the ability's `AttackSO` supplies the clip; an `Ability` state in the controller plays it. Overrides are per clip, so any number of abilities share one state.
- **Weapon Combat:** already driven by `WeaponObject.combo`; it just stops swapping controllers.
- **Flight variants:** a Flight Layer already exists. Give flight its own placeholder slots (`FlightAttack_A/B`) and select them from `IsFlying`. To keep flying while attacking, put the attack on an upper-body avatar-mask layer instead.
- **Code structure:** a small `CombatMode` base class (`HandMode`, `WeaponMode`, `AbilityMode`, flight as a flag or subclass) with `TryAttack()`, `Enter()`, `Exit()`. The combat manager delegates to the active mode, so `PlayerCombatManager.AttackTarget` does not grow into one big branch.

## Build order

1. Runtime override + slot-swapping helper (single AnimatorOverrideController, cached override list, A/B alternation).
2. `AttackSO` change: clips instead of `animatorOV`.
3. Ability mode on top of that.
4. Move Hand and Weapon modes onto the same helper.
5. Flight variants.
