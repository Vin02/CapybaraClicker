using System;
using UnityEngine;
using UnityEngine.Serialization;

// 클릭 파워와 자동 파워를 한곳에서 관리하는 싱글톤 클래스
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1.0;
    [FormerlySerializedAs("_autoclickPower")]
    [SerializeField] private double _autoPower = 1.0;

    private double _gold;
    private double _gem;

    // 골드나 젬이 바뀌면 알린다
    public event Action OnCurrencyChanged;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
    public double Gold => _gold;
    public double Gem => _gem;

    // 골드를 더한다
    public void AddGold(double amount)
    {
        // 골드를 더하고 알린다
        _gold += amount;
        OnCurrencyChanged?.Invoke();
    }

    // 젬을 더한다
    public void AddGem(double amount)
    {
        // 젬을 더하고 알린다
        _gem += amount;
        OnCurrencyChanged?.Invoke();
    }
}
