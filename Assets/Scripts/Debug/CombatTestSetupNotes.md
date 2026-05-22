# CombatTest MVP Setup Notes

This project currently has script-side CombatTest MVP support, but no scene was edited automatically.

## Player object

Add these components to `Player`:

- `Rigidbody2D`
- `Collider2D`
- `PlayerController`
- `PlayerInputHandler`
- `PlayerMovement`
- `PlayerCombat`
- `PlayerDefense`
- `PlayerStats`
- `KnockbackHandler`
- `Hurtbox`
- `StatusEffectController`
- `AugmentManager`
- `AugmentEffectProcessor`
- `BuildTagTracker`

Child objects:

- `GroundCheck`: assign to `PlayerMovement.groundCheck`.
- `PlayerAttackHitbox`: add `Collider2D` with `Is Trigger`, add `Hitbox`, assign to `PlayerCombat.attackHitbox`.

## Enemy object

Add these components to `Enemy`:

- `Rigidbody2D`
- `Collider2D`
- `EnemyController`
- `EnemyAI`
- `EnemyCombat`
- `EnemyStats`
- `KnockbackHandler`
- `Hurtbox`
- `StatusEffectController`

Child object:

- `EnemyAttackHitbox`: add `Collider2D` with `Is Trigger`, add `Hitbox`, assign to `EnemyCombat.attackHitbox`.

## Ground

Create a `Ground` object with a 2D collider and assign its layer to `PlayerMovement.groundLayer`.

## Debug

Add `CombatDebugController` to an empty scene object.

- `F1`: toggle player invulnerable
- `F2`: spawn assigned enemy prefab
- `F3`: log current augment tag scores
- `F4`: give selected augment
- `F5`: log dummy augment offers

Create augment assets from `Create > Rogue Sword > Augments > Augment Definition`.
