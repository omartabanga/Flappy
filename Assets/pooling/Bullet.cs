using UnityEngine;

public class Bullet : MonoBehaviour, IPooling
{
    public float speed = 20f;
    public float lifeTime = 2f;

    private Rigidbody2D rb;

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void OnObjectSpawn()
    {

        if(rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        rb.linearVelocity = transform.right * speed;
        CancelInvoke();
        Invoke("Deactivate", lifeTime);
    }
    

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        Deactivate();
    }


    void Deactivate()
    {
               gameObject.SetActive(false);
    }
}
