using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MineSweeper.Models;

internal partial class Tile(int x, int y, Point location) : ObservableObject
{
    public Point Location { get; } = location;

    public int X { get; } = x;

    public int Y { get; } = y;

    [ObservableProperty]
    private bool isMine;

    [ObservableProperty]
    private int minesCount;

    [ObservableProperty]
    private bool isLocked = true;

    [ObservableProperty]
    private bool isMarked = false;

    [ObservableProperty]
    private bool isMarkQuestion = false;

    [ObservableProperty]
    private bool isExploded = false;

    public int ClickCount { get; set; }
}
