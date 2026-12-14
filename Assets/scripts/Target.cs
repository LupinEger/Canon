using UnityEngine;

public class Target : MonoBehaviour
{
    public float lifetime = 10f;
    public float mass;
    public float radius;

    private bool isHit = false;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetParameters(float m, float r)
    {
        mass = m;
        radius = r;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.mass = m;

        SphereCollider col = GetComponent<SphereCollider>();
        col.radius = r;

        transform.localScale = Vector3.one * (r * 2);
    }

    public void Hit()
    {
        if (isHit) return;
        isHit = true;

        if (GameManager.Instance != null) GameManager.Instance.AddHit();

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) { rb.linearVelocity = Vector3.zero; rb.isKinematic = true; }
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Destroy(gameObject);
    }
}
