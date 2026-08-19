using System;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    [SerializeField] private int startingMoney;

    private int currentMoney;

    public int CurrentMoney => currentMoney;

    public event Action<int> MoneyChanged;

    private void Awake()
    {
        currentMoney = startingMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        currentMoney += amount;
        MoneyChanged?.Invoke(currentMoney);
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentMoney < amount)
            return false;

        currentMoney -= amount;
        MoneyChanged?.Invoke(currentMoney);

        return true;
    }
}