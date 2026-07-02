using System.Collections.Generic;
using UnityEngine;

public class NewspaperIssueBuilder
{
    public NewspaperIssue CreateNewspaperIssueFromPages(List<NewspaperPage> pages, int day)
    {
        NewspaperIssue newspaperIssue = new NewspaperIssue()
        {
            pages = pages,
            day = day
        };

        return newspaperIssue;
    }
}
