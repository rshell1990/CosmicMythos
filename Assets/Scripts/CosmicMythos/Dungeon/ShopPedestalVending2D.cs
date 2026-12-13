using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// 2D Shop pedestal selling Relics, Pixies, Echoes, Shatter Sparks, Astral Keys, or Soul Healing.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ShopPedestalVending2D : MonoBehaviour
    {
        public enum MerchandiseType { RandomAny, Relic, ActiveRelic, Pixie, EchoConsumable, ShatterSparkPack, AstralKey, SoulHeal, SoulFire, StarlightCell }

        [Header("Vending Configuration")]
        public MerchandiseType merchandiseType = MerchandiseType.RandomAny;
        public int baseDustPrice = 15;
        public float soulFirePackAmount = 25f;
        public KeyCode purchaseKey = KeyCode.F;

        [Header("Item Pools")]
        public List<EmotionItemData> relicPool = new List<EmotionItemData>();
        public List<ActiveRelicData> activeRelicPool = new List<ActiveRelicData>();
        public List<PixieData> pixiePool = new List<PixieData>();
        public List<EchoConsumableData> echoPool = new List<EchoConsumableData>();

        [Header("2D World Visuals & Price Tag")]
        public Transform displayAnchor;
        public SpriteRenderer displayIconRenderer;
        public TextMeshPro worldPriceText;
        public TextMeshPro worldNameText;
        public GameObject soldOutVFX;

        private EmotionItemData _rolledRelic;
        private ActiveRelicData _rolledActiveRelic;
        private PixieData _rolledPixie;
        private EchoConsumableData _rolledEcho;
        private MerchandiseType _resolvedType;
        private int _finalPrice;
        private int _restockSurcharge;
        private bool _isSold;
        private bool _playerInRange;
        private GameObject _playerObj;
        private Vector3 _anchorBaseLocalPos;

        private void Start()
        {
            if (displayAnchor != null) _anchorBaseLocalPos = displayAnchor.localPosition;
            StockPedestal();
        }

        private void Update()
        {
            if (displayAnchor != null && !_isSold)
            {
                Vector3 pos = _anchorBaseLocalPos;
                pos.y += Mathf.Sin(Time.time * 2.5f) * 0.08f;
                displayAnchor.localPosition = pos;
            }

            if (_playerInRange && !_isSold && Input.GetKeyDown(purchaseKey))
            {
                AttemptPurchase();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = true;
                _playerObj = other.gameObject;
                if (!_isSold)
                {
                    string itemLabel = worldNameText != null ? worldNameText.text : _resolvedType.ToString();
                    InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{purchaseKey}] Buy {itemLabel} ({_finalPrice} Dust)");
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _playerInRange = false;
                InteractionPromptHUD.Instance?.HidePrompt(this);
            }
        }

        public void StockPedestal()
        {
            _isSold = false;
            _resolvedType = merchandiseType;
            if (_resolvedType == MerchandiseType.RandomAny)
            {
                MerchandiseType[] options =
                {
                    MerchandiseType.Relic,
                    MerchandiseType.ActiveRelic,
                    MerchandiseType.Pixie,
                    MerchandiseType.EchoConsumable,
                    MerchandiseType.ShatterSparkPack,
                    MerchandiseType.AstralKey,
                    MerchandiseType.SoulHeal,
                    MerchandiseType.SoulFire,
                    MerchandiseType.StarlightCell
                };
                _resolvedType = options[Random.Range(0, options.Length)];
            }

            switch (_resolvedType)
            {
                case MerchandiseType.Relic:
                    if (relicPool.Count > 0)
                    {
                        _rolledRelic = relicPool[Random.Range(0, relicPool.Count)];
                        _finalPrice = baseDustPrice;
                        SetDisplay(_rolledRelic.itemName, _rolledRelic.icon, _finalPrice);
                    }
                    break;

                case MerchandiseType.ActiveRelic:
                    if (activeRelicPool.Count > 0)
                    {
                        _rolledActiveRelic = activeRelicPool[Random.Range(0, activeRelicPool.Count)];
                        _finalPrice = baseDustPrice;
                        SetDisplay(_rolledActiveRelic.relicName, _rolledActiveRelic.icon, _finalPrice);
                    }
                    break;

                case MerchandiseType.Pixie:
                    if (pixiePool.Count > 0)
                    {
                        _rolledPixie = pixiePool[Random.Range(0, pixiePool.Count)];
                        _finalPrice = Mathf.RoundToInt(baseDustPrice * 0.85f);
                        SetDisplay($"Pixie: {_rolledPixie.pixieName}", _rolledPixie.icon, _finalPrice);
                    }
                    break;

                case MerchandiseType.EchoConsumable:
                    if (echoPool.Count > 0)
                    {
                        _rolledEcho = echoPool[Random.Range(0, echoPool.Count)];
                        _finalPrice = 8;
                        SetDisplay(_rolledEcho.echoName, _rolledEcho.icon, _finalPrice);
                    }
                    break;

                case MerchandiseType.ShatterSparkPack:
                    _finalPrice = 6;
                    SetDisplay("2x Shatter Sparks", null, _finalPrice);
                    break;

                case MerchandiseType.AstralKey:
                    _finalPrice = 7;
                    SetDisplay("Astral Key", null, _finalPrice);
                    break;

                case MerchandiseType.SoulHeal:
                    _finalPrice = 5;
                    SetDisplay("Restore 35 Life", null, _finalPrice);
                    break;

                case MerchandiseType.SoulFire:
                    _finalPrice = 8;
                    SetDisplay($"Soul Fire (+{Mathf.RoundToInt(soulFirePackAmount)})", null, _finalPrice);
                    break;

                case MerchandiseType.StarlightCell:
                    _finalPrice = 5;
                    SetDisplay("Starlight Cell (Full Charge)", null, _finalPrice);
                    break;
            }
        }

        private void SetDisplay(string itemTitle, Sprite icon, int price)
        {
            price += _restockSurcharge;
            if (ShopDonationBox2D.IsShopDiscountActive())
            {
                price = Mathf.Max(3, Mathf.RoundToInt(price * 0.75f));
            }
            if (SiblingInventory.HasShopDiscountActive)
            {
                price = Mathf.Max(1, Mathf.RoundToInt(price * 0.5f));
            }
            _finalPrice = price;

            bool blind = FloorCurseManager.IsBlindCurseActive;
            if (worldNameText != null) worldNameText.text = blind ? "???" : itemTitle;
            if (worldPriceText != null) worldPriceText.text = $"{price} Dust";
            if (displayIconRenderer != null)
            {
                displayIconRenderer.sprite = icon;
                displayIconRenderer.enabled = icon != null;
                displayIconRenderer.color = blind ? new Color(0.18f, 0.14f, 0.25f, 1f) : Color.white;
            }
        }

        public void AttemptPurchase()
        {
            if (_isSold || _playerObj == null) return;

            RunCurrencyWallet wallet = _playerObj.GetComponent<RunCurrencyWallet>();
            if (wallet == null || wallet.cosmicDust < _finalPrice) return;

            bool granted = false;

            switch (_resolvedType)
            {
                case MerchandiseType.Relic:
                    if (_rolledRelic != null && _playerObj.TryGetComponent(out SiblingInventory inv))
                    {
                        inv.AddRelic(_rolledRelic);
                        granted = true;
                    }
                    break;

                case MerchandiseType.ActiveRelic:
                    if (_rolledActiveRelic != null && _playerObj.TryGetComponent(out ActiveRelicHolder activeHolder))
                    {
                        activeHolder.EquipActiveRelic(_rolledActiveRelic, transform.position);
                        granted = true;
                    }
                    break;

                case MerchandiseType.Pixie:
                    if (_rolledPixie != null && _playerObj.TryGetComponent(out PixieHolder pixieHolder))
                    {
                        pixieHolder.EquipPixie(_rolledPixie, transform.position);
                        granted = true;
                    }
                    break;

                case MerchandiseType.EchoConsumable:
                    if (_rolledEcho != null && _playerObj.TryGetComponent(out EchoHolder echoHolder))
                    {
                        granted = echoHolder.PickupEcho(_rolledEcho);
                    }
                    break;

                case MerchandiseType.ShatterSparkPack:
                    wallet.AddShatterSparks(2);
                    granted = true;
                    break;

                case MerchandiseType.AstralKey:
                    wallet.AddKeys(1);
                    granted = true;
                    break;

                case MerchandiseType.SoulHeal:
                    if (_playerObj.TryGetComponent(out CosmicHealth health) && health.currentHealth < health.maxHealth)
                    {
                        health.Heal(35f);
                        granted = true;
                    }
                    break;

                case MerchandiseType.SoulFire:
                    if (_playerObj.TryGetComponent(out CosmicHealth soulHealth))
                    {
                        granted = soulHealth.AddSoulFire(soulFirePackAmount);
                    }
                    break;

                case MerchandiseType.StarlightCell:
                    bool activeCharged = _playerObj.TryGetComponent(out ActiveRelicHolder chargeHolder)
                        && chargeHolder.TryRechargeFromBattery(100f, fullRecharge: true);
                    bool hymnsCharged = false;
                    if (_playerObj.TryGetComponent(out HymnDeckController chargeDeck) && chargeDeck.HasAnyDepletedChargedHymn())
                    {
                        chargeDeck.RefillAllCharges();
                        hymnsCharged = true;
                    }
                    granted = activeCharged || hymnsCharged;
                    break;
            }

            if (granted && wallet.TrySpendDust(_finalPrice))
            {
                CompleteSale();
            }
        }

        private void CompleteSale()
        {
            if (SiblingInventory.HasShopRestock)
            {
                _restockSurcharge += 4;
                if (soldOutVFX != null) Instantiate(soldOutVFX, transform.position, Quaternion.identity);
                CosmicVFXSpawner.Instance?.SpawnHitSparks(transform.position, Color.cyan);
                StockPedestal();
                if (_playerInRange && worldNameText != null)
                {
                    InteractionPromptHUD.Instance?.ShowPrompt(this, $"[{purchaseKey}] Buy {worldNameText.text} ({_finalPrice} Dust)");
                }
                return;
            }

            _isSold = true;
            InteractionPromptHUD.Instance?.HidePrompt(this);
            if (worldPriceText != null) worldPriceText.text = "SOLD";
            if (displayIconRenderer != null) displayIconRenderer.enabled = false;
            if (soldOutVFX != null) Instantiate(soldOutVFX, transform.position, Quaternion.identity);
        }
    }
}
