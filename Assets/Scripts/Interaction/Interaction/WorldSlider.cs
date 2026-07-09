using System;
using UnityEngine;
using UnityEngine.UI;

public class WorldSlider : MonoBehaviour, IHoldInteractable
{
    [SerializeField] private Slider slider;

    [Header("Slider limits")]
    [SerializeField] private Transform minPoint;
    [SerializeField] private Transform maxPoint;

    [Header("Raycast")]
    [SerializeField] private LayerMask boardLayer;
    [SerializeField] private float rayDistance = 5f;

    [Header("Image Graphics")]
    [SerializeField] private Image handleImage;
    [SerializeField] private Image rightSliderImage;
    [SerializeField] private Image leftSliderImage;

    private Color handleOriginalColor;
    private Color rightSliderOriginalColor;
    private Color leftSliderOriginalColor;

    private Color handleDisabledColor;
    private Color rightSliderDisabledColor;
    private Color leftSliderDisabledColor;

    private bool allowInteractSldier = false;

    public event Action OnValueChanged;

    private void Awake()
    {
        handleOriginalColor = handleImage.color;
        rightSliderOriginalColor = rightSliderImage.color;
        leftSliderOriginalColor = leftSliderImage.color;

        handleDisabledColor = new Color(handleOriginalColor.r, handleOriginalColor.g, handleOriginalColor.b, 50f / 255f);
        rightSliderDisabledColor = new Color(rightSliderOriginalColor.r, rightSliderOriginalColor.g, rightSliderOriginalColor.b, 50f / 255f);
        leftSliderDisabledColor = new Color(leftSliderOriginalColor.r, leftSliderOriginalColor.g, leftSliderOriginalColor.b, 50f / 255f);
    }

    public void StartInteraction(Player player)
    {
        UpdateSliderValue(player);
    }

    public void UpdateInteraction(Player player)
    {
        UpdateSliderValue(player);
    }

    public void StopInteraction(Player player)
    {

    }

    public void SetSliderValue(float value)
    {
        slider.value = value;
    }

    public float GetSliderValue()
    {
        return slider.value;
    }

    private void UpdateSliderValue(Player player)
    {
        if (!allowInteractSldier)
            return;

        Camera camera = player.PlayerInteraction.GetCamera();

        Ray ray = new(camera.transform.position, camera.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, rayDistance, boardLayer))
            return;

        Vector3 sliderDirection = maxPoint.position - minPoint.position;

        Vector3 hitDirection = hit.point - minPoint.position;

        float sliderLength = sliderDirection.magnitude;

        Vector3 normalizedSliderDirection = sliderDirection.normalized;

        float projectedDistance = Vector3.Dot(hitDirection, normalizedSliderDirection);

        float normalizedValue = projectedDistance / sliderLength;

        normalizedValue = Mathf.Clamp01(normalizedValue);

        slider.normalizedValue = normalizedValue;

        OnValueChanged?.Invoke();
    }

    public void DisableSlider()
    {
        allowInteractSldier = false;
        handleImage.color = handleDisabledColor;
        rightSliderImage.color = rightSliderDisabledColor;
        leftSliderImage.color = leftSliderDisabledColor;
    }

    public void EnableSlider()
    {
        allowInteractSldier = true;
        handleImage.color = handleOriginalColor;
        rightSliderImage.color = rightSliderOriginalColor;
        leftSliderImage.color = leftSliderOriginalColor;
    }
}