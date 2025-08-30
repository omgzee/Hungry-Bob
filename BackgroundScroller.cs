using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public float resetPositionX; // X position to reset to
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Translate(Vector3.left * scrollSpeed * Time.deltaTime);

        // If background goes offscreen, reset position
        if (transform.position.x <= resetPositionX)
        {
            transform.position = startPos;
        }
    }
}
