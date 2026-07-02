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

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        articlesBuilder = new NewspaperArticlesBuilder();
        sectionBuilder = new NewspaperSectionBuilder();
        newspaperBuilder = new NewspaperIssueBuilder();
        pagesBuilder = new NewspaperPagesBuilder();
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
        List<NewspaperArticle> articles = articlesBuilder.CreateArticlesForDay(day);

        List<NewspaperSection> sections = sectionBuilder.CreateSectionsFromArticles(articles);

        List<NewspaperPage> newspaperPages = pagesBuilder.CreatePagesFromSections(sections);

        NewspaperIssue newspaperIssue = newspaperBuilder.CreateNewspaperIssueFromPages(newspaperPages, day);

        return newspaperIssue;
    }

    public void SpawnNewspaper(Transform spawn)
    {
        int previousDay = TimeManager.Instance.GetCurrentDay() - 1;

        NewspaperIssue newspaperIssue = CreateNewspaperIssueForDay(previousDay);

        Newspaper newspaper = Instantiate(newspaperPrefab, spawn.position, spawn.rotation);

        newspaper.Initialize(newspaperIssue);
    }
}
