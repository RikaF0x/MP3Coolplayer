using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class OpenPanelScript : MonoBehaviour
{
    [SerializeField] private GameObject panelya;
    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(PanelStatusUpdate);
    }

    private void PanelStatusUpdate()
    {
        panelya.SetActive(!panelya.activeSelf);
    }
}
