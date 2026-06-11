using SQLite;

namespace QuickChat.Models;

public class SavedMessage
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Text { get; set; } = string.Empty;
}
