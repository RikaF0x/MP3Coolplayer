using UnityEngine;
using UnityEngine.UI;

public class PlaySound : MonoBehaviour
{
    private Button _btn;
    [SerializeField] private AudioSource _audiosource;
    private void Awake()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(_playSound);
    }
    private void _playSound()
    {
        _audiosource.Play();
    }
}
