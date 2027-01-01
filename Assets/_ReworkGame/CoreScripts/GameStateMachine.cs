// Перечисление состояний (пока базовое)
using System;

public enum GameState
{
    Menu,       // Главное меню
    Gameplay,   // Игрок ходит, стреляет, взаимодействует
    UI,  // Открыт инвентарь (WASD заблокированы)
    Pause,      // Пауза
    Dead    // Диалог с NPC
}

public class GameStateMachine
{
    public GameState CurrentState { get; private set; }

    public event Action<GameState> OnStateChanged;

    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) return;

        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
}