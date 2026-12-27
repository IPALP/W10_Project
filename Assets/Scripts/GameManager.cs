using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    [SerializeField] private int deliveryReward = 10;
    public int Coins { get; private set; }
    public bool HasCargo {get; private set;}
    public event Action Changed;
    private void Awake()
    {
        Instance = this;
    }
    public void PickUpCargo()
    {
        HasCargo = true;
        Changed?.Invoke();
    }

    public void DeliveryCargo()
    {
        HasCargo = false;
        Coins += deliveryReward;
        Debug.Log("Coins: "+ Coins);
        Changed?.Invoke();
    }
    public bool TrySpend(int amount)
    {
        if(Coins < amount) return false;
        Coins -=amount;
        Changed?.Invoke();
        return true;
    }
}