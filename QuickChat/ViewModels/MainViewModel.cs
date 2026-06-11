using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickChat.Models;
using System.Text.Json;
using SQLite;

namespace QuickChat.ViewModels;

public partial class MainViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private string _countryCode = "+91";

    [ObservableProperty]
    private string _phoneNumber = string.Empty;

    [ObservableProperty]
    private string _customMessage = string.Empty;

    public ObservableCollection<RecentNumber> RecentNumbers { get; } = new();
    public ObservableCollection<QuickTemplate> QuickTemplates { get; } = new();

    private SQLiteAsyncConnection _db;

    public MainViewModel()
    {
        InitializeDatabaseAsync();
    }

    private async Task InitializeDatabaseAsync()
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "quickchat.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<RecentNumber>();

        await LoadDataAsync();

        if (QuickTemplates.Count == 0)
        {
            // Add default templates
            QuickTemplates.Add(new QuickTemplate { Title = "Hello", Message = "Hello, how are you?" });
            QuickTemplates.Add(new QuickTemplate { Title = "Meeting", Message = "Can we schedule a meeting?" });
            QuickTemplates.Add(new QuickTemplate { Title = "Follow Up", Message = "Just following up on our last conversation." });
            SaveTemplates();
        }
    }

    [RelayCommand]
    private async Task OpenWhatsAppAsync()
    {
        if (string.IsNullOrWhiteSpace(PhoneNumber))
            return;

        // Ensure CountryCode has '+' if it's not empty, but user requested "+91" by default so it's handled
        var cc = CountryCode?.Trim() ?? "";
        if (!string.IsNullOrEmpty(cc) && !cc.StartsWith("+"))
            cc = "+" + cc;

        var num = PhoneNumber.Replace(" ", "").Replace("-", "");
        var fullNumber = $"{cc}{num}".Replace("+", ""); // WhatsApp uri needs number without '+'
        
        var message = Uri.EscapeDataString(CustomMessage);
        var uri = $"whatsapp://send?phone={fullNumber}&text={message}";
        
        try
        {
            bool success = await Launcher.Default.OpenAsync(new Uri(uri));
            if (!success)
            {
                // Fallback to web if app is not installed
                await Launcher.Default.OpenAsync(new Uri($"https://wa.me/{fullNumber}?text={message}"));
            }

            // Save to recent (DB)
            // Primary key is the number (num)
            var existing = await _db.Table<RecentNumber>().Where(r => r.PhoneNumber == num).FirstOrDefaultAsync();
            if (existing != null)
            {
                existing.LastUsed = DateTime.Now;
                existing.CountryCode = cc; // update country code if it changed
                existing.Message = CustomMessage; // replace message if edited
                await _db.UpdateAsync(existing);
            }
            else
            {
                var newRec = new RecentNumber 
                { 
                    PhoneNumber = num, 
                    CountryCode = cc,
                    Message = CustomMessage,
                    LastUsed = DateTime.Now 
                };
                await _db.InsertAsync(newRec);
            }
            
            await LoadDataAsync();
        }
        catch (Exception)
        {
            // Handle invalid URI or other exceptions
            await App.Current.MainPage.DisplayAlert("Error", "Could not open WhatsApp.", "OK");
        }
    }

    [RelayCommand]
    private void SelectTemplate(QuickTemplate template)
    {
        if (template != null)
        {
            CustomMessage = template.Message;
        }
    }

    [RelayCommand]
    private void SelectRecentNumber(RecentNumber recent)
    {
        if (recent != null)
        {
            PhoneNumber = recent.PhoneNumber;
            CountryCode = recent.CountryCode;
            CustomMessage = recent.Message;
        }
    }

    [RelayCommand]
    private async Task OpenLinkedInAsync()
    {
        try
        {
            await Launcher.Default.OpenAsync(new Uri("https://www.linkedin.com/in/tejkiran1/"));
        }
        catch (Exception)
        {
            // Ignore if it fails to open
        }
    }

    private async Task LoadDataAsync()
    {
        var recents = await _db.Table<RecentNumber>().OrderByDescending(x => x.LastUsed).ToListAsync();
        
        MainThread.BeginInvokeOnMainThread(() =>
        {
            RecentNumbers.Clear();
            foreach (var r in recents.Take(10))
            {
                RecentNumbers.Add(r);
            }

            var templatesJson = Preferences.Default.Get("QuickTemplates", string.Empty);
            if (!string.IsNullOrEmpty(templatesJson))
            {
                QuickTemplates.Clear();
                var templates = JsonSerializer.Deserialize<List<QuickTemplate>>(templatesJson);
                if (templates != null)
                {
                    foreach (var t in templates)
                        QuickTemplates.Add(t);
                }
            }
        });
    }

    private void SaveTemplates()
    {
        var templatesJson = JsonSerializer.Serialize(QuickTemplates);
        Preferences.Default.Set("QuickTemplates", templatesJson);
    }

    [RelayCommand]
    private async Task NavigateToSavedMessagesAsync()
    {
        await Shell.Current.GoToAsync(nameof(SavedMessagesPage));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.ContainsKey("SelectedMessage"))
        {
            CustomMessage = query["SelectedMessage"].ToString() ?? string.Empty;
        }
    }
}
