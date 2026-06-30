using TMPro;
using UnityEngine;

public class Newspaper : Holdable, IInteractable
{
    [SerializeField]
    private Transform useOffset;

    [SerializeField]
    private TextMeshProUGUI headerText;

    [SerializeField]
    private TextMeshProUGUI newsText;

    public void Initialize(int day, string news)
    {
        SetHeaderText(day);
        SetNewsText(news);
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);
    }

    public override void PickUpItem(Player player)
    {
        base.PickUpItem(player);
    }

    public override void DropItem(Transform dropOrigin)
    {
        base.DropItem(dropOrigin);
    }

    public override void UseItem()
    {
        base.UseItem();
    }

    private void SetHeaderText(int day)
    {
        headerText.text = $"Noticias - Día {day}";
    }

    private void SetNewsText(string news)
    {
        newsText.text = news;
    }
}
