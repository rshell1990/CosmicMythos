using System;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Tracks Cosmic Dust (Money), Astral Keys, and Shatter Sparks (Bombs) for the current run.
    /// </summary>
    public class RunCurrencyWallet : MonoBehaviour
    {
        public int cosmicDust = 15;
        public int astralKeys = 1;
        public int shatterSparks = 2;

        [Header("Floor-Scoped Golden Consumables")]
        public bool hasGoldenKey = false;
        public bool hasGoldenSpark = false;

        public event Action OnCurrencyChanged;

        public void AddDust(int amount)
        {
            if (amount <= 0) return;
            cosmicDust += amount;
            OnCurrencyChanged?.Invoke();
        }

        public void AddKeys(int amount)
        {
            if (amount <= 0) return;
            astralKeys += amount;
            OnCurrencyChanged?.Invoke();
        }

        public void AddShatterSparks(int amount)
        {
            if (amount <= 0) return;
            shatterSparks += amount;
            OnCurrencyChanged?.Invoke();
        }

        public bool TrySpendDust(int amount)
        {
            if (cosmicDust < amount) return false;
            cosmicDust -= amount;
            OnCurrencyChanged?.Invoke();
            return true;
        }

        public void GrantGoldenKey()
        {
            hasGoldenKey = true;
            OnCurrencyChanged?.Invoke();
        }

        public void GrantGoldenSpark()
        {
            hasGoldenSpark = true;
            OnCurrencyChanged?.Invoke();
        }

        public void ResetFloorGoldenFlags()
        {
            if (!hasGoldenKey && !hasGoldenSpark) return;
            hasGoldenKey = false;
            hasGoldenSpark = false;
            OnCurrencyChanged?.Invoke();
        }

        public bool TryUseKey()
        {
            if (hasGoldenKey) return true;
            if (astralKeys <= 0) return false;
            astralKeys--;
            OnCurrencyChanged?.Invoke();
            return true;
        }

        public bool TryUseShatterSpark()
        {
            if (hasGoldenSpark) return true;
            if (shatterSparks <= 0) return false;
            shatterSparks--;
            OnCurrencyChanged?.Invoke();
            return true;
        }

        public void ResetForNewRun(int startDust = 15, int startKeys = 1, int startSparks = 2)
        {
            cosmicDust = startDust;
            astralKeys = startKeys;
            shatterSparks = startSparks;
            hasGoldenKey = false;
            hasGoldenSpark = false;
            OnCurrencyChanged?.Invoke();
        }
    }
}
