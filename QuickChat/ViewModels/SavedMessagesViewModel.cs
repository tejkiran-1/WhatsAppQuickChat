using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickChat.Models;
using SQLite;

namespace QuickChat.ViewModels;

public partial class SavedMessagesViewModel : ObservableObject
{
    [ObservableProperty]
    private string _newMessage = string.Empty;

    public ObservableCollection<SavedMessage> Messages { get; } = new();

    private SQLiteAsyncConnection _db;

    public SavedMessagesViewModel()
    {
        InitializeDatabaseAsync();
    }

    private async Task InitializeDatabaseAsync()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "quickchat.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<SavedMessage>();
        
        await LoadMessagesAsync();
    }

    private async Task LoadMessagesAsync()
    {
        var messages = await _db.Table<SavedMessage>().OrderByDescending(m => m.Id).ToListAsync();
        
        MainThread.BeginInvokeOnMainThread(() =>
        {
            Messages.Clear();
            foreach (var msg in messages)
            {
                Messages.Add(msg);
            }
        });
    }

    [RelayCommand]
    private async Task SaveMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(NewMessage))
            return;

        var message = new SavedMessage { Text = NewMessage.Trim() };
        await _db.InsertAsync(message);
        
        Messages.Insert(0, message); // Add to top of list
        NewMessage = string.Empty;   // Clear input
    }

    [RelayCommand]
    private async Task SelectMessageAsync(SavedMessage message)
    {
        if (message == null)
            return;

        // Navigate back and pass the message text
        await Shell.Current.GoToAsync("..", new Dictionary<string, object>
        {
            { "SelectedMessage", message.Text }
        });
    }

    [RelayCommand]
    private async Task EditMessageAsync(SavedMessage message)
    {
        if (message == null) return;

        string result = await App.Current.MainPage.DisplayPromptAsync("Edit Message", "Update your message:", initialValue: message.Text);
        if (!string.IsNullOrWhiteSpace(result) && result != message.Text)
        {
            message.Text = result.Trim();
            await _db.UpdateAsync(message);
            
            // To update UI, replace the item in the ObservableCollection
            int index = Messages.IndexOf(message);
            if (index >= 0)
            {
                Messages[index] = message;
            }
        }
    }

    [RelayCommand]
    private async Task DeleteMessageAsync(SavedMessage message)
    {
        if (message == null) return;

        bool confirm = await App.Current.MainPage.DisplayAlert("Delete Message", "Are you sure you want to delete this message?", "Yes", "No");
        if (confirm)
        {
            await _db.DeleteAsync(message);
            Messages.Remove(message);
        }
    }
}
