using UnityEngine;

public class Pipes : MonoBehaviour
{
    public float Speed = 5f;
    private float lelftEdge;

    private void Start()
    {
        lelftEdge = Camera.main.ScreenToWorldPoint(Vector3.zero).x - 1f;
    }

    private void Update()
    {
        transform.position += Vector3.left * Speed * Time.deltaTime;
        if(transform.position.x < lelftEdge)
        {
            Destroy(gameObject);
        }
    }
}
