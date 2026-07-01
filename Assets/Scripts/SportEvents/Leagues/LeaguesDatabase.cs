using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LeaguesDatabase", menuName = "House Edge/Sports Events/Leagues Database")]
public class LeaguesDatabase : ScriptableObject
{
    public List<LeagueDefinition> Leagues;
}
