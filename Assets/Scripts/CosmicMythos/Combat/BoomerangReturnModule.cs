using UnityEngine;

namespace CosmicMythos
{
    /// <summary>
    /// Isaac-style My Reflection boomerang modifier ("Lunar Reflection"):
    /// Projectiles curve back toward the player after passing half their Reach, clearing hit history once
    /// so returning tears strike enemies again on the backswing.
    /// </summary>
    [CreateAssetMenu(fileName = "BoomerangReturnModule", menuName = "Cosmos/Modules/Boomerang Return")]
    public class BoomerangReturnModule : ProjectileBehaviorModule
    {
        [Range(0.25f, 0.75f)] public float reverseAtElapsedRatio = 0.46f;
        public float returnTurnDegreesPerSecond = 380f;

        public override void OnProjectileUpdate(CosmicProjectile2D proj)
        {
            if (proj == null || proj.ownerTransform == null) return;

            float ratio = proj.ElapsedRatio;
            if (ratio < reverseAtElapsedRatio) return;

            Vector2 toOwner = (Vector2)proj.ownerTransform.position - (Vector2)proj.transform.position;
            if (toOwner.sqrMagnitude < 0.04f) return;

            float currentAngle = Mathf.Atan2(proj.Direction.y, proj.Direction.x) * Mathf.Rad2Deg;
            float targetAngle = Mathf.Atan2(toOwner.y, toOwner.x) * Mathf.Rad2Deg;
            float delta = Mathf.DeltaAngle(currentAngle, targetAngle);

            if (Mathf.Abs(delta) > 135f)
            {
                proj.ResetHitHistory();
            }

            float nextAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, returnTurnDegreesPerSecond * Time.deltaTime);
            float rad = nextAngle * Mathf.Deg2Rad;
            proj.SetDirection(new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)));
        }
    }
}
