using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;
    
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main; 
    }

    public void UpdateHealthBar(int currentValue, int maxValue)
    {
        slider.value = (float) currentValue / maxValue;   
        if (healthText != null)
            healthText.text = currentValue.ToString();
    }

    void Update()
    {
        transform.rotation = mainCamera.transform.rotation;
        transform.position = target.position + offset;
    }
}
