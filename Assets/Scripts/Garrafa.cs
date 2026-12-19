using UnityEngine;

public class Garrafa : MonoBehaviour
{
    [SerializeField] int scoreValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager manager = FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                manager.AddScore(scoreValue);
            }

            Destroy(gameObject);
        }
    }
}