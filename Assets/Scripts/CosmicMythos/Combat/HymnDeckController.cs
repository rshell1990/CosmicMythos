using System;
using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Manages equipped Hymns, per-spell charges, God Devotion tallies, and L1/R1/L2 deck navigation:
    /// - Tap L1/L2: cycle backward (-1)
    /// - Hold L1: snap to first card (Slot 0)
    /// - Tap R1: cycle forward (+1)
    /// - Hold R1: snap to last card (Slot Count - 1)
    /// </summary>
    public class HymnDeckController : MonoBehaviour
    {
        [Serializable]
        public class RuntimeHymnSlot
        {
            public HymnAttackData data;
            public int currentCharges;
            public float rechargeTimer;

            public RuntimeHymnSlot(HymnAttackData hymnData, int bonusCharges)
            {
                data = hymnData;
                currentCharges = hymnData.maxCharges > 0 ? hymnData.maxCharges + bonusCharges : 0;
            }
        }

        [Header("Starter Loadout")]
        public HymnAttackData starterHymn;

        [Header("Runtime Deck & Devotion")]
        public List<RuntimeHymnSlot> equippedHymns = new List<RuntimeHymnSlot>();
        public int activeSlotIndex = 0;

        [Header("Shoulder Controls (L1 / R1 / L2)")]
        [Tooltip("Seconds held before snapping to First (L1) or Last (R1) Hymn")]
        public float holdThreshold = 0.22f;
        public KeyCode l1KeyboardFallback = KeyCode.Q;
        public KeyCode r1KeyboardFallback = KeyCode.E;
        public KeyCode l2GamepadButton = KeyCode.JoystickButton6;

        private float _l1HoldTimer;
        private bool _l1HoldTriggered;
        private float _r1HoldTimer;
        private bool _r1HoldTriggered;

        private readonly Dictionary<GodAspect, int> _godDevotion = new Dictionary<GodAspect, int>();
        private SiblingStats _stats;

        public event Action OnDeckChanged;

        private void Awake()
        {
            _stats = GetComponent<SiblingStats>();
            foreach (GodAspect god in Enum.GetValues(typeof(GodAspect)))
            {
                if (god != GodAspect.None) _godDevotion[god] = 0;
            }
        }

        private void Start()
        {
            if (starterHymn != null && equippedHymns.Count == 0)
            {
                AddHymn(starterHymn);
            }
            else if (equippedHymns.Count > 0)
            {
                RecalculateDevotion();
            }
        }

        private void Update()
        {
            UpdateCharges();
            HandleDeckNavigationInput();
        }

        private void HandleDeckNavigationInput()
        {
            if (equippedHymns.Count <= 1) return;

            // L1 / LB: Tap = Previous (-1) | Hold = First Card (Index 0)
            bool l1Down = Input.GetKeyDown(KeyCode.JoystickButton4) || Input.GetKeyDown(l1KeyboardFallback);
            bool l1Held = Input.GetKey(KeyCode.JoystickButton4) || Input.GetKey(l1KeyboardFallback);
            bool l1Up = Input.GetKeyUp(KeyCode.JoystickButton4) || Input.GetKeyUp(l1KeyboardFallback);

            if (l1Down)
            {
                _l1HoldTimer = 0f;
                _l1HoldTriggered = false;
            }

            if (l1Held && !_l1HoldTriggered)
            {
                _l1HoldTimer += Time.deltaTime;
                if (_l1HoldTimer >= holdThreshold)
                {
                    SelectFirstHymn();
                    _l1HoldTriggered = true;
                }
            }

            if (l1Up)
            {
                if (!_l1HoldTriggered)
                {
                    CycleHymn(-1);
                }
                _l1HoldTimer = 0f;
                _l1HoldTriggered = false;
            }

            // L2 tap alias: step backward through cards
            if (Input.GetKeyDown(l2GamepadButton))
            {
                CycleHymn(-1);
            }

            // R1 / RB: Tap = Next (+1) | Hold = Last Card (Index Count - 1)
            bool r1Down = Input.GetKeyDown(KeyCode.JoystickButton5) || Input.GetKeyDown(r1KeyboardFallback);
            bool r1Held = Input.GetKey(KeyCode.JoystickButton5) || Input.GetKey(r1KeyboardFallback);
            bool r1Up = Input.GetKeyUp(KeyCode.JoystickButton5) || Input.GetKeyUp(r1KeyboardFallback);

            if (r1Down)
            {
                _r1HoldTimer = 0f;
                _r1HoldTriggered = false;
            }

            if (r1Held && !_r1HoldTriggered)
            {
                _r1HoldTimer += Time.deltaTime;
                if (_r1HoldTimer >= holdThreshold)
                {
                    SelectLastHymn();
                    _r1HoldTriggered = true;
                }
            }

            if (r1Up)
            {
                if (!_r1HoldTriggered)
                {
                    CycleHymn(1);
                }
                _r1HoldTimer = 0f;
                _r1HoldTriggered = false;
            }
        }

        public void CycleHymn(int step)
        {
            if (equippedHymns.Count == 0) return;
            activeSlotIndex = (activeSlotIndex + step + equippedHymns.Count) % equippedHymns.Count;
            CosmicAudioManager.Instance?.PlayCardCycle();
        }

        public void SelectFirstHymn()
        {
            if (equippedHymns.Count == 0) return;
            activeSlotIndex = 0;
            CosmicAudioManager.Instance?.PlayCardCycle();
        }

        public void SelectLastHymn()
        {
            if (equippedHymns.Count == 0) return;
            activeSlotIndex = equippedHymns.Count - 1;
            CosmicAudioManager.Instance?.PlayCardCycle();
        }

        private void UpdateCharges()
        {
            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;

            for (int i = 0; i < equippedHymns.Count; i++)
            {
                RuntimeHymnSlot slot = equippedHymns[i];
                if (slot.data == null || slot.data.maxCharges <= 0) continue;

                int effectiveMax = slot.data.maxCharges + bonusCharges;
                if (slot.currentCharges < effectiveMax)
                {
                    slot.rechargeTimer += Time.deltaTime;
                    if (slot.rechargeTimer >= slot.data.chargeRechargeTime)
                    {
                        slot.currentCharges++;
                        slot.rechargeTimer = 0f;
                    }
                }
            }
        }

        public int FindSlotIndex(HymnAttackData hymn)
        {
            if (hymn == null) return -1;
            for (int i = 0; i < equippedHymns.Count; i++)
            {
                if (equippedHymns[i].data == hymn) return i;
            }
            return -1;
        }

        public bool HasHymnOrUpgrade(HymnAttackData hymn)
        {
            if (hymn == null) return false;
            if (FindSlotIndex(hymn) >= 0) return true;
            return hymn.upgradedVersion != null && FindSlotIndex(hymn.upgradedVersion) >= 0;
        }

        public void AddHymn(HymnAttackData newHymn)
        {
            if (newHymn == null) return;

            int existingIdx = FindSlotIndex(newHymn);
            if (existingIdx >= 0 && newHymn.upgradedVersion != null && UpgradeHymn(existingIdx))
            {
                return;
            }

            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;

            equippedHymns.Add(new RuntimeHymnSlot(newHymn, bonusCharges));
            RecalculateDevotion();
            OnDeckChanged?.Invoke();
        }

        public bool UpgradeHymn(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= equippedHymns.Count) return false;

            HymnAttackData upgraded = equippedHymns[slotIndex].data.upgradedVersion;
            if (upgraded == null) return false;

            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;
            equippedHymns[slotIndex] = new RuntimeHymnSlot(upgraded, bonusCharges);
            RecalculateDevotion();
            OnDeckChanged?.Invoke();
            return true;
        }

        public bool RemoveHymn(int slotIndex)
        {
            if (equippedHymns.Count <= 1 || slotIndex < 0 || slotIndex >= equippedHymns.Count) return false;

            equippedHymns.RemoveAt(slotIndex);
            activeSlotIndex = Mathf.Clamp(activeSlotIndex, 0, equippedHymns.Count - 1);
            RecalculateDevotion();
            OnDeckChanged?.Invoke();
            return true;
        }

        public void RefillAllCharges()
        {
            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;
            for (int i = 0; i < equippedHymns.Count; i++)
            {
                RuntimeHymnSlot slot = equippedHymns[i];
                if (slot.data != null && slot.data.maxCharges > 0)
                {
                    slot.currentCharges = slot.data.maxCharges + bonusCharges;
                    slot.rechargeTimer = 0f;
                }
            }
        }

        public bool HasAnyDepletedChargedHymn()
        {
            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;
            for (int i = 0; i < equippedHymns.Count; i++)
            {
                RuntimeHymnSlot slot = equippedHymns[i];
                if (slot.data != null && slot.data.maxCharges > 0 && slot.currentCharges < slot.data.maxCharges + bonusCharges)
                {
                    return true;
                }
            }
            return false;
        }

        public void RefundOneChargeToActiveOrFirst()
        {
            int bonusCharges = _stats != null ? _stats.BonusCharges : 0;
            for (int i = 0; i < equippedHymns.Count; i++)
            {
                int idx = (activeSlotIndex + i) % equippedHymns.Count;
                RuntimeHymnSlot slot = equippedHymns[idx];
                if (slot.data == null || slot.data.maxCharges <= 0) continue;

                int maxC = slot.data.maxCharges + bonusCharges;
                if (slot.currentCharges < maxC)
                {
                    slot.currentCharges++;
                    slot.rechargeTimer = 0f;
                    return;
                }
            }
        }

        public bool TryConsumeCast(out HymnAttackData castHymn, out float recastDelay, out bool wasChargedSpell)
        {
            castHymn = null;
            recastDelay = 0.2f;
            wasChargedSpell = false;

            if (equippedHymns.Count == 0) return false;

            RuntimeHymnSlot active = equippedHymns[activeSlotIndex];
            if (active.data == null) return false;

            if (active.data.maxCharges > 0)
            {
                if (active.currentCharges <= 0) return false;
                active.currentCharges--;
                wasChargedSpell = true;
            }

            float cadence = _stats != null ? _stats.Cadence : 1f;
            castHymn = active.data;
            recastDelay = active.data.baseRecastDelay / Mathf.Max(0.25f, cadence);
            return true;
        }

        private void RecalculateDevotion()
        {
            foreach (GodAspect god in new List<GodAspect>(_godDevotion.Keys))
            {
                _godDevotion[god] = 0;
            }

            foreach (RuntimeHymnSlot slot in equippedHymns)
            {
                if (slot.data == null) continue;
                foreach (GodDevotionGrant grant in slot.data.devotionGrants)
                {
                    if (grant.god != GodAspect.None)
                    {
                        _godDevotion[grant.god] += grant.amount;
                    }
                }
            }
        }

        public int GetDevotion(GodAspect god)
        {
            return _godDevotion.TryGetValue(god, out int val) ? val : 0;
        }

        public void ResetDeckForNewRun()
        {
            equippedHymns.Clear();
            activeSlotIndex = 0;
            if (starterHymn != null) AddHymn(starterHymn);
            else
            {
                RecalculateDevotion();
                OnDeckChanged?.Invoke();
            }
        }
    }
}
