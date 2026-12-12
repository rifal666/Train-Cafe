
using UnityEngine;

public class CoffeeMaker : MonoBehaviour
{
    public CustomerOrder customerOrder;

    private bool hasCoffee = false;
    private bool hasMilk = false;

    public void AddCoffee()
    {
        hasCoffee = true;
        Debug.Log("Coffee added!");
    }

    public void AddMilk()
    {
        hasMilk = true;
        Debug.Log("Milk added!");
    }

    public void ServeCoffee()
    {
        if (hasCoffee && hasMilk)
        {
            Debug.Log("Latte is ready!");

            if (customerOrder != null)
            {
                customerOrder.LattePrepared();
            }

            hasCoffee = false;
            hasMilk = false;
        }
        else if (hasCoffee)
        {
            Debug.Log("Black coffee is ready!");
            hasCoffee = false;
            hasMilk = false;
        }
        else
        {
            Debug.Log("Add coffee first!");
        }
    }
}