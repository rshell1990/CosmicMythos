using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style 1-to-6 Pip Cosmic Dice Shrine ("Astral Die"):
    /// 1: Reroll equipped passive Relics & Active Relic (D4)
    /// 2: Reroll loose floor pickups in this room (D20)
    /// 3: Reroll loose pickups & unclaimed pedestals across the entire floor
    /// 4: Reroll pedestals in this room (D6)
    /// 5: Regenerate & replay the current floor ("Forget The ~")
    /// 6: Chaos Roll — reroll equipped Relics + room pedestals + room pickups (D100)
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class AstralDiceAltar2D : MonoBehaviour
    {
        [Header("Die Face (0 = Auto-Roll 1-6)")]
        [Range(0, 6)] public int pipFace = 0;
        public KeyCode interactKey = KeyCode.F;
        public TextMeshPro worldLabel;

        [Header("Reroll Pools")]
        public List<EmotionItemData> relicPool = new List<EmotionItemData>();
        public List<ActiveRelicData> activeRelicPool = new List<ActiveRelicData>();
        public List<GameObject> pickupPool = new List<GameObject>();

        private int _resolvedPips;
        private bool _consumed;
        private bool _playerInRange;
        private GameObject _playerObj;

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Start()
        {
            _resolvedPips = (pipFace >= 1 && pipFace <= 6) ? pipFace : Random.Range(1, 7);
            UpdateLabel();
        }

        private void Update()
        {
            if (_playerInRange && !_consumed && Input.GetKeyDown(interactKey))
            {
                TriggerDiceEffect();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = true;
            _playerObj = other.gameObject;

            if (!_consumed)
            {
                InteractionPromptHUD.Instance?.ShowPrompt(
                    this,
                    $"[{interactKey}] Activate {_resolvedPips}-Pip Astral Die ({GetEffectSummary(_resolvedPips)})"
                );
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            _playerInRange = false;
            InteractionPromptHUD.Instance?.HidePrompt(this);
        }

        public void TriggerDiceEffect()
        {
            if (_consumed || _playerObj == null) return;
            _consumed = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);

            CosmicAudioManager.Instance?.PlaySoulFire();
            CosmicVFXSpawner.Instance?.SpawnBurst(transform.position, new Color(0.55f, 0.92f, 1f), 22, 6.5f, 0.42f, 0.32f);
            CosmicCamera2D.Instance?.Shake(0.28f, 0.18f);

            switch (_resolvedPips)
            {
                case 1:
                    RerollPlayerEquipment();
                    CosmicModalUIController.Instance?.ShowPickupBanner("1-PIP ASTRAL DIE", "Equipped Relics & Active Relic transmuted!");
                    break;

                case 2:
                {
                    int drops = ActiveRelicHolder.RerollLoosePickupsInRange(transform.position, 16f, pickupPool);
                    CosmicModalUIController.Instance?.ShowPickupBanner("2-PIP ASTRAL DIE", $"Transmuted {drops} room pickup(s)!");
                    break;
                }

                case 3:
                {
                    int drops = ActiveRelicHolder.RerollLoosePickupsInRange(transform.position, 9999f, pickupPool);
                    int peds = ActiveRelicHolder.RerollPedestalsInRange(transform.position, 9999f);
                    CosmicModalUIController.Instance?.ShowPickupBanner("3-PIP ASTRAL DIE", $"Floor rerolled: {peds} pedestal(s), {drops} pickup(s)!");
                    break;
                }

                case 4:
                {
                    int peds = ActiveRelicHolder.RerollPedestalsInRange(transform.position, 16f);
                    CosmicModalUIController.Instance?.ShowPickupBanner("4-PIP ASTRAL DIE", $"Rerolled {peds} pedestal(s) in this chamber!");
                    break;
                }

                case 5:
                    CosmicRunManager.Instance?.RerollCurrentFloorForDice();
                    return;

                case 6:
                {
                    RerollPlayerEquipment();
                    int peds = ActiveRelicHolder.RerollPedestalsInRange(transform.position, 16f);
                    int drops = ActiveRelicHolder.RerollLoosePickupsInRange(transform.position, 16f, pickupPool);
                    CosmicModalUIController.Instance?.ShowPickupBanner("6-PIP CHAOS DIE", $"Inventory + {peds} pedestal(s) + {drops} drop(s) rerolled!");
                    break;
                }
            }

            if (TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = new Color(0.32f, 0.35f, 0.45f, 0.65f);
            }
            UpdateLabel();
        }

        private void RerollPlayerEquipment()
        {
            if (_playerObj.TryGetComponent(out SiblingInventory inv))
            {
                inv.RerollOwnedRelics(relicPool);
            }

            if (activeRelicPool != null && activeRelicPool.Count > 0 && _playerObj.TryGetComponent(out ActiveRelicHolder activeHolder) && activeHolder.equippedActiveRelic != null)
            {
                ActiveRelicData current = activeHolder.equippedActiveRelic;
                List<ActiveRelicData> choices = new List<ActiveRelicData>();
                for (int i = 0; i < activeRelicPool.Count; i++)
                {
                    if (activeRelicPool[i] != null && activeRelicPool[i] != current)
                    {
                        choices.Add(activeRelicPool[i]);
                    }
                }
                if (choices.Count > 0)
                {
                    ActiveRelicData next = choices[Random.Range(0, choices.Count)];
                    activeHolder.EquipActiveRelic(next);
                    activeHolder.currentCharge = next.maxChargeRequirement;
                }
            }
        }

        private void UpdateLabel()
        {
            if (worldLabel != null)
            {
                worldLabel.text = _consumed ? "Die Spent" : $"DIE [{_resolvedPips}]\n[F]";
            }
        }

        private static string GetEffectSummary(int pips)
        {
            switch (pips)
            {
                case 1: return "Reroll Equipped Relics";
                case 2: return "Reroll Room Pickups";
                case 3: return "Reroll Whole Floor";
                case 4: return "Reroll Room Pedestals";
                case 5: return "Restart Current Floor";
                case 6: return "Chaos Reroll All";
                default: return "Cosmic Roll";
            }
        }
    }
}
