using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;

namespace WeChatUI.Models;

public partial class Chat : ObservableObject
{
    [ObservableProperty]
    private string name;

    public string AvatarUrl { get; set; }

    [ObservableProperty]
    private Task<Bitmap> avatar;

    [ObservableProperty]
    private DateTime latestMessageTime;

    [ObservableProperty]
    private string latestMessageContent;
}
