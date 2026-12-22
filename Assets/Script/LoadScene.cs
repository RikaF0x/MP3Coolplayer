using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LoadScene : MonoBehaviour
{
    [SerializeField] private int SceneIndex;
    private Button mybutton;

    private void Awake()
    {
        mybutton = GetComponent<Button>();
        mybutton.onClick.AddListener(loads);
    }

    private void loads()
    {
        SceneManager.LoadScene(SceneIndex);
    }
}
