using UnityEngine;

public class StickyCube : MonoBehaviour
{
    private bool isStacked = false;
    private bool isDead = false;
    private Rigidbody rigidBody;
    private BoxCollider collider;

    [SerializeField] private ParticleSystem smokeEffect;

    // Cache physics components
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        collider = GetComponent<BoxCollider>();
    }

    // Detach and apply explosion force (chain reaction)
    public void Boom(Vector3 center, float force, float radius)
    {
        ConfigurableJoint joint = GetComponent<ConfigurableJoint>();
        if (joint != null)
            Destroy(joint);

        isStacked = false;
        isDead = true;
        gameObject.tag = "Untagged";

        rigidBody.isKinematic = false;
        rigidBody.AddExplosionForce(force, center, radius);

        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in colliders)
        {
            StickyCube otherCube = hit.GetComponent<StickyCube>();
            if (otherCube != null && otherCube.isStacked)
                otherCube.Boom(center, force, radius);
        }
    }

    // Handle cube collisions
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hammer"))
        {
            if (GameManager.Instance.Score > 0)
                GameManager.Instance.Score -= 1;

            Boom(collision.contacts[0].point, 1500f, 5f);
            return;
        }

        if (isStacked || isDead) return;

        if (collision.gameObject.CompareTag("Ground"))
        {
            isDead = true;
            rigidBody.isKinematic = true;
            Destroy(gameObject, 1.0f);
            return;
        }

        if (collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Stacked") ||
            collision.gameObject.CompareTag("Platform"))
        {
            Rigidbody targetRb = collision.gameObject.GetComponent<Rigidbody>();

            if (targetRb != null && collision.contacts.Length > 0)
            {
                if (collision.contacts[0].point.y < transform.position.y)
                    AttachPerfectly(targetRb, collision);
            }
        }
    }

    // Snap and lock the cube onto another rigidbody
    void AttachPerfectly(Rigidbody targetBody, Collision collision)
    {
        GameManager.Instance.Score += 1;

        isStacked = true;
        gameObject.tag = "Stacked";

        float targetX = targetBody.transform.position.x;
        float targetZ = targetBody.transform.position.z;
        float myHalfHeight = (collider.size.y * transform.localScale.y) / 2f;
        float exactHeight = collision.contacts[0].point.y + myHalfHeight;

        transform.position = new Vector3(targetX, exactHeight, targetZ);
        transform.rotation = targetBody.rotation;

        ConfigurableJoint joint = gameObject.AddComponent<ConfigurableJoint>();
        joint.connectedBody = targetBody;
        joint.enableCollision = false;

        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;
        joint.angularXMotion = ConfigurableJointMotion.Locked;
        joint.angularYMotion = ConfigurableJointMotion.Locked;
        joint.angularZMotion = ConfigurableJointMotion.Locked;

        joint.projectionMode = JointProjectionMode.PositionAndRotation;
        joint.projectionDistance = 0.05f;
        joint.projectionAngle = 5f;

        joint.breakForce = Mathf.Infinity;
        joint.breakTorque = Mathf.Infinity;

        smokeEffect.Play();
    }
}
