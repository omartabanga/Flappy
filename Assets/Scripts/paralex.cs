using UnityEngine;

public class paralex : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    public float animationSpeed = 1f;
    private Vector2 offset;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    private void Update()
    {
        offset.x += animationSpeed * Time.deltaTime;
        meshRenderer.material.mainTextureOffset = offset;
    }
}
