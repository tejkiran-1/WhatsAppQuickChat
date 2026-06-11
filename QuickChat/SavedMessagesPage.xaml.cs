using QuickChat.ViewModels;

namespace QuickChat;

public partial class SavedMessagesPage : ContentPage
{
    public SavedMessagesPage(SavedMessagesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
