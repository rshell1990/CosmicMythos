using UnityEngine;

namespace CosmicMythos
{
    public class ShatterSparkExplosive2D : MonoBehaviour
    {
        [Header("Detonation Settings")]
        public float fuseDuration = 1.6f;
        public float blastRadius = 4.5f;
        public float blastDamage = 65f;
        public GameObject explosionVFXPrefab;

        private float _timer;

        private void Update()
        {
            _timer += Time.deltaTime;
            float pulse = 1f + Mathf.Sin(_timer * 18f) * 0.12f;
            transform.localScale = Vector3.one * pulse;

            if (_timer >= fuseDuration)
            {
                Detonate();
            }
        }

        private void Detonate()
        {
            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
            CosmicCamera2D.Instance?.Shake(0.35f, 0.24f);

            if (explosionVFXPrefab != null)
            {
                Instantiate(explosionVFXPrefab, transform.position, Quaternion.identity);
            }

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth health))
                {
                    health.TakeDamage(blastDamage);
                }

                if (hit.TryGetComponent(out SecretWallBarrier2D secretWall))
                {
                    secretWall.RevealSecretPassage();
                }

                if (hit.TryGetComponent(out BreakableRock2D rock))
                {
                    rock.Shatter();
                }

                if (hit.TryGetComponent(out BreakablePot2D pot))
                {
                    pot.BreakNow();
                }

                if (hit.TryGetComponent(out ShopRerollAltar2D reroll))
                {
                    reroll.RerollAllPedestalsInRoom();
                }

                if (hit.TryGetComponent(out VolatileCoreProp2D volatileCore))
                {
                    volatileCore.Detonate();
                }

                if (hit.TryGetComponent(out ShopDonationBox2D vault))
                {
                    vault.BombWithdraw();
                }

                if (hit.TryGetComponent(out ShopkeeperEffigy2D effigy))
                {
                    effigy.Shatter();
                }

                if (hit.TryGetComponent(out CosmicSlotMachine2D slotMachine))
                {
                    slotMachine.BombDestroy();
                }

                if (hit.TryGetComponent(out PrayerStatueBoss2D prayerStatue))
                {
                    prayerStatue.AwakenFromBomb();
                }
            }

            Destroy(gameObject);
        }
    }
}
