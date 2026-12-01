using System;
using UnityEngine;

// Holds the player's coins. shortcut: starts with a fixed amount, add rewards (enemy kills etc.) later via Add().
public class Wallet : MonoBehaviour
{
    [SerializeField] int coins = 500;

    public int Coins => coins;
    public event Action<int> Changed;

    public void Add(int amount)
    {
        coins += amount;
        Changed?.Invoke(coins);
    }

    public bool TrySpend(int amount)
    {
        if (amount > coins) return false;
        coins -= amount;
        Changed?.Invoke(coins);
        return true;
    }
}
