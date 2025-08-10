using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace WeChatUI.Models;

public partial class Message : ObservableObject
{
    [ObservableProperty]
    private string content;

    [ObservableProperty]
    private DateTime timestamp;

    [ObservableProperty]
    private bool isRead;

    [ObservableProperty]
    private bool isFromMe;
}
