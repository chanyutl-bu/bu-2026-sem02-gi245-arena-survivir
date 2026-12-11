using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ScoreChanged", menuName = "Events/Int Event Channel")]
public class IntEventChannelSO : ScriptableObject
{
    public event Action<int> Raised;

    public void Raise(int value)
    {
        Raised?.Invoke(value);
    }
}
