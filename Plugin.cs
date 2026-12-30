using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using FishNet;
using FishNet.Connection;
using FishNet.Object; 
using MyceliumNetworking;
using System.Linq;
using TMPro;

namespace StraftatRoundsMod
{
    public enum CardRarity { Rare, MediumRare, GigaRare, UltraRare }
    public enum CardCategory { Damage, Defense, Movement, Explosives, StartingWeapon, Support }

    public class UpgradeData
    {
        public string Title;
        public string Description;
        public CardRarity Rarity;
        public CardCategory Category;

        public UpgradeData(string title, string description, CardRarity rarity, CardCategory category)
        {
            Title = title; Description = description; Rarity = rarity; Category = category;
        }
    }

    public class StraftatPlayerStats
    {
        public float maxHealthBonusPercent = 0.0f;
        public float speedBonusPercent = 0.0f;
        public float damageBonusPercent = 0.0f;
        public float fireRateBonusPercent = 0.0f;
        public float reloadSpeedBonusPercent = 0.0f;
        public float meleeSpeedBonusPercent = 0.0f;
        public float meleeDamageBonusPercent = 0.0f;
        
        public float jumpBonusPercent = 0.0f;
        public float recoilBonusPercent = 0.0f;
        public float ammoBonusPercent = 0.0f;
        public float knockbackTakenPercent = 0.0f;
        public float explosiveDamageTakenPercent = 0.0f;
        public float headshotBonusPercent = 0.0f;
        public float sniperDamageBonusPercent = 0.0f;
        public float runAndGunDamageBonusPercent = 0.0f;
        public float lifestealPercent = 0.0f;

        public int extraWallJumps = 0;
        public int triumphStacks = 0;
        public int plateArmorUpgrades = 0;
        public int plateArmorActive = 0;
        public int leadBootsUpgrades = 0;
        public int phoenixUpgrades = 0;
        public int phoenixActive = 0;
        public int startingWeaponStacks = 0;
        public string startingWeaponPrefab = "";
        public float scavengerHeal = 0f;

        // Weapon spawning trackers
        public bool startingWeaponSpawned = false;
        public int pendingWeaponNetId = -1;
        public bool isWaitingForSpawnLog = false;

        public int reactiveArmorStacks = 0;
        public int rocketJumpStacks = 0;
        public int freezingStrikesStacks = 0; // Replaced Icy Bullets
        public int lastStandStacks = 0;
        public int goblinStacks = 0;
        public int shadowAssassinStacks = 0;
        public int speedDemonStacks = 0;
        public int bombardmentStacks = 0;
        public int mineLayerStacks = 0;
        public int explosiveBulletsStacks = 0;
        public int demonicPactStacks = 0;
        public int predatorStacks = 0;
        public int tomClancyStacks = 0;
        public int growingPowerUpgrades = 0;
        public int headStartStacks = 0;
        public int tasteOfBloodUpgrades = 0;

        public float tasteOfBloodTimer = 0f;
        public float shadowAssassinTimer = 0f;
        public float growingPowerTimer = 0f;
        public float frozenTimer = 0f; // Freezing Strikes Timer
        public float reactiveArmorSlowTimer = 0f; // Reactive Armor self-slow
        public int growingPowerStacks = 0;
        public float roundTimer = 0f;

        public bool baseStatsRecorded = false;
        public float baseWalkSpeed;
        public float baseSprintSpeed;
        public float baseCrouchSpeed;
        public float baseJumpForce;
    }

    public class WeaponBaseStats
    {
        public float timeBetweenFire;
        public float damage;
        public float headMultiplier;
        public float minSpread;
        public float maxSpread;
        public Vector3 recoil;
        public bool ammoBuffed;
    }

