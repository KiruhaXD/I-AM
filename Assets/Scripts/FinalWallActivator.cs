using UnityEngine;
using System;

public class FinalWallActivator : MonoBehaviour
{
    public event Action OnFinalRoomEntered;

    private void OnEnable() // Срабатывает когда стена становится активной
    {
        OnFinalRoomEntered?.Invoke(); // вызов события
    }
}
