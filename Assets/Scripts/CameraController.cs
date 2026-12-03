using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public float distance = 10f;
    public float height = 5f;
    public float angle = 45f;

    void Start()
    {
        if (player != null)
        {
            Vector3 cameraPosition = player.position + new Vector3(0, height, -distance);
            transform.position = cameraPosition;
            transform.rotation = Quaternion.Euler(45f, angle, 0);
            transform.LookAt(player);
        }
        else 
        { 
            Debug.LogError("Error: Camera missing player object!");
        }
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 cameraPosition = player.position + new Vector3(0, height, -distance);
            transform.position = cameraPosition;
            transform.rotation = Quaternion.Euler(45f, angle, 0);
            transform.LookAt(player);
        }
    }
}
