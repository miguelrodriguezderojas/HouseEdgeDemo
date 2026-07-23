using UnityEngine;
using UnityEngine.UI;

public class NewspaperSheet : MonoBehaviour
{
    public Button nextSheetButton;

    public Button previousSheetButton;

    public Button nextSheetFrontPageButton;

    public NewspaperPageView frontPage;

    public NewspaperPageView backPage;

    public NewspaperFrontPageView frontPageView;

    public bool isFrontPage = false;
}
