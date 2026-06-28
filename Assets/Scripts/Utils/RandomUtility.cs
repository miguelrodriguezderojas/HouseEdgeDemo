using System;

public static class RandomUtility
{
    public static T RandomEnum<T>() where T : Enum
    {
        T[] values = (T[])Enum.GetValues(typeof(T));

        return values[UnityEngine.Random.Range(0, values.Length)];
    }
}