    public class ModCoroutineHost : MonoBehaviour
    {
        private static ModCoroutineHost _instance;
        public static ModCoroutineHost Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject go = new GameObject("StraftatModCoroutineHost");
                    DontDestroyOnLoad(go);
                    _instance = go.AddComponent<ModCoroutineHost>();
                }
                return _instance;
            }
        }
    }

    [BepInDependency("RugbugRedfern.MyceliumNetworking")]
    [BepInPlugin("com.yourname.straftatroundsmod", "Straftat Rounds Mod", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance = null!;
        public const uint MOD_ID = 8675309;

        // Exposed global Logger
        public static new BepInEx.Logging.ManualLogSource Logger = null!;

        public static int draftsPending = 0;
        public static bool iAmTheLoser = false;
        public static bool isFirstRound = true;
        
        public static GameObject? currentUpgradeUI;
        private static bool hasRegisteredMycelium = false;

        public static Dictionary<int, StraftatPlayerStats> LobbyStats = new Dictionary<int, StraftatPlayerStats>();
        public static Dictionary<int, WeaponBaseStats> BaseGunStats = new Dictionary<int, WeaponBaseStats>();
        public static HashSet<int> buffedBodies = new HashSet<int>();

        public static Dictionary<int, UpgradeData> UpgradeDatabase = new Dictionary<int, UpgradeData>()
        {
            { 1, new UpgradeData("TRIUMPH", "Heal 100 HP on kill.", CardRarity.UltraRare, CardCategory.Support) },
            { 2, new UpgradeData("TANK", "+50% Max Health.", CardRarity.MediumRare, CardCategory.Defense) },
            { 3, new UpgradeData("MOBILE", "+50% Movement Speed.", CardRarity.Rare, CardCategory.Movement) },
            { 4, new UpgradeData("TRIGGER HAPPY", "+50% Fire Rate.", CardRarity.Rare, CardCategory.Damage) },
            { 5, new UpgradeData("HEAVY BARREL", "+50% Weapon Damage.", CardRarity.Rare, CardCategory.Damage) },
            { 6, new UpgradeData("FEATHERWEIGHT", "Increased Jump Height & +1 Wall Jump.", CardRarity.MediumRare, CardCategory.Movement) },
            { 7, new UpgradeData("EXTRA SUPPLIES", "+50% Starting Ammo.", CardRarity.Rare, CardCategory.Support) },
            { 8, new UpgradeData("SURGEON", "+50% Melee Damage, -50% Recoil and Spread.", CardRarity.MediumRare, CardCategory.Damage) },
            { 9, new UpgradeData("VAMPIRE", "Lifesteal: Heal 20% of damage dealt.", CardRarity.GigaRare, CardCategory.Support) },
            { 10, new UpgradeData("SPRAY 'N PRAY", "+60% Fire Rate, +100% Recoil and Spread.", CardRarity.MediumRare, CardCategory.Damage) },
            { 11, new UpgradeData("JUGGERNAUT", "+125% Max Health, -25% Movement Speed, -50% Damage.", CardRarity.GigaRare, CardCategory.Defense) },
            { 12, new UpgradeData("RABBIT", "-50% Max Health, +100% Movement Speed.", CardRarity.GigaRare, CardCategory.Movement) },
            { 13, new UpgradeData("GLASS CANNON", "-50% Max Health, +100% Weapon Damage.", CardRarity.GigaRare, CardCategory.Damage) },
            { 14, new UpgradeData("TASTE OF BLOOD", "Dealing damage increases Move Speed and Fire Rate by 25% for 3s.", CardRarity.GigaRare, CardCategory.Damage) },
            { 15, new UpgradeData("LEAD BOOTS", "Jump height halved. Take half knockback. +25% Health.", CardRarity.MediumRare, CardCategory.Defense) },
            { 16, new UpgradeData("SCAVENGER", "Heal 25 HP when picking up a map weapon.", CardRarity.Rare, CardCategory.Support) },
            { 17, new UpgradeData("TITANIC PACT", "+200% Health. 150% max health is divided among enemies.", CardRarity.UltraRare, CardCategory.Defense) },
            { 18, new UpgradeData("REACTIVE ARMOR", "+100% Max Health. Taking damage has a chance to explode (Slows you by 50% for 2s).", CardRarity.GigaRare, CardCategory.Explosives) },
            { 19, new UpgradeData("BUBBLE WRAP", "Take +50% Knockback and -25% Explosive Damage.", CardRarity.Rare, CardCategory.Defense) },
            { 20, new UpgradeData("ROCKET JUMP", "Jumping has a chance to shoot a rocket straight down.", CardRarity.GigaRare, CardCategory.Explosives) },
            { 21, new UpgradeData("QUICK HANDS", "+50% Melee Attack Speed.", CardRarity.MediumRare, CardCategory.Support) },
            { 22, new UpgradeData("FREEZING STRIKES", "Attacks slow enemies for 2s (x0.75 Move Speed).", CardRarity.GigaRare, CardCategory.Support) },
            { 23, new UpgradeData("LAST STAND", "+50% Move Speed and Fire Rate when below 25% Max HP.", CardRarity.MediumRare, CardCategory.Damage) },
            { 24, new UpgradeData("GOBLIN", "When crouched: +200% Move Speed, +25% Damage.", CardRarity.UltraRare, CardCategory.Movement) },
            { 25, new UpgradeData("STALWART DEFENDER", "+100% Max Health, -50% Damage.", CardRarity.MediumRare, CardCategory.Defense) },
            { 26, new UpgradeData("SHADOW ASSASSIN", "On kill: Go invisible and gain +200% Move Speed for 3s.", CardRarity.UltraRare, CardCategory.Movement) },
            { 27, new UpgradeData("SPEED DEMON", "Deal bonus damage based on how fast you move (Works above 10 speed).", CardRarity.GigaRare, CardCategory.Damage) },
            { 28, new UpgradeData("BOMBARDMENT", "Jumping throws a grenade in a random direction.", CardRarity.UltraRare, CardCategory.Explosives) },
            { 29, new UpgradeData("PLATE ARMOR", "First instance of damage you take each round is nullified.", CardRarity.GigaRare, CardCategory.Defense) },
            { 30, new UpgradeData("MINE LAYER", "Chance to lay a proximity mine when sliding.", CardRarity.GigaRare, CardCategory.Explosives) },
            { 31, new UpgradeData("EXPLOSIVE BULLETS", "Shooting has a chance to throw a grenade.", CardRarity.UltraRare, CardCategory.Explosives) },
            { 32, new UpgradeData("DEMONIC PACT", "+100% Damage, but lose 5 HP every second.", CardRarity.UltraRare, CardCategory.Damage) },
            { 33, new UpgradeData("PHOENIX", "Respawn once on death with 50% Max HP (5s delay).", CardRarity.UltraRare, CardCategory.Defense) },
            { 34, new UpgradeData("PREDATOR", "30s into the round: +100% Move Speed & Enemy Outlines.", CardRarity.GigaRare, CardCategory.Movement) },
            { 35, new UpgradeData("TOM CLANCY", "+60% Damage when leaning.", CardRarity.Rare, CardCategory.Damage) },
            { 36, new UpgradeData("GROWING POWER", "Every 15s, gain a stacking 15% Damage, Move Speed, and Fire Rate.", CardRarity.UltraRare, CardCategory.Support) },
            { 37, new UpgradeData("HEAD START", "+100% Move Speed for the first 10s of the round.", CardRarity.GigaRare, CardCategory.Movement) },
            { 38, new UpgradeData("LOADOUT: TASER", "Start the round with a Taser.", CardRarity.Rare, CardCategory.StartingWeapon) },
            { 39, new UpgradeData("LOADOUT: STUN GRENADE", "Start the round with Stun Grenades.", CardRarity.Rare, CardCategory.StartingWeapon) },
            { 40, new UpgradeData("LOADOUT: STUN MINE", "Start the round with Stun Mines.", CardRarity.Rare, CardCategory.StartingWeapon) },
            { 41, new UpgradeData("LOADOUT: PROPELLER", "Start the round with a Propeller.", CardRarity.MediumRare, CardCategory.StartingWeapon) },
            { 42, new UpgradeData("LOADOUT: CLAYMORE", "Start the round with Claymores.", CardRarity.MediumRare, CardCategory.StartingWeapon) },
            { 43, new UpgradeData("LOADOUT: AP MINE", "Start the round with AP Mines.", CardRarity.MediumRare, CardCategory.StartingWeapon) },
            { 44, new UpgradeData("LOADOUT: PROXIMITY MINE", "Start the round with Proximity Mines.", CardRarity.Rare, CardCategory.StartingWeapon) },
            { 45, new UpgradeData("LOADOUT: SUICIDE BOMBER", "Start with a Gland Grenade that deals 75% less self-damage.", CardRarity.GigaRare, CardCategory.StartingWeapon) },
            { 46, new UpgradeData("SNIPER", "+100% Damage when standing perfectly still.", CardRarity.Rare, CardCategory.Damage) }
        };

        public static AssetBundle? ModAssets;

        private void Awake()
        {
            Instance = this;
            Logger = base.Logger;
            Logger.LogInfo("Plugin Straftat Rounds Mod is loaded!");

            string pluginDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string bundlePath = Path.Combine(pluginDirectory, "logansassets");

            if (File.Exists(bundlePath))
            {
                ModAssets = AssetBundle.LoadFromFile(bundlePath);
                Logger.LogInfo("Successfully loaded custom AssetBundle!");
            }
            else
            {
                Logger.LogError($"[ERROR] Could not find AssetBundle at: {bundlePath}");
            }

            Harmony harmony = new Harmony("com.yourname.straftatroundsmod");
            harmony.PatchAll();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!hasRegisteredMycelium && scene.name != "EmptyScene")
            {
                hasRegisteredMycelium = true;
                MyceliumNetwork.RegisterNetworkObject(this, MOD_ID);
            }

            if (scene.name == "MainMenu" || scene.name == "VictoryScene")
            {
                isFirstRound = true;
                LobbyStats.Clear();
                BaseGunStats.Clear();
                buffedBodies.Clear();
                draftsPending = 0;
                if (currentUpgradeUI != null) Destroy(currentUpgradeUI);
            }
        }

        [CustomRPC]
        public void RPC_SetPendingWeapon(int netId, int playerId)
        {
            Plugin.Logger.LogInfo($"[StraftatRounds-DEBUG] Client received RPC_SetPendingWeapon! Target PID: {playerId}, NetID: {netId}");
            if (LobbyStats.TryGetValue(playerId, out StraftatPlayerStats stats))
            {
                stats.pendingWeaponNetId = netId;
                Plugin.Logger.LogInfo($"[StraftatRounds-DEBUG] Successfully assigned NetID {netId} to Player {playerId}'s stats.");
            }
            else
            {
                Plugin.Logger.LogError($"[StraftatRounds-DEBUG] FAILED to assign NetID! Player {playerId} not found in LobbyStats!");
            }
        }

        [CustomRPC]
        public void RPC_PlayCustomSound(string soundName, Vector3 position)
        {
            Logger.LogInfo($"[DEBUG] RPC received! Attempting to play: {soundName}");

            if (ModAssets == null) 
            {
                Logger.LogError("[DEBUG] ModAssets is NULL inside the RPC!");
                return;
            }

            AudioClip customClip = ModAssets.LoadAsset<AudioClip>(soundName);
            
            if (customClip != null)
            {
                Logger.LogInfo($"[DEBUG] Successfully loaded '{soundName}' from bundle. Spawning AudioSource...");

                GameObject audioObj = new GameObject("CustomTempAudio");
                audioObj.transform.position = position;
                
                AudioSource source = audioObj.AddComponent<AudioSource>();
                source.clip = customClip;
                
                source.spatialBlend = 0f; 
                source.volume = 1.0f;
                source.bypassReverbZones = true;
                
                source.Play();

                Destroy(audioObj, customClip.length + 0.1f);
            }
            else
            {
                Logger.LogWarning($"[DEBUG] FAILED to extract '{soundName}' from AssetBundle. Check your Unity Project Window for the exact spelling!");
            }
        }

        [CustomRPC]
        public void RPC_ClientPickedUpgrade(int upgradeId, int loserPlayerId)
        {
            if (InstanceFinder.IsServer)
            {
                draftsPending--;
                ProcessUpgrade(upgradeId, loserPlayerId);
                MyceliumNetwork.RPC(MOD_ID, nameof(RPC_SyncUpgradeToClients), ReliableType.Reliable, upgradeId, loserPlayerId);
                if (draftsPending <= 0)
                {
                    ExecuteUnfreeze();
                    MyceliumNetwork.RPC(MOD_ID, nameof(RPC_UnfreezeClients), ReliableType.Reliable);
                }
            }
        }

        [CustomRPC]
        public void RPC_SyncUpgradeToClients(int upgradeId, int loserPlayerId)
        {
            if (!InstanceFinder.IsServer) ProcessUpgrade(upgradeId, loserPlayerId);
        }

        [CustomRPC]
        public void RPC_UnfreezeClients()
        {
            if (!InstanceFinder.IsServer) ExecuteUnfreeze();
        }

        [CustomRPC]
        public void RPC_ApplyChatUpgrade(int upgradeId, int playerId)
        {
            if (InstanceFinder.IsServer)
            {
                ProcessUpgrade(upgradeId, playerId);
                MyceliumNetwork.RPC(MOD_ID, nameof(RPC_SyncUpgradeToClients), ReliableType.Reliable, upgradeId, playerId);
                buffedBodies.Clear();
            }
        }

        public static void PlayExplosionEffectsLocal(Vector3 position)
        {
            try
            {
                if (SpawnerManager.Instance == null || SpawnerManager.NameToWeaponDict == null) return;
                if (!SpawnerManager.NameToWeaponDict.ContainsKey("HandGrenade")) return;

                GameObject weaponPrefab = SpawnerManager.NameToWeaponDict["HandGrenade"];
                DualLauncher? launcher = weaponPrefab.GetComponent<DualLauncher>();
                
                if (launcher != null)
                {
                    object trickShotObj = Traverse.Create(launcher).Field("trickShot").GetValue();
                    if (trickShotObj != null)
                    {
                        Component? template = Traverse.Create(trickShotObj).Field("template").GetValue<Component>();
                        if (template != null)
                        {
                            GameObject liveProjectile = template.gameObject;
                            
                            GameObject? vfx = null;
                            AudioClip? sfx = null;

                            foreach (Component comp in liveProjectile.GetComponents<Component>())
                            {
                                if (comp == null) continue;
                                
                                Traverse tr = Traverse.Create(comp);
                                
                                if (vfx == null && tr.Field("explosionVfx").FieldExists())
                                {
                                    vfx = tr.Field("explosionVfx").GetValue<GameObject>();
                                }
                                if (sfx == null && tr.Field("explosionClip").FieldExists())
                                {
                                    sfx = tr.Field("explosionClip").GetValue<AudioClip>();
                                }

                                if (vfx != null && sfx != null) break; 
                            }

                            if (vfx != null) UnityEngine.Object.Instantiate(vfx, position, Quaternion.identity);
                            if (sfx != null && SoundManager.Instance != null) SoundManager.Instance.PlaySound(sfx);
                            
                            if (vfx == null && sfx == null)
                            {
                                Plugin.Logger.LogError("[StraftatRounds] -> ERROR: Looked at every script on the template, neither explosionVfx nor explosionClip existed!");
                            }
                            
                            return; 
                        }
                    }
                }
            }
            catch (System.Exception e)
            {
                Plugin.Logger.LogError($"[StraftatRounds] -> CRITICAL CRASH: {e.Message}\n{e.StackTrace}");
            }
        }

        [CustomRPC]
        public void RPC_PlayExplosionEffects(Vector3 position)
        {
            if (!InstanceFinder.IsServer) 
            {
                PlayExplosionEffectsLocal(position);
            }
        }

        [CustomRPC]
        public void RPC_TriggerJumpExplosives(Vector3 position, int pid)
        {
            if (!InstanceFinder.IsServer) return;

            if (LobbyStats.TryGetValue(pid, out StraftatPlayerStats stats))
            {
                if (SpawnerManager.NameToWeaponDict.TryGetValue("HandGrenade", out GameObject grenadePrefab))
                {
                    DualLauncher launcher = grenadePrefab.GetComponent<DualLauncher>();
                    if (launcher != null)
                    {
                        object trickShotObj = Traverse.Create(launcher).Field("trickShot").GetValue();
                        if (trickShotObj != null)
                        {
                            Component template = Traverse.Create(trickShotObj).Field("template").GetValue<Component>();
                            if (template != null)
                            {
                                // --- UPGRADE 28: BOMBARDMENT ---
                                for (int i = 0; i < stats.bombardmentStacks; i++)
                                {
                                    Vector3 randomDir = new Vector3(UnityEngine.Random.Range(-1f, 1f), 1f, UnityEngine.Random.Range(-1f, 1f)).normalized;
                                    Vector3 forceVec = randomDir * 15f;
                                    Vector3 spawnPos = position + (Vector3.up * 1.5f);

                                    GameObject liveNade = UnityEngine.Object.Instantiate(template.gameObject, spawnPos, Quaternion.identity);
                                    liveNade.SetActive(true);

                                    InstanceFinder.ServerManager.Spawn(liveNade);
                                    int netId = liveNade.GetComponent<NetworkObject>().ObjectId;

                                    // Tell all clients to strip the broken script and apply physics
                                    MyceliumNetwork.RPC(MOD_ID, nameof(RPC_SetupDummyGrenade), ReliableType.Reliable, netId, forceVec);

                                    // Safely run the 3-second fuse
                                    ModCoroutineHost.Instance.StartCoroutine(ServerFuseCoroutine(liveNade, 3f, pid));
                                }

                                // --- UPGRADE 20: ROCKET JUMP ---
                                for (int i = 0; i < stats.rocketJumpStacks; i++)
                                {
                                    if (UnityEngine.Random.value <= 0.30f) 
                                    {
                                        Vector3 forceVec = Vector3.down * 20f;
                                        Vector3 spawnPos = position + (Vector3.down * 0.5f);

                                        GameObject liveNade = UnityEngine.Object.Instantiate(template.gameObject, spawnPos, Quaternion.identity);
                                        liveNade.SetActive(true);

                                        InstanceFinder.ServerManager.Spawn(liveNade);
                                        int netId = liveNade.GetComponent<NetworkObject>().ObjectId;

                                        MyceliumNetwork.RPC(MOD_ID, nameof(RPC_SetupDummyGrenade), ReliableType.Reliable, netId, forceVec);

                                        ModCoroutineHost.Instance.StartCoroutine(ServerFuseCoroutine(liveNade, 3f, pid));
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [CustomRPC]
        public void RPC_SetupDummyGrenade(int netId, Vector3 forceVec)
        {
            ModCoroutineHost.Instance.StartCoroutine(WaitForGrenadeAndStrip(netId, forceVec));
        }

        public static IEnumerator WaitForGrenadeAndStrip(int netId, Vector3 forceVec)
        {
            NetworkObject netObj = null;
            float timeout = 2f;

            // Wait for FishNet to finish spawning the object locally
            while (timeout > 0)
            {
                if (InstanceFinder.IsServer && InstanceFinder.ServerManager.Objects.Spawned.TryGetValue(netId, out netObj)) break;
                if (InstanceFinder.IsClient && InstanceFinder.ClientManager.Objects.Spawned.TryGetValue(netId, out netObj)) break;

                timeout -= Time.deltaTime;
                yield return null;
            }

            if (netObj != null)
            {
                // 1. Destroy the native script so it absolutely CANNOT crash
                HandGrenade hg = netObj.GetComponent<HandGrenade>();
                if (hg != null) UnityEngine.Object.Destroy(hg);

                // 2. Rely purely on Unity's physics engine for movement and bouncing
                Rigidbody rb = netObj.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.velocity = Vector3.zero;
                    rb.AddForce(forceVec, ForceMode.VelocityChange);
                }
            }
        }

        public static IEnumerator ServerFuseCoroutine(GameObject liveNade, float fuseTime, int attackerPid)
        {
            // Wait for the fuse
            yield return new WaitForSeconds(fuseTime);

            if (liveNade != null)
            {
                Vector3 boomPos = liveNade.transform.position;

                // Despawn the physical prop across the network
                NetworkObject netObj = liveNade.GetComponent<NetworkObject>();
                if (netObj != null && netObj.IsSpawned) InstanceFinder.ServerManager.Despawn(liveNade);
                else UnityEngine.Object.Destroy(liveNade);

                // Find the attacker's GameObject to credit the damage/kills properly
                GameObject attackerObj = null;
                if (ClientInstance.playerInstances.TryGetValue(attackerPid, out ClientInstance client))
                {
                    PlayerManager pm = client.GetComponent<PlayerManager>();
                    if (pm != null && pm.player != null) attackerObj = pm.player.gameObject;
                }

                // Trigger your custom explosion method
                TriggerCustomExplosion(boomPos, attackerObj, 5f, 50f);
            }
        }

        public static void ProcessUpgrade(int upgradeId, int playerId)
        {
            if (!LobbyStats.ContainsKey(playerId)) LobbyStats[playerId] = new StraftatPlayerStats();
            StraftatPlayerStats s = LobbyStats[playerId];

            switch (upgradeId)
            {
                case 1: s.triumphStacks++; break;
                case 2: s.maxHealthBonusPercent += 0.50f; break;
                case 3: s.speedBonusPercent += 0.50f; break;
                case 4: s.fireRateBonusPercent += 0.50f; break;
                case 5: s.damageBonusPercent += 0.50f; break;
                case 6: s.jumpBonusPercent += 0.40f; s.extraWallJumps++; break;
                case 7: s.ammoBonusPercent += 0.50f; break;
                case 8: s.meleeDamageBonusPercent += 0.5f; s.recoilBonusPercent -= 0.5f; break;
                case 9: s.lifestealPercent += 0.20f; break;
                case 10: s.fireRateBonusPercent += 1.0f; s.recoilBonusPercent += 1.0f; break;
                case 11: s.maxHealthBonusPercent += 1.25f; s.speedBonusPercent -= 0.25f; s.damageBonusPercent -= 0.50f; break;
                case 12: s.maxHealthBonusPercent -= 0.50f; s.speedBonusPercent += 1.0f; break;
                case 13: s.maxHealthBonusPercent -= 0.50f; s.damageBonusPercent += 1.00f; break;
                case 14: s.tasteOfBloodUpgrades++; break;
                case 15: s.leadBootsUpgrades++; s.maxHealthBonusPercent += 0.25f; break;
                case 16: s.scavengerHeal += 25f; break;
                case 17:
                    s.maxHealthBonusPercent += 2.0f;
                    int enemyCount = ClientInstance.playerInstances.Count - 1;
                    float splitBuff = 0f;
                    if (enemyCount == 1) splitBuff = 1.50f;
                    else if (enemyCount == 2) splitBuff = 0.75f;
                    else if (enemyCount >= 3) splitBuff = 0.50f;

                    foreach (var other in LobbyStats) {
                        if (other.Key != playerId) other.Value.maxHealthBonusPercent += splitBuff;
                    }
                    break;
                case 18: s.reactiveArmorStacks++; s.maxHealthBonusPercent += 1.0f; break;
                case 19: s.knockbackTakenPercent += 0.50f; s.explosiveDamageTakenPercent -= 0.25f; break;
                case 20: s.rocketJumpStacks++; break;
                case 21: s.meleeSpeedBonusPercent += 0.50f; break;
                case 22: s.freezingStrikesStacks++; break;
                case 23: s.lastStandStacks++; break;
                case 24: s.goblinStacks++; break;
                case 25: s.maxHealthBonusPercent += 1.00f; s.damageBonusPercent -= 0.50f; break;
                case 26: s.shadowAssassinStacks++; break;
                case 27: s.speedDemonStacks++; break;
                case 28: s.bombardmentStacks++; break;
                case 29: s.plateArmorUpgrades++; break;
                case 30: s.mineLayerStacks++; break;
                case 31: s.explosiveBulletsStacks++; break;
                case 32: s.demonicPactStacks++; s.damageBonusPercent += 1.0f; break;
                case 33: s.phoenixUpgrades++; break;
                case 34: s.predatorStacks++; break;
                case 35: s.tomClancyStacks++; break;
                case 36: s.growingPowerUpgrades++; break;
                case 37: s.headStartStacks++; break;
                case 38: s.startingWeaponPrefab = "Taser"; s.startingWeaponStacks++; break;
                case 39: s.startingWeaponPrefab = "StunGrenade"; s.startingWeaponStacks++; break;
                case 40: s.startingWeaponPrefab = "StunMine"; s.startingWeaponStacks++; break;
                case 41: s.startingWeaponPrefab = "Propeller"; s.startingWeaponStacks++; break;
                case 42: s.startingWeaponPrefab = "Claymore"; s.startingWeaponStacks++; break;
                case 43: s.startingWeaponPrefab = "APMine"; s.startingWeaponStacks++; break;
                case 44: s.startingWeaponPrefab = "ProximityMine"; s.startingWeaponStacks++; break;
                case 45: s.startingWeaponPrefab = "GlandGrenade"; s.startingWeaponStacks++; break;
                case 46: s.sniperDamageBonusPercent += 1.0f; break;
            }

            if (ClientInstance.playerInstances.TryGetValue(playerId, out ClientInstance clientInst))
            {
                PlayerManager pm = clientInst.GetComponent<PlayerManager>();
                if (pm != null && pm.player != null)
                {
                    ApplyStatsToBody(pm.player, s);
                    if (InstanceFinder.IsServer)
                    {
                        PlayerHealth ph = pm.player.GetComponent<PlayerHealth>();
                        if(ph != null) ph.sync___set_value_health(ph.fullHealth, true);
                    }
                }
            }
        }

        public static void ExecuteUnfreeze()
        {
            draftsPending = 0; iAmTheLoser = false;
            if (currentUpgradeUI != null) { Destroy(currentUpgradeUI); currentUpgradeUI = null; }
            Cursor.visible = false; Cursor.lockState = CursorLockMode.Locked;
        }

        public static void ApplyStatsToBody(FirstPersonController fpc, StraftatPlayerStats stats)
        {
            Traverse fpcTraverse = Traverse.Create(fpc);
            PlayerHealth ph = fpc.GetComponent<PlayerHealth>();

            if (!stats.baseStatsRecorded)
            {
                stats.baseWalkSpeed = fpcTraverse.Field("walkSpeed").GetValue<float>();
                stats.baseSprintSpeed = fpcTraverse.Field("sprintSpeed").GetValue<float>();
                stats.baseCrouchSpeed = fpcTraverse.Field("crouchSpeed").GetValue<float>();
                stats.baseJumpForce = fpc.jumpForce;
                stats.baseStatsRecorded = true;
            }

            float dynamicSpeedBonus = stats.speedBonusPercent;
            float dynamicJumpBonus = stats.jumpBonusPercent;

            if (stats.headStartStacks > 0 && stats.roundTimer <= 10f) dynamicSpeedBonus += (1.0f * stats.headStartStacks);
            if (stats.tasteOfBloodTimer > 0) dynamicSpeedBonus += (0.25f * stats.tasteOfBloodUpgrades);
            if (stats.shadowAssassinTimer > 0) dynamicSpeedBonus += (2.0f * stats.shadowAssassinStacks);
            if (stats.growingPowerUpgrades > 0) dynamicSpeedBonus += (0.15f * stats.growingPowerStacks * stats.growingPowerUpgrades);
            if (stats.goblinStacks > 0 && fpc.isCrouching) dynamicSpeedBonus += (2.0f * stats.goblinStacks);
            if (stats.predatorStacks > 0 && stats.roundTimer > 30f) dynamicSpeedBonus += (1.0f * stats.predatorStacks);
            if (stats.lastStandStacks > 0 && ph != null && ph.sync___get_value_health() <= (ph.fullHealth * 0.25f)) dynamicSpeedBonus += (0.5f * stats.lastStandStacks);

            float currentSpeedMult = 1.0f + dynamicSpeedBonus;
            
            // Apply status condition slows
            if (stats.frozenTimer > 0) currentSpeedMult *= 0.75f; 
            if (stats.reactiveArmorSlowTimer > 0) currentSpeedMult *= 0.5f;

            fpcTraverse.Field("walkSpeed").SetValue(stats.baseWalkSpeed * currentSpeedMult);
            fpcTraverse.Field("sprintSpeed").SetValue(stats.baseSprintSpeed * currentSpeedMult);
            fpcTraverse.Field("crouchSpeed").SetValue(stats.baseCrouchSpeed * currentSpeedMult);

            float bootsMultiplier = Mathf.Pow(0.5f, stats.leadBootsUpgrades);
            fpc.jumpForce = (stats.baseJumpForce * (1.0f + dynamicJumpBonus)) * bootsMultiplier;
            fpc.maxWallJumps = 1 + stats.extraWallJumps;

            if (ph != null)
            {
                ph.fullHealth = Mathf.Max(0.04f, 8f * (1.0f + stats.maxHealthBonusPercent));
            }
        }

        public static void TriggerCustomExplosion(Vector3 position, GameObject attacker, float radius = 5f, float baseDamage = 10f)
        {
            if (!InstanceFinder.IsServer) return;

            PlayExplosionEffectsLocal(position);
            MyceliumNetwork.RPC(MOD_ID, nameof(RPC_PlayExplosionEffects), ReliableType.Reliable, position);

            Collider[] hitColliders = Physics.OverlapSphere(position, radius);
            HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>(); 

            float ejectForce = 200f;

            foreach (Collider col in hitColliders)
            {
                PlayerHealth? ph = col.GetComponentInParent<PlayerHealth>();
                
                // --- NO SELF DAMAGE ---
                if (ph != null && ph.gameObject == attacker) continue;
                
                if (ph != null && !ph.sync___get_value_isKilled() && !hitPlayers.Contains(ph))
                {
                    hitPlayers.Add(ph);

                    ph.sync___set_value_killer(attacker.transform, true);

                    float currentHealth = ph.sync___get_value_health();
                    float finalDamage = baseDamage;

                    // Factor in explosive resistance like Bubble Wrap
                    ClientInstance victimClient = ph.GetComponent<PlayerValues>()?.sync___get_value_playerClient();
                    if (victimClient != null && Plugin.LobbyStats.TryGetValue(victimClient.PlayerId, out StraftatPlayerStats vStats))
                    {
                        finalDamage *= (1.0f + vStats.explosiveDamageTakenPercent);
                    }

                    float newHealth = currentHealth - finalDamage;

                    if (newHealth <= 0f)
                    {
                        ph.sync___set_value_isKilled(true, true);
                        
                        if (SpawnerManager.NameToWeaponDict.TryGetValue("HandGrenade", out GameObject grenadePrefab))
                        {
                            HandGrenade? baseGrenade = grenadePrefab.GetComponent<HandGrenade>();
                            if (baseGrenade != null) ejectForce = Traverse.Create(baseGrenade).Field("ragdollEjectForce").GetValue<float>();
                        }

                        ph.Explode(false, true, ph.gameObject.name, ph.transform.position - position, ejectForce, position);
                    }

                    ph.sync___set_value_health(newHealth, true);
                }
            }
        }

        public static IEnumerator PhoenixReviveSequence(PlayerHealth ph, int playerId)
        {
            ph.controller.sync___set_value_canMove(false, true);
            ph.graphics.SetActive(false);
            ph.sync___set_value_health(9999f, true);

            yield return new WaitForSeconds(5f);

            ph.graphics.SetActive(true);
            ph.controller.sync___set_value_canMove(true, true);
            ph.sync___set_value_health(ph.fullHealth * 0.5f, true);
        }

        private float GetRarityWeight(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Rare: return 50f;
                case CardRarity.MediumRare: return 30f;
                case CardRarity.GigaRare: return 15f;
                case CardRarity.UltraRare: return 5f;
                default: return 50f;
            }
        }

        private Color GetRarityColor(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Rare: return new Color(1f, 0.55f, 0.1f);
                case CardRarity.MediumRare: return new Color(0.9f, 0.95f, 1f);
                case CardRarity.GigaRare: return new Color(1f, 0.9f, 0f);
                case CardRarity.UltraRare: return new Color(0f, 0.9f, 1f);
                default: return Color.white;
            }
        }

        private string GetRarityString(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Rare: return "RARE";
                case CardRarity.MediumRare: return "MEDIUM RARE";
                case CardRarity.GigaRare: return "GIGA RARE";
                case CardRarity.UltraRare: return "ULTRA RARE";
                default: return "RARE";
            }
        }

        private Color GetCategoryColor(CardCategory category)
        {
            switch (category)
            {
                case CardCategory.Damage: return new Color(0.85f, 0.65f, 0.65f);
                case CardCategory.Defense: return new Color(0.65f, 0.85f, 0.65f);
                case CardCategory.Movement: return new Color(0.65f, 0.75f, 0.9f);
                case CardCategory.Explosives: return new Color(0.9f, 0.75f, 0.6f);
                case CardCategory.StartingWeapon: return new Color(0.8f, 0.65f, 0.9f);
                case CardCategory.Support: return new Color(0.9f, 0.9f, 0.65f);
                default: return Color.white;
            }
        }

        public void SpawnWaitingUI()
        {
            if (currentUpgradeUI != null) { Destroy(currentUpgradeUI); currentUpgradeUI = null; }
            Cursor.visible = true; Cursor.lockState = CursorLockMode.None;

            GameObject canvasGO = new GameObject("StraftatWaitingCanvas");
            canvasGO.layer = 5;
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            currentUpgradeUI = canvasGO;

            GameObject textGO = new GameObject("WaitingText");
            textGO.layer = 5;
            textGO.transform.SetParent(canvasGO.transform, false);
            Text text = textGO.AddComponent<Text>();
            text.text = "WAITING FOR OPPONENT TO DRAFT...";
            try { text.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 48;
            
            Outline outline = textGO.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);
            
            RectTransform textRect = textGO.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
        }

        public void SpawnUpgradeUI()
        {
            if (currentUpgradeUI != null) { Destroy(currentUpgradeUI); currentUpgradeUI = null; }
            Cursor.visible = true; Cursor.lockState = CursorLockMode.None;

            GameObject canvasGO = new GameObject("StraftatUpgradeCanvas");
            canvasGO.layer = 5;
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            
            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            canvasGO.AddComponent<GraphicRaycaster>();
            currentUpgradeUI = canvasGO;

            GameObject panelGO = new GameObject("Background");
            panelGO.layer = 5;
            panelGO.transform.SetParent(canvasGO.transform, false);
            Image panelImage = panelGO.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.8f);
            
            RectTransform panelRect = panelGO.GetComponent<RectTransform>();
            panelRect.sizeDelta = new Vector2(20000, 20000);

            GameObject titleGO = new GameObject("TitleText");
            titleGO.layer = 5;
            titleGO.transform.SetParent(canvasGO.transform, false);
            Text titleText = titleGO.AddComponent<Text>();
            titleText.text = "CHOOSE YOUR UPGRADE.";
            try { titleText.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
            titleText.color = Color.white;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.fontSize = 42; titleText.fontStyle = FontStyle.Bold;
            
            RectTransform titleRect = titleGO.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.85f); titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.offsetMin = Vector2.zero; titleRect.offsetMax = Vector2.zero;

            GameObject containerGO = new GameObject("CardContainer");
            containerGO.layer = 5;
            containerGO.transform.SetParent(canvasGO.transform, false);
            
            RectTransform containerRect = containerGO.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.05f, 0.2f); containerRect.anchorMax = new Vector2(0.95f, 0.8f);
            containerRect.offsetMin = Vector2.zero; containerRect.offsetMax = Vector2.zero;

            HorizontalLayoutGroup layout = containerGO.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.spacing = 30; layout.childForceExpandWidth = false; layout.childForceExpandHeight = false;

            int localPlayerId = -1;
            foreach (var kvp in ClientInstance.playerInstances) { if (kvp.Value.IsOwner) { localPlayerId = kvp.Key; break; } }

            List<KeyValuePair<int, UpgradeData>> pool = UpgradeDatabase.ToList();
            List<KeyValuePair<int, UpgradeData>> dealtCards = new List<KeyValuePair<int, UpgradeData>>();

            for (int i = 0; i < 5; i++)
            {
                if (pool.Count == 0) break;
                float totalWeight = pool.Sum(c => GetRarityWeight(c.Value.Rarity));
                float roll = UnityEngine.Random.Range(0f, totalWeight);
                float currentWeight = 0;
                
                for (int j = 0; j < pool.Count; j++)
                {
                    currentWeight += GetRarityWeight(pool[j].Value.Rarity);
                    if (roll <= currentWeight)
                    {
                        dealtCards.Add(pool[j]);
                        pool.RemoveAt(j);
                        break;
                    }
                }
            }

            foreach (var card in dealtCards)
            {
                int upgradeId = card.Key;
                string cardTitle = card.Value.Title;
                string cardDesc = card.Value.Description;
                CardRarity rarity = card.Value.Rarity;
                CardCategory category = card.Value.Category;

                GameObject cardSlotGO = new GameObject($"UpgradeCardSlot_{upgradeId}");
                cardSlotGO.layer = 5;
                cardSlotGO.transform.SetParent(containerGO.transform, false);
                
                LayoutElement layoutEl = cardSlotGO.AddComponent<LayoutElement>();
                layoutEl.minWidth = 260; layoutEl.minHeight = 420;
                layoutEl.preferredWidth = 260; layoutEl.preferredHeight = 420;

                int glowLayers = 50;
                float maxGlowOffset = 20f;
                float minGlowOffset = 3f;  
                float minAlpha = 0.0001f;   
                float maxAlpha = 0.01f;   

                for (int g = 0; g < glowLayers; g++)
                {
                    float t = glowLayers > 1 ? (float)g / (glowLayers - 1) : 1f;
                    float currentOffset = Mathf.Lerp(maxGlowOffset, minGlowOffset, t);
                    float currentAlpha = Mathf.Lerp(minAlpha, maxAlpha, t);

                    GameObject glowLayerGO = new GameObject($"GlowLayer_{g}");
                    glowLayerGO.layer = 5;
                    glowLayerGO.transform.SetParent(cardSlotGO.transform, false);
                    
                    Image glowImage = glowLayerGO.AddComponent<Image>();
                    Color glowColor = GetRarityColor(rarity);
                    glowColor.a = currentAlpha;
                    glowImage.color = glowColor;
                    
                    RectTransform glowRect = glowLayerGO.GetComponent<RectTransform>();
                    glowRect.anchorMin = new Vector2(0.5f, 0.5f); glowRect.anchorMax = new Vector2(0.5f, 0.5f);
                    glowRect.sizeDelta = new Vector2(220 + (currentOffset * 2), 380 + (currentOffset * 2));
                }

                GameObject cardFaceGO = new GameObject("CardFace");
                cardFaceGO.layer = 5;
                cardFaceGO.transform.SetParent(cardSlotGO.transform, false);
                
                Image faceImage = cardFaceGO.AddComponent<Image>();
                faceImage.color = GetCategoryColor(category);
                Button button = cardFaceGO.AddComponent<Button>();
                
                RectTransform faceRect = cardFaceGO.GetComponent<RectTransform>();
                faceRect.anchorMin = new Vector2(0.5f, 0.5f); faceRect.anchorMax = new Vector2(0.5f, 0.5f);
                faceRect.sizeDelta = new Vector2(220, 380);

                GameObject textTitleGO = new GameObject("CardTitle");
                textTitleGO.layer = 5;
                textTitleGO.transform.SetParent(cardFaceGO.transform, false);
                Text textTitle = textTitleGO.AddComponent<Text>();
                textTitle.text = cardTitle;
                try { textTitle.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
                
                textTitle.color = Color.black;
                textTitle.alignment = TextAnchor.UpperCenter;
                textTitle.fontSize = 22; textTitle.fontStyle = FontStyle.Bold;
                textTitle.horizontalOverflow = HorizontalWrapMode.Overflow;
                
                RectTransform textTitleRect = textTitleGO.GetComponent<RectTransform>();
                textTitleRect.anchorMin = new Vector2(0f, 0.7f); textTitleRect.anchorMax = new Vector2(1f, 1f);
                textTitleRect.offsetMin = new Vector2(5, 5); textTitleRect.offsetMax = new Vector2(-5, -10);

                GameObject textDescGO = new GameObject("CardDesc");
                textDescGO.layer = 5;
                textDescGO.transform.SetParent(cardFaceGO.transform, false);
                Text textDesc = textDescGO.AddComponent<Text>();
                textDesc.text = cardDesc;
                try { textDesc.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
                
                textDesc.color = new Color(0.1f, 0.1f, 0.1f, 1f);
                textDesc.alignment = TextAnchor.MiddleCenter;
                textDesc.fontSize = 18;
                
                RectTransform textDescRect = textDescGO.GetComponent<RectTransform>();
                textDescRect.anchorMin = new Vector2(0f, 0.15f); textDescRect.anchorMax = new Vector2(1f, 0.7f);
                textDescRect.offsetMin = new Vector2(15, 0); textDescRect.offsetMax = new Vector2(-15, -10);

                GameObject textRarityGO = new GameObject("CardRarity");
                textRarityGO.layer = 5;
                textRarityGO.transform.SetParent(cardFaceGO.transform, false);
                Text textRarity = textRarityGO.AddComponent<Text>();
                textRarity.text = GetRarityString(rarity);
                try { textRarity.font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
                
                textRarity.color = GetRarityColor(rarity);
                textRarity.alignment = TextAnchor.LowerCenter;
                textRarity.fontSize = 16; textRarity.fontStyle = FontStyle.Bold;

                Outline rarityOutline = textRarityGO.AddComponent<Outline>();
                rarityOutline.effectColor = Color.black;
                rarityOutline.effectDistance = new Vector2(1.5f, -1.5f);
                
                RectTransform textRarityRect = textRarityGO.GetComponent<RectTransform>();
                textRarityRect.anchorMin = new Vector2(0f, 0f); textRarityRect.anchorMax = new Vector2(1f, 0.15f);
                textRarityRect.offsetMin = new Vector2(5, 10); textRarityRect.offsetMax = new Vector2(-5, 0);

                button.onClick.AddListener(() => {
                    SpawnWaitingUI();
                    MyceliumNetwork.RPC(MOD_ID, nameof(RPC_ClientPickedUpgrade), ReliableType.Reliable, upgradeId, localPlayerId);
                });
            }
        }

        public static void ExecuteJumpUpgrades(FirstPersonController __instance)
        {
            // Ensure only the local player triggers this
            if (!__instance.IsOwner) return;

            PlayerValues pv = __instance.GetComponent<PlayerValues>();
            if (pv != null && pv.sync___get_value_playerClient() != null)
            {
                int pid = pv.sync___get_value_playerClient().PlayerId;
                
                if (LobbyStats.TryGetValue(pid, out StraftatPlayerStats stats))
                {
                    if (stats.bombardmentStacks > 0 || stats.rocketJumpStacks > 0)
                    {
                        MyceliumNetwork.RPC(MOD_ID, nameof(RPC_TriggerJumpExplosives), ReliableType.Reliable, __instance.transform.position, pid);
                    }
                }
            }
        }

    }

    [HarmonyPatch(typeof(MatchChat), "Update")]
    public class MatchChatCommandPatch
    {
        private static string bufferedText = "";

        static bool Prefix(MatchChat __instance)
        {
            if (__instance.inputLine != null)
            {
                if (!string.IsNullOrEmpty(__instance.inputLine.text)) bufferedText = __instance.inputLine.text;

                if (UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    if (!string.IsNullOrEmpty(bufferedText) && bufferedText.StartsWith("/u "))
                    {
                        string[] parts = bufferedText.Split(' ');
                        if (parts.Length == 2 && int.TryParse(parts[1], out int upgradeId))
                        {
                            int localPlayerId = -1;
                            foreach (var kvp in ClientInstance.playerInstances)
                            {
                                if (kvp.Value.IsOwner) { localPlayerId = kvp.Key; break; }
                            }
                            if (localPlayerId != -1) MyceliumNetwork.RPC(Plugin.MOD_ID, nameof(Plugin.RPC_ApplyChatUpgrade), ReliableType.Reliable, upgradeId, localPlayerId);
                        }
                        bufferedText = "";
                    }
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(FirstPersonController), "Update")]
    public class FreezePlayerPatch
    {
        private static float scaleTickTimer = 0f;
        private static float debugTimer = 0f;

        static bool Prefix(FirstPersonController __instance)
        {
            PlayerValues pv = __instance.GetComponent<PlayerValues>();
            
            // --- 1. MAIN THREAD WEAPON EQUIPPING (STRICT LOCAL CLIENT ONLY) ---
            if (__instance.IsOwner && pv != null)
            {
                ClientInstance bodyOwner = pv.sync___get_value_playerClient();
                
                if (bodyOwner != null)
                {
                    int pid = bodyOwner.PlayerId;
                    if (!Plugin.LobbyStats.ContainsKey(pid)) Plugin.LobbyStats[pid] = new StraftatPlayerStats();
                    StraftatPlayerStats stats = Plugin.LobbyStats[pid];

                    if (stats.pendingWeaponNetId != -1)
                    {
                        if (!stats.isWaitingForSpawnLog) 
                        {
                            Plugin.Logger.LogInfo($"[StraftatRounds-DEBUG] Local Screen (PID {pid}) is hunting for NetID: {stats.pendingWeaponNetId}...");
                            stats.isWaitingForSpawnLog = true; 
                        }

                        if (InstanceFinder.ClientManager.Objects.Spawned.TryGetValue(stats.pendingWeaponNetId, out NetworkObject netObj))
                        {
                            Plugin.Logger.LogInfo($"[StraftatRounds-DEBUG] SUCCESS! Found NetID {stats.pendingWeaponNetId}. Equipping to PID {pid} locally...");
                            stats.pendingWeaponNetId = -1; 
                            stats.isWaitingForSpawnLog = false;
                            
                            Weapon w = netObj.GetComponent<Weapon>();
                            ItemBehaviour item = netObj.GetComponent<ItemBehaviour>();
                            PlayerPickup pickup = __instance.GetComponent<PlayerPickup>();

                            if (w != null && item != null && pickup != null)
                            {
                                pickup.sync___set_value_objInHand(netObj.gameObject, true);
                                pickup.sync___set_value_hasObjectInHand(true, true);

                                Transform targetPos = w.requireBothHands ? pickup.pickupPositionBothHand[item.camChildIndex] : pickup.pickupPositionRightHand[item.camChildIndex];

                                if (w.requireBothHands) pickup.SetLeftIKTarget(item.gripLeft);
                                pickup.SetRightIKTarget(item.gripRight);

                                Camera cam = Traverse.Create(pickup).Field("cam").GetValue<Camera>();
                                GameObject camObj = cam != null ? cam.gameObject : pickup.gameObject;

                                Traverse.Create(pickup).Method("SetObjectInHandServer", new object[] { 
                                    netObj.gameObject, targetPos.position, targetPos.rotation, camObj, true 
                                }).GetValue();

                                object rigBuilder = Traverse.Create(pickup).Field("RigBuilder").GetValue();
                                if (rigBuilder != null) Traverse.Create(rigBuilder).Method("Build").GetValue();
                            }
                        }
                    }
                }
            }

            // --- 2. SERVER-SIDE STATS & TIMERS ---
            if (pv != null && pv.sync___get_value_playerClient() != null)
            {
                int pid = pv.sync___get_value_playerClient().PlayerId;
                if (!Plugin.LobbyStats.ContainsKey(pid)) Plugin.LobbyStats[pid] = new StraftatPlayerStats();
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];

                if (InstanceFinder.IsServer)
                {
                    stats.roundTimer += Time.deltaTime;
                    if (stats.tasteOfBloodTimer > 0) stats.tasteOfBloodTimer -= Time.deltaTime;
                    if (stats.shadowAssassinTimer > 0) stats.shadowAssassinTimer -= Time.deltaTime;
                    
                    if (stats.frozenTimer > 0) stats.frozenTimer -= Time.deltaTime;
                    if (stats.reactiveArmorSlowTimer > 0) stats.reactiveArmorSlowTimer -= Time.deltaTime;

                    if (stats.growingPowerUpgrades > 0)
                    {
                        stats.growingPowerTimer += Time.deltaTime;
                        if (stats.growingPowerTimer >= 15f) { stats.growingPowerStacks++; stats.growingPowerTimer = 0f; }
                    }

                    if (stats.demonicPactStacks > 0)
                    {
                        PlayerHealth ph = __instance.GetComponent<PlayerHealth>();
                        if (ph != null) ph.sync___set_value_health(ph.sync___get_value_health() - (5f * stats.demonicPactStacks * Time.deltaTime), true);
                    }

                    Plugin.ApplyStatsToBody(__instance, stats);
                }
            }

            // --- 3. UNIFIED SCALING LOGIC ---
            scaleTickTimer += Time.deltaTime;
            debugTimer += Time.deltaTime;
            if (debugTimer >= 2.0f) debugTimer = 0f;

            if (scaleTickTimer >= 0.1f)
            {
                scaleTickTimer = 0f;
                PlayerValues[] allBodies = UnityEngine.Object.FindObjectsOfType<PlayerValues>();

                foreach (PlayerValues targetPv in allBodies)
                {
                    if (targetPv == null || targetPv.sync___get_value_playerClient() == null) continue;
                    int targetPid = targetPv.sync___get_value_playerClient().PlayerId;

                    if (Plugin.LobbyStats.TryGetValue(targetPid, out StraftatPlayerStats targetStats))
                    {
                        float targetScale = Mathf.Clamp(1.0f + (targetStats.maxHealthBonusPercent * 0.2f), 0.4f, 2.5f);
                        if (Mathf.Abs(targetPv.transform.localScale.x - targetScale) > 0.01f)
                        {
                            targetPv.transform.localScale = new Vector3(targetScale, targetScale, targetScale);
                        }
                    }
                }
            }

            // --- 4. DRAFT FREEZE LOGIC ---
            if (!__instance.IsOwner) return true;

            if (Plugin.draftsPending > 0)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(PlayerHealth), "sync___set_value_health")]
    public class AttackerEffectsPatch
    {
        static void Prefix(PlayerHealth __instance, float value)
        {
            if (!InstanceFinder.IsServer) return;

            float currentHP = __instance.sync___get_value_health();
            float damage = currentHP - value;
            if (damage <= 0f) return;

            Transform killerTransform = __instance.sync___get_value_killer();
            if (killerTransform == null || killerTransform.root == __instance.transform.root) return;

            PlayerValues pv = killerTransform.root.GetComponentInChildren<PlayerValues>();
            if (pv == null || pv.sync___get_value_playerClient() == null) return;

            int attackerId = pv.sync___get_value_playerClient().PlayerId;
            if (Plugin.LobbyStats.ContainsKey(attackerId))
            {
                StraftatPlayerStats attackerStats = Plugin.LobbyStats[attackerId];

                if (attackerStats.lifestealPercent > 0f)
                {
                    PlayerHealth attackerHealth = pv.GetComponent<PlayerHealth>();
                    if (attackerHealth != null)
                    {
                        float healAmount = damage * attackerStats.lifestealPercent;
                        attackerHealth.sync___set_value_health(Mathf.Min(attackerHealth.sync___get_value_health() + healAmount, attackerHealth.fullHealth), true);
                    }
                }

                if (attackerStats.tasteOfBloodUpgrades > 0) attackerStats.tasteOfBloodTimer = 3f;

                // Apply Freezing Strikes to victim
                if (attackerStats.freezingStrikesStacks > 0)
                {
                    ClientInstance victimClient = __instance.GetComponent<PlayerValues>().sync___get_value_playerClient();
                    if (victimClient != null && Plugin.LobbyStats.ContainsKey(victimClient.PlayerId))
                    {
                        Plugin.LobbyStats[victimClient.PlayerId].frozenTimer = 2f; 
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(GameManager), "PlayerDied", typeof(int), typeof(uint))]
    public class KillerEffectsPatch
    {
        static void Postfix(GameManager __instance, int playerId)
        {
            if (!InstanceFinder.IsServer) return;

            if (ClientInstance.playerInstances.TryGetValue(playerId, out ClientInstance deadClient))
            {
                PlayerManager deadPM = deadClient.GetComponent<PlayerManager>();
                if (deadPM != null && deadPM.player != null)
                {
                    PlayerHealth deadHealth = deadPM.player.GetComponent<PlayerHealth>();
                    if (deadHealth != null && deadHealth.sync___get_value_killer() != null)
                    {
                        FirstPersonController killerFPC = deadHealth.sync___get_value_killer().GetComponent<FirstPersonController>();
                        if (killerFPC != null && killerFPC.GetComponent<PlayerValues>().sync___get_value_playerClient() != null)
                        {
                            int killerId = killerFPC.GetComponent<PlayerValues>().sync___get_value_playerClient().PlayerId;
                            if (Plugin.LobbyStats.ContainsKey(killerId))
                            {
                                StraftatPlayerStats killerStats = Plugin.LobbyStats[killerId];

                                if (killerStats.triumphStacks > 0)
                                {
                                    PlayerHealth killerHealth = killerFPC.GetComponent<PlayerHealth>();
                                    if (killerHealth != null) killerHealth.sync___set_value_health(Mathf.Min(killerHealth.sync___get_value_health() + (100f * killerStats.triumphStacks), killerHealth.fullHealth), true);
                                }

                                if (killerStats.shadowAssassinStacks > 0) killerStats.shadowAssassinTimer += (3f * killerStats.shadowAssassinStacks);
                            }
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(PlayerHealth))]
    public class DamageInterceptPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("sync___set_value_health")]
        static bool Prefix(PlayerHealth __instance, ref float value, out float __state)
        {
            __state = __instance.sync___get_value_health(); 

            if (!InstanceFinder.IsServer) return true;

            float currentHP = __state;
            float damage = currentHP - value;

            if (damage <= 0f) return true;

            ClientInstance? client = __instance.GetComponent<PlayerValues>().sync___get_value_playerClient();
            if (client == null) return true;

            int pid = client.PlayerId;
            if (Plugin.LobbyStats.ContainsKey(pid))
            {
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];

                Transform killerTransform = __instance.sync___get_value_killer();
                bool isSelfDamage = (killerTransform != null && killerTransform.root == __instance.transform.root);

                if (stats.plateArmorActive > 0 && !isSelfDamage)
                {
                    stats.plateArmorActive--;
                    Plugin.Instance.RPC_PlayCustomSound("Random_break", __instance.transform.position);
                    MyceliumNetwork.RPC(Plugin.MOD_ID, nameof(Plugin.RPC_PlayCustomSound), ReliableType.Reliable, "Random_break", __instance.transform.position);
                    
                    value = currentHP; 
                    return true; 
                }

                if (value <= 0f && stats.phoenixActive > 0)
                {
                    stats.phoenixActive--;
                    value = currentHP; 
                    Plugin.Instance.StartCoroutine(Plugin.PhoenixReviveSequence(__instance, pid));
                    return false; 
                }
            }
            return true;
        }

        [HarmonyPostfix]
        [HarmonyPatch("sync___set_value_health")]
        static void Postfix(PlayerHealth __instance, float value, float __state)
        {
            if (!InstanceFinder.IsServer) return;

            float oldHP = __state; 
            float damage = oldHP - value;

            if (damage <= 0f) return;

            ClientInstance? client = __instance.GetComponent<PlayerValues>().sync___get_value_playerClient();
            if (client == null) return;

            int pid = client.PlayerId;
            if (Plugin.LobbyStats.ContainsKey(pid))
            {
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];

                Transform killerTransform = __instance.sync___get_value_killer();
                bool isSelfDamage = (killerTransform != null && killerTransform.root == __instance.transform.root);

                if (stats.reactiveArmorStacks > 0 && !isSelfDamage)
                {
                    if (UnityEngine.Random.value > (0.7f - (0.1f * stats.reactiveArmorStacks)))
                    {
                        Plugin.TriggerCustomExplosion(__instance.transform.position, __instance.gameObject, 5f, 10f);
                        stats.reactiveArmorSlowTimer = 2f;
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(PlayerHealth), "AddForce")]
    public class KnockbackPatch
    {
        static void Prefix(PlayerHealth __instance, Vector3 force, ref float factor)
        {
            ClientInstance client = __instance.GetComponent<PlayerValues>().sync___get_value_playerClient();
            if (client == null) return;

            int pid = client.PlayerId;
            if (Plugin.LobbyStats.ContainsKey(pid))
            {
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];
                factor *= Mathf.Pow(0.5f, stats.leadBootsUpgrades);
                factor *= (1.0f + stats.knockbackTakenPercent);
            }
        }
    }

    [HarmonyPatch(typeof(PlayerPickup))]
    public class ScavengerPickupPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("RpcLogic___SetObjectInHandServer_46969756")]
        static void Prefix(GameObject obj, out bool __state)
        {
            __state = false;
            if (obj != null)
            {
                ItemBehaviour item = obj.GetComponent<ItemBehaviour>();
                if (item != null && !item.isTaken)
                {
                    __state = true;
                }
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch("RpcLogic___SetObjectInHandServer_46969756")]
        static void Postfix(PlayerPickup __instance, GameObject obj, bool __state)
        {
            if (!InstanceFinder.IsServer || obj == null || !__state) return;

            PlayerValues pv = __instance.GetComponent<PlayerValues>();
            if (pv == null || pv.sync___get_value_playerClient() == null) return;

            int pid = pv.sync___get_value_playerClient().PlayerId;

            if (Plugin.LobbyStats.TryGetValue(pid, out StraftatPlayerStats stats))
            {
                if (stats.scavengerHeal > 0)
                {
                    PlayerHealth ph = pv.GetComponent<PlayerHealth>();
                    if (ph != null)
                    {
                        float healAmount = stats.scavengerHeal / 25f;
                        
                        float currentHP = ph.sync___get_value_health();
                        float newHP = Mathf.Min(currentHP + healAmount, ph.fullHealth);
                        
                        ph.sync___set_value_health(newHP, true);
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), "SpawnPlayer", typeof(int), typeof(int), typeof(Vector3), typeof(Quaternion))]
    public class RespawnResetPatch
    {
        static void Postfix(PlayerManager __instance)
        {
            if (!InstanceFinder.IsServer) return;

            ClientInstance clientScript = Traverse.Create(__instance).Field("ClientScript").GetValue<ClientInstance>();
            if (clientScript == null || __instance.player == null) return;
            
            int pid = clientScript.PlayerId;
            if (Plugin.LobbyStats.ContainsKey(pid))
            {
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];
                
                stats.plateArmorActive = stats.plateArmorUpgrades;
                stats.phoenixActive = stats.phoenixUpgrades;
                stats.growingPowerStacks = 0;
                stats.roundTimer = 0f;
                stats.tasteOfBloodTimer = 0f;
                stats.shadowAssassinTimer = 0f;
                stats.startingWeaponSpawned = false; 
                stats.frozenTimer = 0f;
                stats.reactiveArmorSlowTimer = 0f;

                Plugin.ApplyStatsToBody(__instance.player, stats);
                
                PlayerHealth ph = __instance.player.GetComponent<PlayerHealth>();
                if(ph != null) ph.sync___set_value_health(ph.fullHealth, true);
            }
        }
    }

    [HarmonyPatch(typeof(Weapon), "WeaponUpdate")]
    public class WeaponStatPatch
    {
        static void Postfix(Weapon __instance)
        {
            if (__instance.playerController == null) return;

            ClientInstance client = __instance.playerController.GetComponent<PlayerValues>().sync___get_value_playerClient();
            if (client == null) return;
            
            int pid = client.PlayerId;
            if (Plugin.LobbyStats.ContainsKey(pid))
            {
                StraftatPlayerStats stats = Plugin.LobbyStats[pid];
                int gunId = __instance.GetInstanceID();

                if (!Plugin.BaseGunStats.ContainsKey(gunId))
                {
                    Plugin.BaseGunStats[gunId] = new WeaponBaseStats
                    {
                        timeBetweenFire = __instance.timeBetweenFire, damage = __instance.damage,
                        headMultiplier = __instance.headMultiplier, minSpread = __instance.minSpread, maxSpread = __instance.maxSpread,
                        recoil = Traverse.Create(__instance).Field("recoil").GetValue<Vector3>(), ammoBuffed = false
                    };
                }

                WeaponBaseStats baseStats = Plugin.BaseGunStats[gunId];
                float currentSpeed = __instance.playerController.GetComponent<CharacterController>().velocity.magnitude;
                
                float dynamicDamage = stats.damageBonusPercent;
                if (stats.goblinStacks > 0 && __instance.playerController.isCrouching) dynamicDamage += (0.25f * stats.goblinStacks);
                if (stats.tomClancyStacks > 0 && __instance.playerController.isLeaning) dynamicDamage += (0.60f * stats.tomClancyStacks);
                if (stats.speedDemonStacks > 0 && currentSpeed > 10f) dynamicDamage += (currentSpeed * 0.05f * stats.speedDemonStacks);
                if (currentSpeed < 0.1f) dynamicDamage += stats.sniperDamageBonusPercent;
                if (currentSpeed > 8f) dynamicDamage += stats.runAndGunDamageBonusPercent;
                if (stats.growingPowerUpgrades > 0) dynamicDamage += (0.15f * stats.growingPowerStacks * stats.growingPowerUpgrades);

                float dynamicFireRate = stats.fireRateBonusPercent;
                if (stats.tasteOfBloodTimer > 0) dynamicFireRate += (0.25f * stats.tasteOfBloodUpgrades);
                if (stats.lastStandStacks > 0 && __instance.playerController.GetComponent<PlayerHealth>().sync___get_value_health() <= (__instance.playerController.GetComponent<PlayerHealth>().fullHealth * 0.25f)) dynamicFireRate += (0.5f * stats.lastStandStacks);
                if (stats.growingPowerUpgrades > 0) dynamicFireRate += (0.15f * stats.growingPowerStacks * stats.growingPowerUpgrades);

                __instance.timeBetweenFire = baseStats.timeBetweenFire / (1.0f + dynamicFireRate);
                __instance.damage = baseStats.damage * (1.0f + dynamicDamage);
                __instance.headMultiplier = baseStats.headMultiplier * (1.0f + stats.headshotBonusPercent);

                float spreadMult = Mathf.Max(0f, 1.0f + stats.recoilBonusPercent);
                __instance.minSpread = baseStats.minSpread * spreadMult;
                __instance.maxSpread = baseStats.maxSpread * spreadMult;
                Traverse.Create(__instance).Field("recoil").SetValue(baseStats.recoil * spreadMult);

                if (InstanceFinder.IsServer && !baseStats.ammoBuffed && stats.ammoBonusPercent > 0.0f)
                {
                    int currentAmmo = __instance.sync___get_value_currentAmmo();
                    if (currentAmmo > 0) __instance.sync___set_value_currentAmmo(Mathf.RoundToInt(currentAmmo * (1.0f + stats.ammoBonusPercent)), true);
                    baseStats.ammoBuffed = true;
                }
            }
        }
    }

    [HarmonyPatch(typeof(RoundManager), "RpcLogic___EndRoundObservers_3316948804")]
    public class RoundEndPatch
    {
        static void Postfix(int winningTeamId)
        {
            int totalPlayers = ClientInstance.playerInstances.Count;
            List<int> winners = ScoreManager.Instance.GetPlayerIdsForTeam(winningTeamId);
            int winnerCount = winners != null ? winners.Count : 1;
            
            Plugin.draftsPending = totalPlayers - winnerCount;
            Plugin.iAmTheLoser = true;
            
            if (winners != null)
            {
                foreach (int winnerId in winners)
                {
                    if (ClientInstance.playerInstances.ContainsKey(winnerId) && ClientInstance.playerInstances[winnerId].IsOwner)
                    {
                        Plugin.iAmTheLoser = false; break;
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.WaitForRoundStartCoroutineStart))]
    public class DelayRoundStartPatch
    {
        static bool Prefix(PlayerManager __instance)
        {
            if (Plugin.isFirstRound)
            {
                Plugin.isFirstRound = false;
                int totalPlayers = ClientInstance.playerInstances.Count;
                Plugin.draftsPending = totalPlayers > 0 ? totalPlayers : 2;
                Plugin.iAmTheLoser = true;
            }

            __instance.StartCoroutine(HandleRoundStartSequence(__instance));
            return false; 
        }

        static System.Collections.IEnumerator HandleRoundStartSequence(PlayerManager pm) 
        { 
            if (Plugin.draftsPending > 0)
            {
                if (Plugin.currentUpgradeUI == null)
                {
                    if (Plugin.iAmTheLoser) Plugin.Instance.SpawnUpgradeUI(); else Plugin.Instance.SpawnWaitingUI();
                }
                while (Plugin.draftsPending > 0) yield return null; 
            }
            
            yield return pm.StartCoroutine(pm.WaitForRoundStart()); 

            if (InstanceFinder.IsServer && pm.IsOwner) 
            {
                foreach (var kvp in ClientInstance.playerInstances)
                {
                    ClientInstance targetClient = kvp.Value;
                    if (targetClient == null) continue;

                    int pid = targetClient.PlayerId;
                    if (Plugin.LobbyStats.ContainsKey(pid))
                    {
                        StraftatPlayerStats stats = Plugin.LobbyStats[pid];

                        if (stats.startingWeaponStacks > 0 && !string.IsNullOrEmpty(stats.startingWeaponPrefab) && !stats.startingWeaponSpawned)
                        {
                            PlayerManager targetPM = targetClient.GetComponent<PlayerManager>();
                            
                            if (targetPM != null && targetPM.player != null)
                            {
                                if (SpawnerManager.NameToWeaponDict.TryGetValue(stats.startingWeaponPrefab, out GameObject prefab))
                                {
                                    stats.startingWeaponSpawned = true; 
                                    GameObject spawnedObj = UnityEngine.Object.Instantiate(prefab, targetPM.player.transform.position, Quaternion.identity);
                                    
                                    InstanceFinder.ServerManager.Spawn(spawnedObj);
                                    
                                    Weapon w = spawnedObj.GetComponent<Weapon>();
                                    if (w != null) w.sync___set_value_currentAmmo(stats.startingWeaponPrefab == "Propeller" ? stats.startingWeaponStacks * 10 : stats.startingWeaponStacks, true);

                                    int netId = spawnedObj.GetComponent<NetworkObject>().ObjectId;
                                    
                                    Plugin.Logger.LogInfo($"[StraftatRounds-DEBUG] SERVER spawned '{stats.startingWeaponPrefab}' for PID {pid}. NetID: {netId}");
                                    MyceliumNetwork.RPC(Plugin.MOD_ID, nameof(Plugin.RPC_SetPendingWeapon), ReliableType.Reliable, netId, pid);
                                }
                            }
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(ItemBehaviour), "Start")]
    public class PreventItemBehaviourCrashPatch
    {
        static void Prefix(ItemBehaviour __instance)
        {
            if (__instance.transform.parent == null || __instance.isTaken)
            {
                __instance.dispenserStart = true;
            }
        }
    }

    [HarmonyPatch(typeof(FirstPersonController), "Jump")]
    public class JumpTranspilerPatch
    {
        static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            // 1. Get the methods we are looking for and injecting
            MethodInfo playSoundMethod = AccessTools.Method(typeof(FirstPersonController), "PlaySoundServer");
            MethodInfo triggerMethod = AccessTools.Method(typeof(Plugin), nameof(Plugin.ExecuteJumpUpgrades));

            foreach (var instruction in instructions)
            {
                // 2. Yield the original instruction back into the game
                yield return instruction;

                // 3. Did we just pass the instruction that calls PlaySoundServer?
                if (instruction.opcode == OpCodes.Call && (MethodInfo)instruction.operand == playSoundMethod)
                {
                    Plugin.Logger.LogInfo("[Transpiler] Found PlaySoundServer call! Injecting jump upgrade trigger...");

                    // 4. Inject our custom code right after the sound plays!
                    // Ldarg_0 pushes "this" (the FirstPersonController instance) onto the stack
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    
                    // Call our static helper method, consuming the FirstPersonController we just pushed
                    yield return new CodeInstruction(OpCodes.Call, triggerMethod);
                }
            }
        }
    }
}