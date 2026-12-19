using UnityEngine;
using UnityEngine.InputSystem; 

public class Raycasting : MonoBehaviour
{
    public static float distanceFromTarget;
    [SerializeField] float toTarget;
    [SerializeField] float interactionDistance = 3.0f;

    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit))
        {
            toTarget = hit.distance;
            distanceFromTarget = hit.distance;

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (hit.distance <= interactionDistance && hit.collider.CompareTag("PainelSaida"))
                {
                    DoorController controller = FindFirstObjectByType<DoorController>();
                    if (controller != null)
                    {
                        controller.OpenTheDoor();
                    }
                }
            }
        }
    }
}