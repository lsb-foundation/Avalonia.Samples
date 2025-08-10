using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using System.Collections.Generic;
using WeChatUI.Models;

namespace WeChatUI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase, IRecipient<PropertyChangedMessage<Chat>>
{
    private readonly Dictionary<string, ChatPageViewModel> chatPageCache = [];

    public ChatListPageViewModel ChatListPageViewModel { get; }

    [ObservableProperty]
    public ChatPageViewModel chatPageViewModel;

    public MainWindowViewModel()
    {
        WeakReferenceMessenger.Default.Register(this);

        ChatListPageViewModel = new ChatListPageViewModel();
        ChatListPageViewModel.Initialize();
    }

    public void Receive(PropertyChangedMessage<Chat> message)
    {
        if (message.NewValue == null) return;

        if (chatPageCache.TryGetValue(message.NewValue.Name, out ChatPageViewModel chatPageViewModel))
        {
            ChatPageViewModel = chatPageViewModel;
            return;
        }

        ChatPageViewModel = new ChatPageViewModel(message.NewValue);
        ChatPageViewModel.Initialize();

        chatPageCache.Add(message.NewValue.Name, ChatPageViewModel);
    }
}
