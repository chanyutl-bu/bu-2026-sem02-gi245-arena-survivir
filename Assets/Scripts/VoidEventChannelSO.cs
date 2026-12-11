using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDied", menuName = "Events/Void Event Channel")]
public class VoidEventChannelSO : ScriptableObject
{
    public event Action Raised;

    public void Raise()
    {
        Raised?.Invoke();
    }
}
