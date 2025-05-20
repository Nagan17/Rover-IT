using System;
public static class GameEvents
{
    public static event Action OnAddPlayer;

    public static void AddPlayer()
    {
        OnAddPlayer?.Invoke();
    }
}
