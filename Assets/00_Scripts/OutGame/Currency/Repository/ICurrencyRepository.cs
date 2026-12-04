// 재화 잔액을 저장하고 불러오는 저장소의 약속
public interface ICurrencyRepository
{
    public void Save(CurrencyType type, double balance);
    public double Load(CurrencyType type);
}
