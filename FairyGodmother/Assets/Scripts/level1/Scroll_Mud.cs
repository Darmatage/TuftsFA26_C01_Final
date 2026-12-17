using UnityEngine;

public class Scroll_Mud : MonoBehaviour
{
    public Vector2 scrollSpeed = new Vector2(0.05f, 0.1f);
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        Vector2 offset = Time.time * scrollSpeed;
        rend.material.mainTextureOffset = offset;
    }
}