# Playable Scene Flow Setup Notes

## Recommended automated setup

1. Open the Unity project and wait for scripts to compile.
2. Run `Tools > Rogue Sword > Build Playable Scene Flow`.
3. The builder opens `Assets/Scenes/Title.unity`. Press Play from there.

The builder creates `Title`, `Game`, and `GameOver` scenes, configures them in that Build Settings
order, and creates the Player, Enemy, progression, and augment selection systems in `Game`.
Re-running the menu asks before replacing the generated scene flow.

CombatTest feedback included by the builder:

- Real-time Player and nearest Enemy health bars
- Warrior asset sword animation and a cyan parry stance
- Enemy attack telegraph and lunge motion
- Slash, hit, dash, parry, death, and Shock particles
- Runtime-generated combat sound effects with no external audio assets
- Imported Warrior Free Asset Player animation, with the generated swordswoman as a fallback
- Tiny Platformer forest background layers and grass ground tiles
- Tiny Platformer Enemy_01 idle, walk, hit, and death sprite animations
- Level and experience progress bar beneath Player health
- Three augment choices on every level-up (`1`, `2`, `3`)
- Automatic replacement Enemy spawn after each kill

Game progression is intentionally tuned for rapid verification: each standard Enemy grants
enough experience for one level, so every kill immediately opens an augment choice.

Generated test assets:

- `Assets/Prefabs/Test/Enemy_CombatTest.prefab`
- `Assets/ScriptableObjects/Augments/Test/Test_BasicAttackPower.asset`
- `Assets/ScriptableObjects/Augments/Test/Test_BasicAttackShock.asset`
- `Assets/ScriptableObjects/Augments/Test/Test_ParryShock.asset`
- `Assets/ScriptableObjects/Augments/Test/Test_DashBonus.asset`
- `Assets/ScriptableObjects/Augments/Test/Test_SurvivalDefense.asset`

The sections below remain as a manual fallback.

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
