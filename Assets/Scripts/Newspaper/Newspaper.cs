using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Newspaper : Holdable, IInteractable
{
    [SerializeField]
    private Transform useOffset;

    [SerializeField]
    private NewspaperSheet sheetsPrefab;

    [SerializeField] 
    private Transform rightSheetParent;

    [SerializeField]
    private Transform leftSheetParent;

    [SerializeField]    
    private Transform sheetsParent;

    private int currentSheet = 0;

    private List<NewspaperSheet> sheetsList = new();

    private List<NewspaperPageView> pageViews = new List<NewspaperPageView>();

    [SerializeField]
    private GameObject leftOutlineMesh;

    [SerializeField]
    private GameObject rightOutlineMesh;

    public bool CanInteract => !isHeld;

    private NewspaperIssue newspaperIssue;

    [SerializeField]
    private ArticleCutout articleCutoutPrefab;

    private Player interactorPlayer;

    public void Initialize(NewspaperIssue newspaperIssue)
    {
        this.newspaperIssue = newspaperIssue;

        InstantiateNecessarySheets();
        LoadSheetsContent();
        LoadFrontPageContent();

        ActivateCurrentPages();
    }

    public void Interact(Player player)
    {
        if (isHeld)
            return;
        PickUpItem(player);
        interactorPlayer = player;
    }

    public override void PickUpItem(Player player)
    {
        base.PickUpItem(player);
    }

    public override void DropItem(Player player, Transform dropOrigin)
    {
        base.DropItem(player, dropOrigin);

        player.PlayerController.enabled = true;
    }

    public override void UseItem(Player player)
    {
        Transform useParent = player.HeldController.holdParent;

        transform.SetParent(useParent, false);

        useParent.localPosition = useOffset.localPosition;
        useParent.localRotation = useOffset.localRotation;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        player.PlayerController.enabled = false;
    }

    public override void AlternativeUseItem(Player player)
    {
        Transform holdParent = player.HeldController.holdParent;

        transform.SetParent(holdParent, false);

        holdParent.localPosition = holdOffset.localPosition;
        holdParent.localRotation = holdOffset.localRotation;

        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        player.PlayerController.enabled = true;
    }

    private void InstantiateNecessarySheets()
    {
        // el mas 1 es porque la portada no cuenta como page
        int necessarySheets = (newspaperIssue.pages.Count + 1) / 2;

        if (necessarySheets < 2)
            necessarySheets = 2;

        for (int i = 0; i < necessarySheets; i++)
        {
            NewspaperSheet sheet = Instantiate(sheetsPrefab);

            sheet.transform.SetParent(sheetsParent, false);
            sheet.transform.localPosition = Vector3.zero;
            sheet.transform.localRotation = Quaternion.identity;

            sheet.gameObject.SetActive(false);

            sheetsList.Add(sheet);

            sheet.nextSheetButton?.onClick.AddListener(NextSheet);
            sheet.previousSheetButton?.onClick.AddListener(PreviousSheet);
            sheet.nextSheetFrontPageButton?.onClick.AddListener(NextSheet);
        }

        SetSheetAsFrontPage(sheetsList.First());

        foreach (NewspaperSheet sheet in sheetsList)
        {
            if(!sheet.isFrontPage)
                pageViews.Add(sheet.frontPage);

            pageViews.Add(sheet.backPage);
        }
    }

    private void SetSheetAsFrontPage(NewspaperSheet sheet)
    {
        sheet.isFrontPage = true;

        sheet.frontPage.gameObject.SetActive(false);
        sheet.frontPageView.gameObject.SetActive(true);
    }

    private void LoadSheetsContent()
    {
        for (int i = 0; i < newspaperIssue.pages.Count; i++)
        {
            NewspaperPageView view = pageViews[i];

            NewspaperPage content = newspaperIssue.pages[i];

            view.LoadPageContent(content, this);
        }
    }

    private void LoadFrontPageContent()
    {
        NewspaperSheet frontSheet = sheetsList.Where(page => page.isFrontPage).FirstOrDefault();

        NewspaperFrontPageView frontPage = frontSheet.frontPageView;

        frontPage.LoadFrontPageContent(newspaperIssue.frontPage);
    }

    public void NextSheet()
    {
        if (currentSheet > sheetsList.Count)
        {
            currentSheet = sheetsList.Count;
            return;
        }

        currentSheet++;
        ActivateCurrentPages();
    }

    public void PreviousSheet()
    {
        if(currentSheet <= 0)
        {
            currentSheet = 0;
            return;
        }

        currentSheet--;
        ActivateCurrentPages();
    }

    private void ActivateCurrentPages()
    {
        DeactivateAllSheets();

        if (currentSheet == 0)
        {
            SetSheetParent(sheetsList[currentSheet], rightSheetParent, true);
            leftOutlineMesh.SetActive(false);
            rightOutlineMesh.SetActive(true);
        }
        else if (currentSheet == sheetsList.Count)
        {
            SetSheetParent(sheetsList[currentSheet - 1], leftSheetParent, true);
            leftOutlineMesh.SetActive(true);
            rightOutlineMesh.SetActive(false);
        }
        else {
            SetSheetParent(sheetsList[currentSheet], rightSheetParent, true);
            SetSheetParent(sheetsList[currentSheet -1], leftSheetParent, true);
            leftOutlineMesh.SetActive(true);
            rightOutlineMesh.SetActive(true);
        }
    }

    private void DeactivateAllSheets()
    {
        foreach(NewspaperSheet sheet in sheetsList)
        {
            sheet.gameObject.SetActive(false);
        }
    }

    private void SetSheetParent(NewspaperSheet sheet, Transform parent, bool active)
    {
        sheet.transform.SetParent(parent, false);

        sheet.transform.transform.localPosition = Vector3.zero;
        sheet.transform.transform.localRotation = Quaternion.identity;

        sheet.gameObject.SetActive(active);
    }

    public void CutArticleSlot(NewspaperSlotView slotView)
    {
        ArticleCutout articleCutout = Instantiate(articleCutoutPrefab);
        articleCutout.SetCutoutArticle(slotView.GetArticle());
        articleCutout.PickUpItem(interactorPlayer);
    }
}
