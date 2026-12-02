using UnityEngine;

// 클릭 시 카피바라가 맞게
public class Capybara : MonoBehaviour
{
    // 카피바라를 때리는 방법
    // 사용자의 마우스 클릭
    // 자동 클릭
    // 스페이스바
    // 이 모든 것은 상호작용에 의해서 이루어지는데, 떄리는 것은 카피바라가 아니기 때문에, 책임을 카피바라가 아니라 분리를 해둘거임

    public void Click()
    {

    }

    public void Hit(double damage)
    {
        GameManager.Instance.AddGold(damage);
    }
}
