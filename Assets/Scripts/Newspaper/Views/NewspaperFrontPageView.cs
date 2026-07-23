using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewspaperFrontPageView : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI title;

    [SerializeField]
    private TextMeshProUGUI date;

    [SerializeField]
    private TextMeshProUGUI article1;

    [SerializeField]
    private TextMeshProUGUI article2;

    [SerializeField]
    private TextMeshProUGUI article3;

    public void LoadFrontPageContent(NewspaperFrontPage content)
    {
        title.text = "DAILY NEWS";

        date.text = content.GetDate();

        NewspaperArticle newspaperArticle1 = content.GetArticle(0);
        if(newspaperArticle1 != null)
            article1.text = content.GetArticle(0).Header;

        NewspaperArticle newspaperArticle2 = content.GetArticle(1);
        if (newspaperArticle2 != null)
            article2.text = newspaperArticle2.Header;

        NewspaperArticle newspaperArticle3 = content.GetArticle(2);
        if (newspaperArticle3 != null)
            article3.text = newspaperArticle3.Header;
    }
}
