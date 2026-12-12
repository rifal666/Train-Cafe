
using UnityEngine;

public class CoffeeInteraction : MonoBehaviour
{
    public GameObject coffeePanel;
    public PlayerMovement playerMovement;

    private bool playerNearby = false;
    private bool panelOpen = false;

    void Update()
    {
        if (playerNearby && !panelOpen &&
            Input.GetKeyDown(KeyCode.E))
        {
            OpenCoffeePanel();
        }

        if (panelOpen &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCoffeePanel();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    public void OpenCoffeePanel()
    {
        panelOpen = true;
        coffeePanel.SetActive(true);
        playerMovement.SetCanMove(false);
    }

    public void CloseCoffeePanel()
    {
        panelOpen = false;
        coffeePanel.SetActive(false);
        playerMovement.SetCanMove(true);
    }
}

