using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName = "House Edge/Database/Pavilions",
    fileName = "Pavilions Database")]
public class PavilionsDatabase : ScriptableObject
{
    public List<SportEventPavilionDefinition> Pavilions;

    public List<SportEventPavilionState> CreateInitialState()
    {
        List<SportEventPavilionState> list = new();

        foreach(var p in Pavilions)
        {
            list.Add(p.CreateData());
        }

        return list;
    }
}