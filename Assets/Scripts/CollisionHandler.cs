using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private GameManager gameManager;
    private bool hasKeycard = false;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Medkit"))
        {
            if (playerHealth != null)
            {
                playerHealth.Heal(25);
            }
            if (gameManager != null)
            {
                gameManager.ShowMedkitUI();
            }
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Keycard"))
        {
            hasKeycard = true;
            if (gameManager != null)
            {
                gameManager.ShowKeycardUI();
            }
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("ExitZone"))
        {
            if (hasKeycard)
            {
                if (gameManager != null)
                {
                    gameManager.ShowLevelComplete();
                }
            }
            else
            {
                if (gameManager != null)
                {
                    gameManager.ShowAccessDenied();
                }
            }
        }
    }
}