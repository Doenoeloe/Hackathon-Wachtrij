using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody))]
public class BumperCarAi : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float maxSpeed = 6f;
    [SerializeField] float acceleration = 10f;
    [SerializeField] float turnSpeed = 120f;
    [SerializeField] float grip = 8f;

    [Header("Senses")]
    [SerializeField] float aggroRange = 10f;
    [SerializeField] float senseDistance = 3f;
    [SerializeField] float sensorRadius = 0.5f;
    [SerializeField] float sensorHeight = 0.5f;
    [SerializeField] LayerMask obstacleMask;

    [Header("Bumping")]
    [SerializeField] float bumpForce = 5f;
    [SerializeField] float stunDuration = 0.25f;
    [SerializeField] float reverseDuration = 0.7f;

    [Header("Roaming")]
    [FormerlySerializedAs("target")]
    [SerializeField] Transform[] waypoints;

    static readonly float[] AvoidAngles = { 0f, 35f, -35f, 70f, -70f, 110f, -110f };

    Rigidbody rb;
    Transform opponent;
    int waypointIndex;
    float retargetTimer;
    float stunTimer;
    float reverseTimer;
    float stuckTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX
                       | RigidbodyConstraints.FreezeRotationZ;

        var slippery = new PhysicsMaterial
        {
            dynamicFriction = 0f,
            staticFriction = 0f,
            frictionCombine = PhysicsMaterialCombine.Minimum
        };
        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.material = slippery;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        
        if (stunTimer > 0f)
        {
            stunTimer -= dt;
            return;
        }

        if (reverseTimer > 0f)
        {
            reverseTimer -= dt;
            Drive(-maxSpeed * 0.6f, 0.7f);
            return;
        }

        retargetTimer -= dt;
        if (retargetTimer <= 0f)
        {
            opponent = FindClosestOpponent();
            retargetTimer = 0.3f;
        }

        Vector3 toGoal = GetGoal() - transform.position;
        toGoal.y = 0f;
        Vector3 wanted = toGoal.sqrMagnitude > 0.01f ? toGoal.normalized : transform.forward;
        float lookAhead = opponent != null || HasWaypoints()
            ? Mathf.Min(senseDistance, toGoal.magnitude)
            : senseDistance;

        if (!TryFindClearDirection(wanted, lookAhead, out Vector3 steer))
        {
            reverseTimer = reverseDuration;
            return;
        }

        float angle = Vector3.SignedAngle(transform.forward, steer, Vector3.up);
        float turn = Mathf.Clamp(angle / 45f, -1f, 1f);
        float speed = Mathf.Lerp(maxSpeed, maxSpeed * 0.4f, Mathf.Abs(angle) / 120f);

        Drive(speed, turn);
        CheckStuck(dt);
    }

    void Drive(float targetSpeed, float turn)
    {
        float dt = Time.fixedDeltaTime;
        Vector3 local = transform.InverseTransformDirection(rb.linearVelocity);
        local.x = Mathf.MoveTowards(local.x, 0f, grip * dt);
        local.z = Mathf.MoveTowards(local.z, targetSpeed, acceleration * dt);

        rb.linearVelocity = transform.TransformDirection(local);
        rb.angularVelocity = Vector3.up * (turn * turnSpeed * Mathf.Deg2Rad);
    }

    Transform FindClosestOpponent()
    {
        Transform best = null;
        float bestDistance = aggroRange;

        foreach (GameObject car in GameObject.FindGameObjectsWithTag("BumperCar"))
        {
            if (car == gameObject) continue;

            float distance = Vector3.Distance(transform.position, car.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = car.transform;
            }
        }

        return best;
    }

    bool HasWaypoints() => waypoints != null && waypoints.Length > 0;

    Vector3 GetGoal()
    {
        if (opponent != null) return opponent.position;
        if (!HasWaypoints()) return transform.position + transform.forward * 5f;

        Vector3 offset = waypoints[waypointIndex].position - transform.position;
        offset.y = 0f;
        if (offset.magnitude < 2f)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;

        return waypoints[waypointIndex].position;
    }

    bool TryFindClearDirection(Vector3 wanted, float distance, out Vector3 result)
    {
        Vector3 origin = transform.position + Vector3.up * sensorHeight;

        foreach (float angle in AvoidAngles)
        {
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * wanted;
            if (!Physics.SphereCast(origin, sensorRadius, dir, out _, distance, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                result = dir;
                return true;
            }
        }

        result = wanted;
        return false;
    }

    void CheckStuck(float dt)
    {
        stuckTimer = rb.linearVelocity.magnitude < 0.5f ? stuckTimer + dt : 0f;

        if (stuckTimer > 1f)
        {
            stuckTimer = 0f;
            reverseTimer = reverseDuration;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (other == null || !other.CompareTag("BumperCar")) return;

        Vector3 push = other.position - rb.position;
        push.y = 0f;
        other.AddForce(push.normalized * bumpForce, ForceMode.VelocityChange);
        
        stunTimer = stunDuration;
        reverseTimer = reverseDuration;
        stuckTimer = 0f;
    }
}