using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewspaperManager : MonoBehaviour, IGameSystem
{
    public static NewspaperManager Instance;

    [SerializeField] private Newspaper newspaperPrefab;

    private NewspaperArticlesBuilder articlesBuilder;

    private NewspaperSectionBuilder sectionBuilder;

    private NewspaperIssueBuilder newspaperBuilder;

    private NewspaperPagesBuilder pagesBuilder;

    private NewspaperFrontPageBuilder frontPageBuilder;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        articlesBuilder = new NewspaperArticlesBuilder();
        sectionBuilder = new NewspaperSectionBuilder();
        newspaperBuilder = new NewspaperIssueBuilder();
        pagesBuilder = new NewspaperPagesBuilder();
        frontPageBuilder = new NewspaperFrontPageBuilder();
    }

    public IEnumerator Initialize()
    {
        yield break;
    }

    public IEnumerator InitializeWorld()
    {
        yield break;
    }

    public NewspaperIssue CreateNewspaperIssueForDay(int day)
    {
        int previousDay = day - 1;

        List<NewspaperArticle> articles = articlesBuilder.CreateArticlesForDay(previousDay);

        if (articles == null || articles.Count <= 0)
            return null;

        List<NewspaperSection> sections = sectionBuilder.CreateSectionsFromArticles(articles);

        List<NewspaperPage> newspaperPages = pagesBuilder.CreatePagesFromSections(sections);

        NewspaperIssue newspaperIssue = newspaperBuilder.CreateNewspaperIssueFromPages(newspaperPages, day);

        NewspaperFrontPage frontPage = frontPageBuilder.CreateFrontPageFromArticles(articles);

        newspaperIssue.frontPage = frontPage;

        return newspaperIssue;
    }

    public Newspaper SpawnNewspaper(Transform spawn)
    {
        int newspaperIssueDay = TimeManager.Instance.GetCurrentDay();

        NewspaperIssue newspaperIssue = CreateNewspaperIssueForDay(newspaperIssueDay);

        if (newspaperIssue == null)
            return null;

        Newspaper newspaper = Instantiate(newspaperPrefab, spawn.position, spawn.rotation);

        newspaper.Initialize(newspaperIssue);

        return newspaper;
    }
}
