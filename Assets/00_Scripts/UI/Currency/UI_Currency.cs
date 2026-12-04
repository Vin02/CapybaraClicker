using System;
using TMPro;
using UnityEngine;

// 재화가 바뀔 때만 텍스트를 갱신하는 UI 클래스
public class UI_Currency : MonoBehaviour
{
    // 재화 하나를 어느 텍스트에 어떤 표기로 보여 줄지 정하는 항목
    [Serializable]
    private struct Slot
    {
        [SerializeField] private CurrencyType _type;
        [SerializeField] private TextMeshProUGUI _text;
        [SerializeField] private bool _isShortFormat;

        public CurrencyType Type => _type;
        public TextMeshProUGUI Text => _text;
        public bool IsShortFormat => _isShortFormat;
    }

    [SerializeField] private Slot[] _slots;

    private void Start()
    {
        // 재화 변경 이벤트를 구독하고 처음 값을 그린다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    // 등록된 재화의 현재 값을 텍스트에 표시한다
    private void Refresh()
    {
        foreach (Slot slot in _slots)
        {
            // 항목의 표기 방식에 맞춰 잔액을 적는다
            double balance = CurrencyManager.Instance.Get(slot.Type);
            slot.Text.text = slot.IsShortFormat ? balance.ToFormattedString() : balance.ToString("N0");
        }
    }
}
