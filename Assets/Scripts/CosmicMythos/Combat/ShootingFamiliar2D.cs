using System.Collections.Generic;
using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style trailing familiar (Sister Maggy / Brother Bobby / Demon Baby)
    /// that follows in a smooth conga chain behind the player and fires mini cosmic tears
    /// at the nearest enemy in range.
    /// </summary>
    public class ShootingFamiliar2D : MonoBehaviour
    {
        [Header("Follow Chain")]
        public Transform followTarget;
        public float followDistance = 0.85f;
        public float followLerpSpeed = 9f;

        [Header("Auto-Fire Settings")]
        public GameObject projectilePrefab;
        public float detectionRange = 9.5f;
        public float fireInterval = 0.68f;
        public float baseTearDamage = 5.5f;
        public float powerScalingFactor = 0.35f;
        public float tearSpeed = 14f;
        public float tearLifetime = 0.72f;
        public Color tearColor = new Color(0.85f, 0.72f, 1f, 1f);

        private Transform _ownerRoot;
        private SiblingStats _ownerStats;
        private float _fireTimer;

        public void Initialize(Transform leader, Transform ownerRoot, GameObject projPrefab = null)
        {
            followTarget = leader;
            _ownerRoot = ownerRoot;
            _ownerStats = ownerRoot != null ? ownerRoot.GetComponent<SiblingStats>() : null;
            if (projPrefab != null) projectilePrefab = projPrefab;
        }

        private void Update()
        {
            if (followTarget == null)
            {
                Destroy(gameObject);
                return;
            }

            UpdateFollowPosition();
            HandleAutoFire();
        }

        private void UpdateFollowPosition()
        {
            Vector3 toLeader = transform.position - followTarget.position;
            float dist = toLeader.magnitude;
            if (dist > followDistance)
            {
                Vector3 desired = followTarget.position + toLeader.normalized * followDistance;
                transform.position = Vector3.Lerp(transform.position, desired, Time.deltaTime * followLerpSpeed);
            }
            transform.position += new Vector3(0f, Mathf.Sin(Time.time * 4f + GetInstanceID() * 0.1f) * 0.002f, 0f);
        }

        private void HandleAutoFire()
        {
            if (projectilePrefab == null) return;

            _fireTimer -= Time.deltaTime;
            if (_fireTimer > 0f) return;

            Transform target = FindNearestEnemy();
            if (target == null) return;

            _fireTimer = fireInterval;
            Vector2 aimDir = ((Vector2)(target.position - transform.position)).normalized;
            FireFamiliarTear(aimDir);
        }

        private Transform FindNearestEnemy()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, detectionRange);
            Transform nearest = null;
            float bestDistSqr = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                if (!hits[i].CompareTag("Enemy")) continue;
                if (!hits[i].TryGetComponent(out CosmicHealth hp) || hp.currentHealth <= 0f) continue;

                float d = (hits[i].transform.position - transform.position).sqrMagnitude;
                if (d < bestDistSqr)
                {
                    bestDistSqr = d;
                    nearest = hits[i].transform;
                }
            }
            return nearest;
        }

        private void FireFamiliarTear(Vector2 dir)
        {
            float angleDeg = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            GameObject shot = Instantiate(projectilePrefab, transform.position, Quaternion.Euler(0f, 0f, angleDeg));
            shot.transform.localScale = Vector3.one * 0.65f;

            if (shot.TryGetComponent(out SpriteRenderer sr))
            {
                sr.color = tearColor;
            }

            if (shot.TryGetComponent(out CosmicProjectile2D proj))
            {
                float bonus = _ownerStats != null ? _ownerStats.Power * powerScalingFactor : 0f;
                float mult = SiblingInventory.IsFamiliarEmpowered(_ownerRoot) ? 1.65f : 1.0f;
                proj.damage = (baseTearDamage + bonus) * mult;
                proj.speed = tearSpeed;
                proj.lifetime = tearLifetime;
                proj.Initialize(dir, 0, false, (IReadOnlyList<ProjectileBehaviorModule>)null, Vector2.zero);
            }
        }
    }
}
