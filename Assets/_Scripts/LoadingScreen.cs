using System.Threading;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class LoadingScreen : MonoBehaviour
{

    [SerializeField] private float loadingTime = 1f;
    private float _timer = 0f;
    private Image _screen;
    
    
    public void Awake()
    {
        _screen = GetComponent<Image>();
    }

    public void Update()
    {
        if (_timer > loadingTime) Destroy(gameObject);
        _timer += Time.deltaTime;
        _screen.color = new Color(_screen.color.r, _screen.color.g, _screen.color.b, (loadingTime - _timer) / loadingTime);
    }


    //public void FadeIn()

}
