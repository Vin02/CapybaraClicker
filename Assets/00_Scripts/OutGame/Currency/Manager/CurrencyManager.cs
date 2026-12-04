using System;

// 모든 재화의 잔액을 종류별로 관리하는 싱글톤 클래스
// 매니저의 역할은 재화 데이터를 관리 (BREAD/CRUD)
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];

    // 재화가 바뀌면 알린다
    public event Action OnCurrencyChanged;

    // 해당 재화의 잔액을 돌려준다
    public double Get(CurrencyType type) => _balances[(int)type];

    // 해당 재화를 더한다
    public void Add(CurrencyType type, double amount)
    {
        // 잔액을 더하고 알린다
        _balances[(int)type] += amount;
        OnCurrencyChanged?.Invoke();
    }
}
