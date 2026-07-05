using UnityEngine;
using TMPro;

public class ArticleCutout : Holdable, IInteractable
{
    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI bodyText;

    public bool CanInteract => !isHeld;

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);
    }

    public void SetArticleCutoutContent(NewspaperArticle article)
    {
        headerText.text = article.Title;
        bodyText.text = article.Body;
    }
}
