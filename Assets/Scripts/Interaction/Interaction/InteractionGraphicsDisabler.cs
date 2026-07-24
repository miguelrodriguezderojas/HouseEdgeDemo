using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InteractionGraphicsDisabler : MonoBehaviour
{
    [Header("Image Graphics")]
    [SerializeField] private List<Image> imageGraphics;

    private List<Color> originalColors = new List<Color>();

    private List<Color> disabledColors = new List<Color>();

    private float disabledAlpha = 50f / 255f;

    private void Awake()
    {
        originalColors.Clear();
        disabledColors.Clear();

        foreach (Image image in imageGraphics)
        {
            originalColors.Add(image.color);
            disabledColors.Add(new Color(image.color.r, image.color.g, image.color.b, disabledAlpha));
        }
    }

    public void DisableGraphics()
    {

        for (int i = 0; i < imageGraphics.Count; i++)
        {
            imageGraphics[i].color = disabledColors[i];
        }
    }

    public void EnableGraphics()
    {
        for (int i = 0; i < imageGraphics.Count; i++)
        {
            imageGraphics[i].color = originalColors[i];
        }
    }
}
