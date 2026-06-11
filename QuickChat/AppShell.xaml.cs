namespace QuickChat;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(SavedMessagesPage), typeof(SavedMessagesPage));
	}
}
