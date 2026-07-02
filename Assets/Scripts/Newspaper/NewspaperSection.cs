using System.Collections.Generic;
using UnityEngine;

public class NewspaperSection : MonoBehaviour
{
    public string sectionName;

    public NewspaperArticleType sectionType;

    public List<NewspaperArticle> articlesSortByRelevance = new();
}