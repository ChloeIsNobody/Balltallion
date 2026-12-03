using System;
using Balltallion.Simulation.Battle;
using Balltallion.Simulation.Teams;
using UnityEngine;

namespace Balltallion.Simulation.Physics
{
    public class BallBody : MonoBehaviour
    {
        public event Action<BallCollisionData> OnWallBounce;
        public event Action<BallCollisionData> OnBounce;
        public event Action<BallCollisionData> OnBallCollision;

        [SerializeField] private GlobalPhysicsDataSO globalPhysicsData;
        [SerializeField] private bool adjustVelocityPostCollision = true;
        [SerializeField] private float minKnockbackPowerForAdjustment = 1.0f;
        
        [Header("Debug")]
        [SerializeField] private bool debugDraw;
        [SerializeField] private Color debugColor = Color.red;
        
        [Header("LayerMasks")]
        [SerializeField] private LayerMask wallLayerMask;
        [SerializeField] private LayerMask ballLayerMask;

        private Rigidbody2D rb;
        private CircleCollider2D collider;
        private BallDataSO ballData;
        private Vector2 velocityLastFixedUpdate;

        [SerializeField] private float speed = 10.0f;
        [SerializeField] private float bounciness = 1.0f;
        [SerializeField] private float linearDamping;

        private Stat sizeStat;
        private Stat gravityStat;
        private Stat bouncinessStat;
        private Stat speedStat;
        
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            collider = GetComponent<CircleCollider2D>();
        }

        public void LoadBallData(BallDataSO ballData)
        {
            this.ballData = ballData;
            
            if (!rb) rb = GetComponent<Rigidbody2D>();
            
            linearDamping = ballData.linearDamping;
            debugColor = ballData.debugColor;
        }

        public void LoadSizeStat(Stat newStat)
        {
            if (sizeStat != null) sizeStat.OnValueChanged -= SetSize;
            newStat.OnValueChanged += SetSize;
            SetSize(newStat.GetValue());
            sizeStat = newStat;
        }

        public void LoadGravityStat(Stat newStat)
        {
            if (sizeStat != null) sizeStat.OnValueChanged -= SetGravityScale;
            newStat.OnValueChanged += SetGravityScale;
            SetGravityScale(newStat.GetValue());
            gravityStat = newStat;
        }

        public void LoadBouncinessStat(Stat newStat)
        {
            if (bouncinessStat != null) bouncinessStat.OnValueChanged -= SetBounciness;
            newStat.OnValueChanged += SetBounciness;
            SetBounciness(newStat.GetValue());
            bouncinessStat = newStat;
        }

        public void LoadSpeedStat(Stat newStat)
        {
            if (speedStat != null) speedStat.OnValueChanged -= SetSpeed;
            newStat.OnValueChanged += SetSpeed;
            SetSpeed(newStat.GetValue());
            speedStat = newStat;
        }

        private void FixedUpdate()
        {
            velocityLastFixedUpdate = rb.linearVelocity;
            
            // Velocity Hard Limit
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, globalPhysicsData.maxVelocity);
            
            // Linear Damping down to target velocity
            if (rb.linearVelocity.magnitude > speed)
            {
                float velocityDiff = rb.linearVelocity.magnitude - speed;
                rb.linearVelocity -= rb.linearVelocity.normalized * (0.2f * velocityDiff * velocityDiff * linearDamping * Time.fixedDeltaTime);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            ContactPoint2D contact = collision.GetContact(0);
            
            if (IsLayerIdInMask(collision.gameObject.layer, wallLayerMask))
            {
                ProcessWallCollision(collision);
            }
            else if (IsLayerIdInMask(collision.gameObject.layer, ballLayerMask))
            {
                if (collision.gameObject.TryGetComponent(out BallBody otherBall))
                {
                    ProcessBallCollision(collision, otherBall);
                }
            }
        }

