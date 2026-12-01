using System;
using UnityEngine;
using UnityEngine.Events;

// One upgradable stat: buying a level spends coins and pushes that level's value to apply (wired in the inspector).
public class StatUpgrade : MonoBehaviour
{
    [SerializeField] string title = "Upgrade";
    [SerializeField] Wallet wallet;
    [SerializeField] float[] values = { 1f, 1.25f, 1.5f }; // values[0] = base level, applied on Start
    [SerializeField] int[] costs = { 100, 200 }; // costs[i] buys values[i + 1]; length = values.Length - 1
    [SerializeField] UnityEvent<float> apply;

    public string Title => title;
    public int Level { get; private set; }
    public int MaxLevel => values.Length - 1;
    public bool IsMaxed => Level >= MaxLevel;
    public int NextCost => IsMaxed ? 0 : costs[Level];
    public float Value => values[Level];
    public event Action Changed;

    void Start() => apply.Invoke(Value);

    public bool TryBuy()
    {
        if (IsMaxed || !wallet.TrySpend(NextCost)) return false;
        Level++;
        apply.Invoke(Value);
        Changed?.Invoke();
        return true;
    }

    void OnValidate()
    {
        if (costs.Length != values.Length - 1) Debug.LogWarning($"[StatUpgrade] {title}: costs must have values.Length - 1 entries", this);
    }
}
