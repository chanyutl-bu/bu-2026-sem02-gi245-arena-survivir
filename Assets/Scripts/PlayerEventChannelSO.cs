using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerEvents", menuName = "Events/Player Event Channel")]
public class PlayerEventChannelSO : ScriptableObject
{
    public event Action<int> HpChanged;
    public event Action Died;

    public void RaiseHpChanged(int currentHp)
    {
        HpChanged?.Invoke(currentHp);
    }

    public void RaiseDied()
    {
        Died?.Invoke();
    }
}
