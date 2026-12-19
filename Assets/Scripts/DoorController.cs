using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] Animator doorAnim;
    private bool isOpen = false;

    public void OpenTheDoor()
    {
        if (GameManager.garrafasRecolhidas >= 10 && isOpen == false && !GameManager.jogoTerminado)
        {
            if (doorAnim != null)
            {
                doorAnim.Play("DoorOpen");
                isOpen = true;

                GameManager manager = FindFirstObjectByType<GameManager>();
                if (manager != null)
                {
                    manager.ConcluirNivel();
                }
            }
        }
    }
}