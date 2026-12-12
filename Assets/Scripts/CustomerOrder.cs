
using UnityEngine;
using TMPro;

public class CustomerOrder : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI orderText;
    public TextMeshProUGUI timerText;
    public GameObject orderBubble;

    private bool playerNearby = false;
    private bool orderTaken = false;
    private bool latteReady = false;

    private int coins = 0;
    private float timeRemaining = 60f;

    void Start()
    {
        UpdateCoinsUI();
        UpdateOrderUI();
        UpdateTimerUI();

        if (orderBubble != null)
        {
            orderBubble.SetActive(false);
        }
    }

    void Update()
    {
        // Countdown timer
        if (orderTaken && timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            timeRemaining = Mathf.Max(0f, timeRemaining);

            UpdateTimerUI();
        }

        // Customer interaction
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            if (!orderTaken)
            {
                orderTaken = true;
                latteReady = false;
                timeRemaining = 60f;

                if (orderBubble != null)
                {
                    orderBubble.SetActive(true);
                }

                UpdateOrderUI();
                UpdateTimerUI();

                Debug.Log("Customer ordered a Latte!");
            }
            else if (latteReady)
            {
                coins += 10;

                orderTaken = false;
                latteReady = false;

                if (orderBubble != null)
                {
                    orderBubble.SetActive(false);
                }

                UpdateCoinsUI();
                UpdateOrderUI();
                UpdateTimerUI();

                Debug.Log("Latte delivered! Coins: " + coins);
            }
            else
            {
                Debug.Log("Prepare the Latte first!");
            }
        }
    }

    public void LattePrepared()
    {
        if (orderTaken && !latteReady)
        {
            latteReady = true;
            UpdateOrderUI();

            Debug.Log("Latte ready for delivery!");
        }
    }

    void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text = "Coins: " + coins;
        }
    }

    void UpdateOrderUI()
    {
        if (orderText == null) return;

        if (latteReady)
        {
            orderText.text = "Latte Ready!";
        }
        else if (orderTaken)
        {
            orderText.text = "Current Order: Latte";
        }
        else
        {
            orderText.text = "Current Order: None";
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(timeRemaining);
            timerText.text = "Time: " + seconds;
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
}