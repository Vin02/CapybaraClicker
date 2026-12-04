using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 클래스
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(CurrencyType type, double balance)
    {
        // double은 정밀도를 지키려고 문자열로 저장한다
        PlayerPrefs.SetString(KeyPrefix + type, balance.ToString("R", CultureInfo.InvariantCulture));
    }

    public double Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0에서 시작한다
        string saved = PlayerPrefs.GetString(KeyPrefix + type, "0");
        return double.Parse(saved, CultureInfo.InvariantCulture);
    }
}
