using Avalonia.Controls;
using Avalonia.Controls.Templates;
using WeChatUI.Models;

namespace WeChatUI;

public partial class ChatPage : UserControl
{
    public ChatPage()
    {
        InitializeComponent();
    }
}

public class ChatTemplateSelector : IDataTemplate
{
    public IDataTemplate MyMessageTemplate { get; set; }

    public IDataTemplate OtherMessageTemplate { get; set; }

    public Control Build(object param)
    {
        return param switch
        {
            Message message when message.IsFromMe => MyMessageTemplate.Build(param),
            Message message when !message.IsFromMe => OtherMessageTemplate.Build(param),
            _ => new TextBlock { Text = "Unknown type " }
        };
    }

    public bool Match(object data) =>
        data is Message;
}