using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using WeChatUI.Models;

namespace WeChatUI.ViewModels;

public partial class ChatPageViewModel : ViewModelBase
{
    public ChatPageViewModel(Chat chat)
    {
        Chat = chat;
    }

    public Chat Chat { get; }

    public ObservableCollection<Message> ChatMessages { get; } = [];

    public void Initialize()
    {
        // Simulate loading chat messages
        ChatMessages.Add(new Message { Content = "你好!", Timestamp = DateTime.Parse("2025-07-24 08:01:29") });
        ChatMessages.Add(new Message { Content = "Hi!", Timestamp = DateTime.Parse("2025-07-24 08:01:29"), IsFromMe = true });
        ChatMessages.Add(new Message { Content = "感觉怎么样?", Timestamp = DateTime.Parse("2025-07-24 08:10:37") });
        ChatMessages.Add(new Message { Content = "有钱真好，哈哈哈哈", Timestamp = DateTime.Parse("2025-07-24 08:10:37"), IsFromMe = true });
        ChatMessages.Add(new Message { Content = "滚!", Timestamp = DateTime.Parse("2025-07-24 08:26:23") });
    }
}