        private void ProcessWallCollision(Collision2D collision)
        {
            ContactPoint2D contact = collision.GetContact(0);
            float collisionPower = Vector2.Dot(velocityLastFixedUpdate, -contact.normal);
            float collisionDot = collisionPower / velocityLastFixedUpdate.magnitude;
            
            OnWallBounce?.Invoke(new BallCollisionData
            {
                otherBall = null,
                contactPoint = contact.point,
                contactNormal = -contact.normal,
                myCollisionPower = collisionPower,
                totalCollisionPower = collisionPower,
            });
            
            rb.linearVelocity += rb.linearVelocity * (bounciness - 1.0f) * collisionDot;

            if (adjustVelocityPostCollision)
            {
                if (rb.gravityScale > 0)
                {
                    float angleFromCeiling = Vector2.Angle(contact.normal, Vector2.up);
                    if (angleFromCeiling < 20.0f && rb.linearVelocity.y < globalPhysicsData.minVelocityYAfterFloorBounce)
                    {
                        float gravityMult = Mathf.Sqrt(Mathf.Max(0.5f, rb.gravityScale));
                        rb.linearVelocityY = globalPhysicsData.minVelocityYAfterFloorBounce * gravityMult * bounciness;
                    }
                }

                if (rb.gravityScale < 0)
                {
                    float angleFromCeiling = Vector2.Angle(contact.normal, Vector2.down);
                    if (angleFromCeiling < 20.0f && -rb.linearVelocity.y < globalPhysicsData.minVelocityYAfterFloorBounce)
                    {
                        float gravityMult = Mathf.Sqrt(Mathf.Max(0.5f, -rb.gravityScale));
                        rb.linearVelocityY = -globalPhysicsData.minVelocityYAfterFloorBounce * gravityMult * bounciness;
                    }
                }
                
            }
        }

        private void ProcessBallCollision(Collision2D collision, BallBody otherBall)
        {
            ContactPoint2D contact = collision.GetContact(0);
            
            // CollisionPower is positive if the velocity is going towards the other ball, negative if it's going away
            float collisionPowerA = Vector2.Dot(velocityLastFixedUpdate, -contact.normal);
            float collisionPowerB = Vector2.Dot(otherBall.velocityLastFixedUpdate, contact.normal);
                    
            if (collisionPowerA < 0.0f) collisionPowerA = 0.0f;
            else if (collisionPowerB < 0.0f) collisionPowerA += collisionPowerB;
                    
            OnBallCollision?.Invoke(new BallCollisionData
            {
                otherBall = otherBall,
                contactPoint = contact.point,
                contactNormal = -contact.normal,
                myCollisionPower = collisionPowerA,
                totalCollisionPower = Mathf.Max(collisionPowerA, collisionPowerB),
            });
            
            AdjustVelocityPostCollision();
            
            if (debugDraw) DebugDrawLine(contact.point, -contact.normal, collisionPowerA/5.0f);
        }

        public void ApplyKnockback(Vector2 knockback)
        {
            rb.AddForce(knockback, ForceMode2D.Impulse);
            if (adjustVelocityPostCollision && knockback.magnitude >= minKnockbackPowerForAdjustment) AdjustVelocityPostCollision();
            
            OnBounce?.Invoke(new BallCollisionData
            {
                otherBall = null,
                contactPoint = rb.position,
                contactNormal = knockback.normalized,
                myCollisionPower = knockback.magnitude,
                totalCollisionPower = knockback.magnitude,
            });
            
            if (debugDraw) DebugDrawLine(transform.position, knockback.normalized, knockback.magnitude/5.0f);
        }
        
        
        private void DebugDrawLine(Vector2 point, Vector2 normal, float size)
        {
            Debug.DrawLine(point, point + normal*size, debugColor, 2, false);
        }

        private void AdjustVelocityPostCollision()
        {
            if (Mathf.Abs(rb.linearVelocityX) < globalPhysicsData.minVelocityXAfterCollision)
            {
                rb.linearVelocityX = globalPhysicsData.minVelocityXAfterCollision * Mathf.Sign(rb.linearVelocityX);
            }
            
            if (Mathf.Abs(rb.linearVelocityY) < globalPhysicsData.minVelocityYAfterCollision)
            {
                rb.linearVelocityY = globalPhysicsData.minVelocityYAfterCollision * Mathf.Sign(rb.linearVelocityY);
            }
        }

        public void SetSize(float newSize)
        {
            transform.localScale = Vector3.one * newSize;
            if (rb) rb.mass = newSize;
        }

        public void SetGravityScale(float newGravity)
        {
            if (rb) { rb.gravityScale = newGravity; }
        }

        private void SetBounciness(float newBounciness) => bounciness = newBounciness;
        public float GetSpeed() => speed;
        private void SetSpeed(float newSpeed) => speed = newSpeed;
        
        private bool IsLayerIdInMask(int layerId, LayerMask mask) => (mask & (1 << layerId)) != 0;
        public Vector2 GetVelocity() => rb.linearVelocity;
        public void SetVelocity(Vector2 newVelocity) => rb.linearVelocity = newVelocity;
        public float GetKineticEnergy() => 0.5f * rb.mass * rb.linearVelocity.sqrMagnitude;
        public void SetColliderEnabled(bool enabled) => collider.enabled = enabled;
        private Vector2 ProjectVector(Vector2 a, Vector2 b) => Vector2.Dot(a, b) * b / b.sqrMagnitude;
    }
}
