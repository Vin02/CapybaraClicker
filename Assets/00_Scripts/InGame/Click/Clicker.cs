using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 누른 자리의 카피바라를 찾아 타격하는 클래스
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        HitCheck();
    }

    // 포인터를 뗀 자리에 카피바라가 있으면 타격한다
    private void HitCheck()
    {
        // 포인터가 없거나 이번 프레임에 떼지 않았으면 끝낸다
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasReleasedThisFrame)
        {
            return;
        }

        // 화면 좌표를 월드 좌표로 바꾼다
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리에 콜라이더가 없으면 끝낸다
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 콜라이더에 카피바라가 있으면 타격한다
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            ClickInfo clickInfo = new ClickInfo(GameManager.Instance.ClickPower, worldPosition, ClickType.Manual);
            capybara.Hit(clickInfo);
        }
    }
}
