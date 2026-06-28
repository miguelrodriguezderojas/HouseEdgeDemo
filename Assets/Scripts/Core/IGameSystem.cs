using System.Collections;
using UnityEngine;

public interface IGameSystem
{
    IEnumerator Initialize();

    IEnumerator InitializeWorld();
}
