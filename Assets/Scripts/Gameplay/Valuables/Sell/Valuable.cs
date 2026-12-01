using UnityEngine;

// Marks a physics object as sellable for a fixed price (see SellZone).
public class Valuable : MonoBehaviour
{
    [SerializeField] int price = 50;

    public int Price => price;
}
