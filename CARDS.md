# Straftat Rounds Mod — Cards & Implementation Status

Audit of all 46 cards defined in `UpgradeDatabase` ([Plugin.cs](file:///c:/Dev/StraftatRM/Plugin.cs)).

## Summary

| Status | Count |
| :--- | :---: |
| `[TESTED]` | 7 |
| `[IMPLEMENTED]` | 33 |
| `[PARTIAL/STUB]` | 3 |
| `[UNIMPLEMENTED]` | 3 |
| **Total** | **46** |

---

## Damage (11)

- **#4 TRIGGER HAPPY** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* +50% Fire Rate.
  - *Hook:* `fireRateBonusPercent` applied in `WeaponStatPatch` (`Weapon.WeaponUpdate`).
- **#5 HEAVY BARREL** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* +50% Weapon Damage.
  - *Hook:* `damageBonusPercent` applied in `WeaponStatPatch` (`Weapon.WeaponUpdate`).
- **#8 SURGEON** (`MediumRare`) — `[PARTIAL/STUB]`
  - *Description:* +50% Melee Damage, -50% Recoil and Spread.
  - *Hook:* `recoilBonusPercent` is applied in `WeaponStatPatch`. `meleeDamageBonusPercent` is incremented in `ProcessUpgrade` but never read anywhere.
- **#10 SPRAY 'N PRAY** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* +60% Fire Rate, +100% Recoil and Spread.
  - *Hook:* `fireRateMultiplier` (`* 1.60f`) and `recoilMultiplier` (`* 2.0f`) applied in `WeaponStatPatch`.
- **#13 GLASS CANNON** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* -50% Max Health, +100% Weapon Damage.
  - *Hook:* `maxHealthBonusPercent` applied in `ApplyStatsToBody`; `damageBonusPercent` applied in `WeaponStatPatch`.
- **#14 TASTE OF BLOOD** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* Dealing damage increases Move Speed and Fire Rate by 50% for 4s.
  - *Hook:* Timer set in `AttackerEffectsPatch` (`PlayerHealth.sync___set_value_health`), ticked in `FreezePlayerPatch`, and applied in `ApplyStatsToBody` & `WeaponStatPatch`.
- **#23 LAST STAND** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* +50% Move Speed and Fire Rate when below 25% Max HP.
  - *Hook:* `lastStandStacks` checked in `ApplyStatsToBody` (speed) and `WeaponStatPatch` (fire rate).
- **#27 SPEED DEMON** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* Deal bonus damage based on how fast you move (Works above 10 speed).
  - *Hook:* `speedDemonStacks` applied in `WeaponStatPatch` when `currentSpeed > 10f`.
- **#32 DEMONIC PACT** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* +100% Damage, but lose 5% base HP every second.
  - *Hook:* `damageMultiplier` applied in `WeaponStatPatch`; HP drain (`0.4f`/sec per stack on 8 HP base) ticked server-side in `FreezePlayerPatch` (`FirstPersonController.Update`).
- **#35 TOM CLANCY** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* +35% Damage when leaning.
  - *Hook:* `tomClancyStacks` applied in `WeaponStatPatch` when `playerController.isLeaning`.
- **#46 SNIPER** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* +60% Damage when standing perfectly still.
  - *Hook:* `sniperDamageMultiplier` applied in `WeaponStatPatch` when `currentSpeed < 0.1f`.

---

## Defense (8)

- **#2 TANK** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* +50% Max Health.
  - *Hook:* `maxHealthBonusPercent` applied to `PlayerHealth.fullHealth` in `ApplyStatsToBody`.
- **#11 JUGGERNAUT** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* +125% Max Health, -25% Movement Speed, -30% Damage.
  - *Hook:* Applied in `ApplyStatsToBody` (health, speed) and `WeaponStatPatch` (damage).
- **#15 LEAD BOOTS** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* Jump height halved. Take half knockback. +50% Max Health.
  - *Hook:* `leadBootsUpgrades` halves jump force in `ApplyStatsToBody` and knockback in `KnockbackPatch` (`PlayerHealth.AddForce`); health applied in `ApplyStatsToBody`.
- **#17 TITANIC PACT** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* +200% Health. 150% max health is divided among enemies.
  - *Hook:* `ProcessUpgrade` adds `+2.0f` to self and splits `+1.50f` among other players in `LobbyStats`; applied in `ApplyStatsToBody`.
- **#19 BUBBLE WRAP** (`Rare`) — `[PARTIAL/STUB]`
  - *Description:* Take +50% Knockback and -25% Explosive Damage.
  - *Hook:* `knockbackTakenPercent` is applied in `KnockbackPatch`. `explosiveDamageTakenPercent` is only factored into `Plugin.TriggerCustomExplosion` (mod-spawned explosions) and is not hooked into native game explosions.
- **#25 STALWART DEFENDER** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* +100% Max Health, -25% Damage.
  - *Hook:* Applied in `ApplyStatsToBody` (health) and `WeaponStatPatch` (damage).
- **#29 PLATE ARMOR** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* First instance of damage you take each round is nullified.
  - *Hook:* Reset per round in `RespawnResetPatch`; damage nullified in `DamageInterceptPatch.Prefix` (`PlayerHealth.sync___set_value_health`).
- **#33 PHOENIX** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* Respawn once on death with 40% Max HP (3s delay).
  - *Hook:* Reset per round in `RespawnResetPatch`; lethal damage intercepted in `DamageInterceptPatch.Prefix` -> `Plugin.PhoenixReviveSequence`.

---

## Movement (7)

- **#3 MOBILE** (`Rare`) — `[TESTED]`
  - *Description:* +25% Movement Speed & +1 Wall Jump.
  - *Hook:* `speedMultiplier` (`* 1.25f`) and `extraWallJumps` applied in `ApplyStatsToBody`, `PlayerPickupWallJumpPatch`, and `WeaponStatPatch`.
- **#6 FEATHERWEIGHT** (`MediumRare`) — `[TESTED]`
  - *Description:* Increased Jump Height & +1 Wall Jump.
  - *Hook:* `jumpMultiplier` (`* 1.40f`) applied in `ApplyStatsToBody`; `extraWallJumps` applied in `ApplyStatsToBody`, `PlayerPickupWallJumpPatch` (`PlayerPickup.Update`), and `WeaponStatPatch` (`Weapon.WeaponUpdate`) so unarmed/weapon updates don't overwrite it.
- **#12 RABBIT** (`MediumRare`) — `[TESTED]`
  - *Description:* -50% Max Health, +60% Movement Speed.
  - *Hook:* Applied in `ApplyStatsToBody`.
- **#24 GOBLIN** (`GigaRare`) — `[TESTED]`
  - *Description:* After crouch walking for 3s: +200% Move Speed, +25% Damage & Fire Rate.
  - *Hook:* `goblinCrouchTimer` ticked while crouch-walking (not sliding) in `FreezePlayerPatch`; `IsGoblinActive` (`>= 3s`, crouched, not sliding) applied in `ApplyStatsToBody` (`* 3.0f` speed) and `WeaponStatPatch` (`* 1.25f` damage & fire rate).
- **#26 SHADOW ASSASSIN** (`UltraRare`) — `[TESTED]`
  - *Description:* On kill: Go invisible and gain +100% Move Speed for 5s.
  - *Hook:* Timer (`5f * stacks`) added in `KillerEffectsPatch` (`GameManager.PlayerDied`), synced via `RPC_SyncShadowAssassinTimer`, ticked in `HandleUpdate`, speed (`* 2.0f`) applied in `ApplyStatsToBody`, and ~1.5% opacity cloak applied in `UpdateShadowAssassinVisuals`.
- **#34 PREDATOR** (`UltraRare`) — `[TESTED]`
  - *Description:* 15s into the round: +20% Move Speed & Enemy Outlines.
  - *Hook:* Speed bonus (`+20%` per stack) applied in `ApplyStatsToBody` when `roundTimer > 15f`; screen fades to grayscale via `colorGrading.saturation`, red enemy X-ray silhouettes render over grayscale via `PredatorOverlayCamera`, and a random Rengar voiceline (`predator_listen.ogg` / `predator_focus.ogg`) broadcasts to all players via `RPC_PlayPredatorVoice`.
- **#37 HEAD START** (`MediumRare`) — `[TESTED]`
  - *Description:* +50% Move Speed for the first 10s of the round.
  - *Hook:* `headStartStacks` (`* 1.50f`) applied in `ApplyStatsToBody` when `roundTimer <= 10f`.

---

## Explosives (5)

- **#18 REACTIVE ARMOR** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* +40% Max Health. Taking damage has a chance to explode (Slows you by 50% for 2s).
  - *Hook:* Health in `ApplyStatsToBody`; explosion (`4f` damage) and `reactiveArmorSlowTimer` triggered in `DamageInterceptPatch.Postfix`, slow applied in `ApplyStatsToBody`.
- **#20 ROCKET JUMP** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* Jumping has a chance to shoot a rocket straight down.
  - *Hook:* Hooked via `JumpTranspilerPatch` (`FirstPersonController.Jump`) -> `ExecuteJumpUpgrades` -> `RPC_TriggerJumpExplosives` (30% chance to spawn a downward dummy grenade with a 3s fuse).
- **#28 BOMBARDMENT** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* Jumping throws a grenade in a random direction.
  - *Hook:* Hooked via `JumpTranspilerPatch` -> `ExecuteJumpUpgrades` -> `RPC_TriggerJumpExplosives` (spawns a dummy grenade in a random direction with a 3s fuse).
- **#30 MINE LAYER** (`GigaRare`) — `[UNIMPLEMENTED]`
  - *Description:* Chance to lay a proximity mine when sliding.
  - *Hook:* `mineLayerStacks` is incremented in `ProcessUpgrade` but never read anywhere.
- **#31 EXPLOSIVE BULLETS** (`UltraRare`) — `[UNIMPLEMENTED]`
  - *Description:* Shooting has a chance to throw a grenade.
  - *Hook:* `explosiveBulletsStacks` is incremented in `ProcessUpgrade` but never read anywhere.

---

## StartingWeapon (8)

All cards in this category set `startingWeaponPrefab` and `startingWeaponStacks`, which are spawned server-side at round start in `DelayRoundStartPatch.HandleRoundStartSequence` and equipped locally via `RPC_SetPendingWeapon` + `FreezePlayerPatch`.

- **#38 LOADOUT: TASER** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with a Taser. (`Taser`)
- **#39 LOADOUT: STUN GRENADE** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with Stun Grenades. (`StunGrenade`)
- **#40 LOADOUT: STUN MINE** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with Stun Mines. (`StunMine`)
- **#41 LOADOUT: PROPELLER** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with a Propeller. (`Propeller`, 10 ammo per stack)
- **#42 LOADOUT: CLAYMORE** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with Claymores. (`Claymore`)
- **#43 LOADOUT: AP MINE** (`MediumRare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with AP Mines. (`APMine`)
- **#44 LOADOUT: PROXIMITY MINE** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* Start the round with Proximity Mines. (`ProximityMine`)
- **#45 LOADOUT: SUICIDE BOMBER** (`GigaRare`) — `[PARTIAL/STUB]`
  - *Description:* Start with a Gland Grenade that deals 75% less self-damage.
  - *Hook:* Spawns `GlandGrenade` at round start, **but the 75% self-damage reduction is not implemented.**

---

## Support (7)

- **#1 TRIUMPH** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* Heal 100 HP on kill.
  - *Hook:* `triumphStacks` applied in `KillerEffectsPatch` (`GameManager.PlayerDied`).
- **#7 EXTRA SUPPLIES** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* +50% Starting Ammo.
  - *Hook:* `ammoBonusPercent` applied server-side once per weapon instance in `WeaponStatPatch`.
- **#9 VAMPIRE** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* Lifesteal: Heal 20% of damage dealt.
  - *Hook:* `lifestealPercent` applied in `AttackerEffectsPatch` (`PlayerHealth.sync___set_value_health`).
- **#16 SCAVENGER** (`Rare`) — `[IMPLEMENTED]`
  - *Description:* Heal 25 HP when picking up a map weapon.
  - *Hook:* `scavengerHeal` applied in `ScavengerPickupPatch` (`PlayerPickup.RpcLogic___SetObjectInHandServer_46969756`).
- **#21 QUICK HANDS** (`MediumRare`) — `[UNIMPLEMENTED]`
  - *Description:* +50% Melee Attack Speed.
  - *Hook:* `meleeSpeedBonusPercent` is incremented in `ProcessUpgrade` but never read anywhere.
- **#22 FREEZING STRIKES** (`GigaRare`) — `[IMPLEMENTED]`
  - *Description:* Attacks slow enemies for 2s (x0.75 Move Speed).
  - *Hook:* `frozenTimer` set in `AttackerEffectsPatch`, ticked in `FreezePlayerPatch`, and `0.75f` speed multiplier applied in `ApplyStatsToBody`.
- **#36 GROWING POWER** (`UltraRare`) — `[IMPLEMENTED]`
  - *Description:* Every 8s, gain a stacking 15% Damage, Move Speed, and Fire Rate.
  - *Hook:* Timer/stacks updated in `FreezePlayerPatch`, reset in `RespawnResetPatch`, and applied in `ApplyStatsToBody` (speed) & `WeaponStatPatch` (damage, fire rate).
