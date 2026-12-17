using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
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
        _path = Path.Combine(ProjectDirectory(), "notatki.json");
        Load();
    }

    private void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        _notes.Add(new Note
        {
            Title = TitleBox.Text ?? string.Empty,
            Body = BodyBox.Text ?? string.Empty,
            SavedAt = DateTime.Now
        });

        File.WriteAllText(_path, JsonSerializer.Serialize(_notes, new JsonSerializerOptions
        {
            WriteIndented = true
        }));

        TitleBox.Text = string.Empty;
        BodyBox.Text = string.Empty;
        ShowNotes();
    }

    private void Load()
    {
        if (!File.Exists(_path))
        {
            ShowNotes();
            return;
        }

        var loaded = JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(_path));
        if (loaded is not null)
        {
            _notes.AddRange(loaded);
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
