using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private readonly string _path;
    private readonly List<Note> _notes = new();

    public MainWindow()
    {
        InitializeComponent();
        _path = Path.Combine(ProjectDirectory(), "notatki.md");
        Load();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        var note = new Note
        {
            Title = TitleBox.Text?.Trim() ?? string.Empty,
            Body = BodyBox.Text?.TrimEnd() ?? string.Empty,
            SavedAt = DateTime.Now
        };

        _notes.Insert(0, note);
        SaveAll();

        TitleBox.Text = string.Empty;
        BodyBox.Text = string.Empty;
        ShowNotes();
    }

    private void SaveAll()
    {
        var blocks = new List<string>();
        foreach (var note in _notes)
        {
            blocks.Add($"## {note.SavedAt:yyyy-MM-dd HH:mm:ss} - {note.Title}\n{note.Body}");
        }

        File.WriteAllText(_path, string.Join("\n\n", blocks) + "\n", new UTF8Encoding(false));
    }

    private void Load()
    {
        if (!File.Exists(_path))
        {
            ShowNotes();
            return;
        }

        var content = File.ReadAllText(_path, Encoding.UTF8);
        var blocks = content.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
        foreach (var block in blocks)
        {
            var lines = block.Split('\n');
            if (lines.Length == 0) continue;

            var header = lines[0].TrimStart('#', ' ');
            var dashIndex = header.IndexOf(" - ", StringComparison.Ordinal);
            var title = dashIndex >= 0 ? header[(dashIndex + 3)..] : header;
            var body = lines.Length > 1 ? string.Join("\n", lines[1..]) : string.Empty;

            _notes.Add(new Note
            {
                Title = title,
                Body = body,
                SavedAt = DateTime.Now
            });
        }

        ShowNotes();
    }

    private void ShowNotes()
    {
        var lines = new List<string>();
        foreach (var note in _notes)
        {
            lines.Add(string.IsNullOrEmpty(note.Body) ? note.Title : note.Title + "\n" + note.Body);
        }

        NotesList.ItemsSource = lines;
    }

    private static string ProjectDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "notatnik.csproj")))
            {
                return dir.FullName;
            }

            dir = dir.Parent;
        }

        return Directory.GetCurrentDirectory();
    }
}

public class Note
{
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public DateTime SavedAt { get; set; }
}
