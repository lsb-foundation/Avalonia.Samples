using MineSweeper.Helpers;
using MineSweeper.Models;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;

namespace MineSweeper.ViewModels;

internal partial class GameField : ViewModelBase
{
    const int tileWidth = 32;
    const int tileHeight = 32;
    private bool isStarted = false;
    private readonly DispatcherTimer timer;

    public GameField(int xCount, int yCount, int minesCount)
    {
        XCount = xCount;
        YCount = yCount;
        Width = xCount * tileWidth + 16; //add padding
        Height = yCount * tileHeight + 16;
        MinesCount = minesCount;

        timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Default, Timer_Ticks)
        {
            IsEnabled = false
        };

        for (int x = 0; x < xCount; ++x)
            for (int y = 0; y < yCount; ++y)
            {
                var location = new Point(x * tileWidth, y * tileHeight);
                var tile = new Tile(x, y, location);
                Tiles.Add(tile);
            }
    }

    public int MinesCount { get; }

    public List<Tile> Tiles { get; } = [];

    public int XCount { get; }

    public int YCount { get; }

    [ObservableProperty]
    private double width;

    [ObservableProperty]
    private double height;

    [ObservableProperty]
    private int timeUsed = 0;

    public int MarkedCount =>
        Tiles.Count(t => t.IsMarked);

    [ObservableProperty]
    private string? message;

    public bool IsWin
    {
        get
        {
            foreach (var lockedTile in Tiles.Where(t => t.IsLocked))
            {
                if (!lockedTile.IsMine) return false;
                if (lockedTile.IsMine && !lockedTile.IsMarked) return false;
            }
            return true;
        }
    }

    private void Timer_Ticks(object? sender, EventArgs e)
    {
        TimeUsed++;
    }

    [RelayCommand]
    private void ClickTile(Tile tile)
    {
        if (!tile.IsLocked) return;
        if (!isStarted)
        {
            Initialize(tile);
            isStarted = true;
        }

        OpenTile(tile);
    }

    [RelayCommand]
    private void Mark(Tile tile)
    {
        if (!isStarted) return;

        if (tile.ClickCount == 1)
        {
            if (tile.IsMarkQuestion)
            {
                tile.IsMarkQuestion = false;
            }
            else
            {
                tile.IsMarked = !tile.IsMarked;
                if (IsWin) GameOver(win: true);
            }
        }
        else if (tile.ClickCount == 2)
        {
            tile.IsMarkQuestion = true;
            tile.IsMarked = false;
        }

        OnPropertyChanged(nameof(MarkedCount));
    }

    private void Initialize(Tile clickedTile)
    {
        var random = new Random(Guid.NewGuid().GetHashCode());
        var neighbors = GetNeighborsIndex(clickedTile, includeSelf: true);

        var mineIndexes = Enumerable
            .Range(0, XCount * YCount)
            .Except(neighbors)
            .OrderBy(i => random.Next())
            .Take(MinesCount)
            .ToList();

        foreach (var tile in Tiles)
        {
            int index = tile.Y * XCount + tile.X;
            if (mineIndexes.Contains(index))
            {
                tile.IsMine = true;
                //tile.MinesCount = -1;
            }
            else
            {
                neighbors = GetNeighborsIndex(tile);
                tile.MinesCount = neighbors
                    .Where(mineIndexes.Contains)
                    .Count();
            }
        }

        timer.Start();
    }

    private void OpenTile(Tile tile)
    {
        if (!tile.IsLocked) return;
        if (tile.IsMine)
        {
            tile.IsExploded = true;
            GameOver();
            return;
        }

        OpenNeighborTiles(tile);

        if (IsWin) GameOver(true);
    }

    private void OpenNeighborTiles(Tile self)
    {
        if (!self.IsLocked) return;
        if (self.IsMine) return;

        self.IsLocked = false;

        if (self.MinesCount != 0) return;

        var neighbors = GetNeighbors(self);
        foreach (var neighbor in neighbors)
        {
            OpenNeighborTiles(neighbor);
        }
    }

    public void GameOver(bool win = false)
    {
        if (!isStarted) return;

        timer.Stop();

        foreach (var tile in Tiles.Where(t => t.IsLocked))
        {
            tile.IsLocked = false;
        }

        Message = win ? "Good job!" : "You lose";
    }

    public void Reset()
    {
        if (!isStarted) return;

        foreach (var tile in Tiles)
        {
            tile.IsLocked = true;
            tile.IsMarked = false;
        }

        Message = string.Empty;

        timer.Stop();
        TimeUsed = 0;
        timer.Start();
    }

    private IEnumerable<Tile> GetNeighbors(Tile tile, bool includeSelf = false)
    {
        int pX = Math.Max(0, tile.X - 1);
        int nX = Math.Min(XCount - 1, tile.X + 1);
        int pY = Math.Max(0, tile.Y - 1);
        int nY = Math.Min(YCount - 1, tile.Y + 1);

        return
            from t in Tiles
            where t.X.IsBetween(pX, nX)
                && t.Y.IsBetween(pY, nY)
                && (includeSelf || t != tile)
            select t;
    }

    private IEnumerable<int> GetNeighborsIndex(Tile tile, bool includeSelf = false) =>
        GetNeighbors(tile, includeSelf).Select(t => t.Y * XCount + t.X);
}
