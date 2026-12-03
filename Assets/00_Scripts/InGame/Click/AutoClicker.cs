using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 타격하는 클래스
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1.0f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        // 씬에 있는 카피바라를 찾아 둔다
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        AutoHit();
    }

    // 간격이 지날 때마다 카피바라를 타격한다
    private void AutoHit()
    {
        // 카피바라가 없으면 끝낸다
        if (_capybara == null)
        {
            return;
        }

        // 지난 시간을 쌓고 간격이 안 찼으면 끝낸다
        _elapsed += Time.deltaTime;
        if (_elapsed < _interval)
        {
            return;
        }

        // 시간을 되돌리고 타격한다
        _elapsed = 0f;
        ClickInfo clickInfo = new ClickInfo(GameManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
        _capybara.Hit(clickInfo);
    }
}
