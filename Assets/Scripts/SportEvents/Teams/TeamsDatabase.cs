using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    menuName = "House Edge/Database/Teams",
    fileName = "Teams Database")]
public class TeamsDatabase : ScriptableObject
{
    public List<TeamDefinition> Teams;
}