using UnityEngine;

// 씬에 하나만 존재하도록 보장하는 싱글톤 MonoBehaviour의 기반 클래스
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    private static T _instance;
    public static T Instance => _instance;

    // 하위 클래스에서 Awake를 쓰면 base.Awake()를 먼저 호출해야 한다
    protected virtual void Awake()
    {
        // 이미 다른 인스턴스가 있으면 이 오브젝트를 없앤다
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // 이 인스턴스를 유일한 인스턴스로 등록한다
        _instance = (T)this;
    }
}
