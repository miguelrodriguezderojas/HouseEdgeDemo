using System.Collections.Generic;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.UI;

public class TeamStarsDisplay : MonoBehaviour
{
    [SerializeField]
    private List<Image> starsImages = new List<Image>();

    [SerializeField]
    private Sprite emptyStar;

    [SerializeField]
    private Sprite halfStar;

    [SerializeField]
    private Sprite fullStar;

    public void RenderStars(float stars)
    {
        ResetStars();

        float renderedStars = stars;

        int counter = 0;

        while(renderedStars >= 1)
        {
            RenderFullStar(starsImages[counter]);
            renderedStars -= 1;
            counter += 1;
        }

        if(renderedStars >= 0.5f)
        {
            RenderHalfStar(starsImages[counter]);
        }
    }

    private void RenderHalfStar(Image star)
    {
        star.sprite = halfStar;
    }

    private void RenderFullStar(Image star)
    {
        star.sprite = fullStar;
    }

    private void ResetStars()
    {
        foreach(Image image in starsImages)
        {
            image.sprite = emptyStar;
        }
    }
}
