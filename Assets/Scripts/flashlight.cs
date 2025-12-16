using UnityEngine;
using UnityEngine.Rendering.Universal;

public class flashlight : MonoBehaviour
{
    
    public Transform player;
    public Light2D spotLight;

    void Awake()
    {
        if (spotLight == null) spotLight = GetComponent<Light2D>();
    }

    void Update()
    {
        // 1) Följ spelaren
        transform.position = player.position;

        // 2) Rikta mot musen
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = mouseWorld - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}

