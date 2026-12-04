using System;

// 모든 재화의 잔액을 종류별로 관리하는 싱글톤 클래스
// 매니저의 역할은 재화 데이터를 관리 (BREAD/CRUD)
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

    // 재화가 바뀌면 알린다
    public event Action OnCurrencyChanged;

    protected override void Awake()
    {
        // 싱글톤으로 등록한다
        base.Awake();

        // 저장된 잔액을 모두 불러온다
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }
    }

    // 해당 재화의 잔액을 돌려준다
    public double Get(CurrencyType type) => _balances[(int)type];

    // 해당 재화를 더한다
    public void Add(CurrencyType type, double amount)
    {
        // 잔액을 더하고 저장한 뒤 알린다
        _balances[(int)type] += amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke();

        // 문제 1
    }

    // 잔액이 충분하면 해당 재화를 쓰고 true를 돌려준다
    public bool TrySpend(CurrencyType type, double amount)
    {
        // 음수이거나 잔액이 모자라면 아무것도 바꾸지 않는다
        if (amount < 0 || _balances[(int)type] < amount)
        {
            return false;
        }

        // 잔액을 빼고 저장한 뒤 알린다
        _balances[(int)type] -= amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
