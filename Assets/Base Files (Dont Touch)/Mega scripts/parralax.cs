using UnityEngine;

public class parralax : MonoBehaviour
{
    public float displacementFactor = 0.5f; // Maximum movement distance
    public float smoothSpeed = 5f;          // How quickly it follows

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.localPosition;
    }

    void Update()
    {
        // Get mouse position normalized from -1 to 1
        Vector2 mousePos = Input.mousePosition;

        float x = (mousePos.x / Screen.width) * 2 - 1;
        float y = (mousePos.y / Screen.height) * 2 - 1;

        // Invert direction
        Vector3 offset = new Vector3(-x, -y, 0) * displacementFactor;

        // Move object toward target position
        Vector3 targetPosition = startPosition + offset;
        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Time.deltaTime * smoothSpeed
        );
    }
}