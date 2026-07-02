using UnityEngine;

public class NewspaperSlot : MonoBehaviour
{
    private NewspaperSlotSize slotSize;

    private NewspaperArticle slotArticle = null;

    public NewspaperSlot(NewspaperSlotSize articleSize)
    {
        slotSize = articleSize;
    }

    public void SetSlotArticle(NewspaperArticle article)
    {
        slotArticle = article;
    }

    public NewspaperArticle GetSlotArticle()
    {
        return slotArticle;
    }

    public bool IsFree()
    {
        return slotArticle == null;
    }

    public NewspaperSlotSize GetSlotSize()
    {
        return slotSize;
    }
}

public enum NewspaperSlotSize
{
    Small,
    Medium,
    Large
}