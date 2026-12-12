using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Dr. Fetus / Ipecac-style Explosive Orb projectile fired by ExplosiveOrb Hymns:
    /// flies along aim vector and detonates on impact or reach expiration,
    /// damaging enemy clusters, cracking rocks/pots, and revealing Secret Room walls.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExplosiveOrbProjectile2D : MonoBehaviour
    {
        public float blastRadius = 2.65f;
        public float damage = 32f;
        public float speed = 13f;
        public float lifetime = 0.85f;

        [HideInInspector] public Transform ownerTransform;
        [HideInInspector] public StarTearModule starModule;
        [HideInInspector] public CosmicWispSwarmModule wispModule;

        private readonly List<ProjectileBehaviorModule> _modules = new List<ProjectileBehaviorModule>();
        private Vector2 _dir;
        private float _timer;
        private bool _detonated;

        public void Initialize(
            Vector2 dir,
            float orbSpeed,
            float orbDamage,
            float orbLifetime,
            Transform owner,
            IReadOnlyList<ProjectileBehaviorModule> activeModules = null)
        {
            _dir = dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
            speed = orbSpeed;
            damage = orbDamage;
            lifetime = orbLifetime;
            ownerTransform = owner;
            _timer = 0f;
            _detonated = false;

            _modules.Clear();
            if (activeModules != null)
            {
                for (int i = 0; i < activeModules.Count; i++)
                {
                    if (activeModules[i] != null) _modules.Add(activeModules[i]);
                }
            }

            float scale = Mathf.Clamp(0.95f + (damage / 50f) * 0.35f, 0.85f, 1.55f);
            transform.localScale = Vector3.one * scale;
        }

        private void Awake()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        private void Update()
        {
            if (_detonated) return;

            transform.position += (Vector3)(_dir * (speed * Time.deltaTime));
            transform.Rotate(0f, 0f, 180f * Time.deltaTime);

            _timer += Time.deltaTime;
            if (_timer >= lifetime)
            {
                Detonate();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_detonated) return;
            if (other.CompareTag("Enemy") || other.CompareTag("Environment"))
            {
                Detonate();
            }
        }

        private void Detonate()
        {
            if (_detonated) return;
            _detonated = true;

            CosmicAudioManager.Instance?.PlayExplosion();
            CosmicVFXSpawner.Instance?.SpawnExplosionBurst(transform.position);
            CosmicCamera2D.Instance?.Shake(0.24f, 0.16f);

            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, blastRadius);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider2D hit = hits[i];
                if (hit.CompareTag("Enemy") && hit.TryGetComponent(out CosmicHealth hp))
                {
                    hp.TakeDamage(damage);
                    CosmicStatusEffects2D.ApplyBurn(hit.gameObject, Mathf.Max(3f, damage * 0.25f), 2.5f);
                    if (_modules.Count > 0)
                    {
                        for (int m = 0; m < _modules.Count; m++)
                        {
                            _modules[m].OnDirectAttackHit(ownerTransform, hit, damage, hit.transform.position);
                        }
                    }
                    else
                    {
                        wispModule?.TrySpawnWisp(ownerTransform, hit.transform.position);
                    }
                    if (hit.TryGetComponent(out CosmicEnemyAI2D ai))
                    {
                        Vector2 push = ((Vector2)(hit.transform.position - transform.position)).normalized;
                        ai.ApplyKnockback(push * 6f);
                    }
                }
                else if (hit.TryGetComponent(out BreakableRock2D rock))
                {
                    rock.Shatter();
                }
                else if (hit.TryGetComponent(out BreakablePot2D pot))
                {
                    pot.BreakNow();
                }
                else if (hit.TryGetComponent(out SecretWallBarrier2D secretWall))
                {
                    secretWall.RevealSecretPassage();
                }
                else if (hit.TryGetComponent(out VolatileCoreProp2D volatileCore))
                {
                    volatileCore.Detonate();
                }
                else if (hit.TryGetComponent(out ShopRerollAltar2D reroll))
                {
                    reroll.RerollAllPedestalsInRoom();
                }
                else if (hit.TryGetComponent(out ShopDonationBox2D vault))
                {
                    vault.BombWithdraw();
                }
                else if (hit.TryGetComponent(out ShopkeeperEffigy2D effigy))
                {
                    effigy.Shatter();
                }
                else if (hit.TryGetComponent(out CosmicSlotMachine2D slotMachine))
                {
                    slotMachine.BombDestroy();
                }
                else if (hit.TryGetComponent(out PrayerStatueBoss2D prayerStatue))
                {
                    prayerStatue.AwakenFromBomb();
                }
            }

            if (starModule != null && starModule.starNodePrefab != null && Random.value <= starModule.spawnChance)
            {
                Instantiate(starModule.starNodePrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}
