using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeChatUI.Models;

namespace WeChatUI.ViewModels;

[ObservableRecipient]
public partial class ChatListPageViewModel : ViewModelBase
{
    public ObservableCollection<Chat> ChatList { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedRecipients]
    private Chat selectedChat;

    public async void Initialize()
    {
        using var stream = AssetLoader.Open(new Uri("avares://WeChatUI/Assets/chats.json"));
        var list = await JsonSerializer.DeserializeAsync<List<Chat>>(stream);
        foreach (var chat in list)
        {
            chat.Avatar = LoadFromWeb(new Uri(chat.AvatarUrl));
            ChatList.Add(chat);
        }
    }

    public static async Task<Bitmap> LoadFromWeb(Uri url)
    {
        using var httpClient = new HttpClient();
        try
        {
            var response = await httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            var data = await response.Content.ReadAsByteArrayAsync();
            return new Bitmap(new MemoryStream(data));
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"An error occurred while downloading image '{url}' : {ex.Message}");
            return null;
        }
    }

    public static Bitmap LoadFromResource(Uri resourceUri)
    {
        return new Bitmap(AssetLoader.Open(resourceUri));
    }
}
