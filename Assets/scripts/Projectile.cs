using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float mass;
    public float radius;
    public Vector3 initialVelocity;
    public float maxLifetime = 15f; // на случай, если улетит далеко

    public void Initialize(float m, float r, Vector3 velocity)
    {
        mass = m;
        radius = r;
        initialVelocity = velocity;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.mass = m;
        rb.linearVelocity = velocity;

        SphereCollider col = GetComponent<SphereCollider>();
        col.radius = r;

        transform.localScale = Vector3.one * (r * 2);

        Destroy(gameObject, maxLifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Target target = collision.gameObject.GetComponent<Target>();
        if (target != null)
        {
            target.Hit(); // явно вызываем метод мишени
        }
        Destroy(gameObject);
    }
}