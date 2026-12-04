using UnityEngine;
using UnityEngine.Serialization;

// 클릭 파워와 자동 파워를 한곳에서 관리하는 싱글톤 클래스
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1.0;
    [FormerlySerializedAs("_autoclickPower")]
    [SerializeField] private double _autoPower = 1.0;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;
}
