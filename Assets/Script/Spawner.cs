using UnityEngine;
using UnityEngine.Audio;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject _EnemyPrefab;
    [SerializeField] private float duration;
    public AudioMixer mixer;
    private float time = 0;
    private void Update()
    {
        time += Time.deltaTime;
        if (time >= duration)
        {
            Enemy myenem = Instantiate(_EnemyPrefab).GetComponent<Enemy>();
            myenem.player = player;
            myenem.mixer = mixer;
            time = 0;
        }
    }
}
