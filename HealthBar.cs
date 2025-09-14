using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Fighter fighter;
    public Slider slider;
    
    [Header("Billboard Settings")]
    public bool lookAtCamera = true;
    public bool lockYAxis = true; // Заблокировать поворот по Y оси
    
    private Camera playerCamera;

    void Start()
    {
        if (fighter && slider) slider.maxValue = fighter.maxHealth;
        
        // Найти главную камеру
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            playerCamera = FindObjectOfType<Camera>();
        }
    }

    void Update()
    {
        if (fighter && slider) slider.value = fighter.CurrentHP();
        
        // Поворачиваем health bar к камере
        if (lookAtCamera && playerCamera != null)
        {
            LookAtCamera();
        }
    }
    
    void LookAtCamera()
    {
        Vector3 direction = playerCamera.transform.position - transform.position;
        
        if (lockYAxis)
        {
            // Заблокировать поворот по Y оси (только горизонтальный поворот)
            direction.y = 0;
        }
        
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
