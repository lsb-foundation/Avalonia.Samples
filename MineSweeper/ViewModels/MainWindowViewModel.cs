using MineSweeper.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MineSweeper.ViewModels;

internal partial class MainWindowViewModel : ViewModelBase
{
    private GameType currentGameType = GameType.Type9x9_10Mines;

    public MainWindowViewModel()
    {
        GenerateGameField(currentGameType);
    }

    [ObservableProperty]
    private GameField? gameField;

    [ObservableProperty]
    private double width;

    [ObservableProperty]
    private double height;

    [RelayCommand]
    private void GenerateGameField(GameType type)
    {
        currentGameType = type;
        GameField = type switch
        {
            GameType.Type9x9_10Mines => new GameField(9, 9, 10),
            GameType.Type9x9_35Mines => new GameField(9, 9, 35),
            GameType.Type16x16_40Mines => new GameField(16, 16, 40),
            GameType.Type16x16_99Mines => new GameField(16, 16, 99),
            GameType.Type30x16_99Mines => new GameField(30, 16, 99),
            GameType.Type30x16_170Mines => new GameField(30, 16, 170),
            _ => new GameField(9, 9, 10)
        };
        Width = GameField.Width + 80;
        Height = GameField.Height + 120;
    }

    [RelayCommand]
    private void NewGame() => GenerateGameField(currentGameType);

    [RelayCommand]
    private void Restart() => GameField!.Reset();

    [RelayCommand]
    private void Solve() => GameField!.GameOver(win: true);
}

