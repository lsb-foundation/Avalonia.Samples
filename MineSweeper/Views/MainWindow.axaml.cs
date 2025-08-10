using Avalonia.Controls;
using Avalonia.Input;
using MineSweeper.Models;
using MineSweeper.ViewModels;

namespace MineSweeper.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Tile_PointerPressed(object? sender, PointerPressedEventArgs e)
    {
        var mainWindowViewModel = this.DataContext as MainWindowViewModel;
        var border = sender as Border;
        if (border?.DataContext is Tile tile)
        {
            if (e.Properties.IsLeftButtonPressed)
            {
                mainWindowViewModel!.GameField!.ClickTileCommand.Execute(tile);
            }
            if (e.Properties.IsRightButtonPressed)
            {
                tile.ClickCount = e.ClickCount;
                mainWindowViewModel!.GameField!.MarkCommand.Execute(tile);
            }
        }
        e.Handled = true;
    }
}