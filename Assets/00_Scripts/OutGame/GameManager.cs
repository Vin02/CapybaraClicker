using UnityEngine;
using UnityEngine.Serialization;

// 클릭 파워와 자동 파워를 한곳에서 관리하는 싱글톤 클래스
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance => _instance;

    [SerializeField] private double _clickPower = 1.0;
    [FormerlySerializedAs("_autoclickPower")]
    [SerializeField] private double _autoPower = 1.0;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    private void Awake()
    {
        // 이미 다른 인스턴스가 있으면 이 오브젝트를 없앤다
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 이 인스턴스를 유일한 인스턴스로 등록한다
        _instance = this;
    }
}
