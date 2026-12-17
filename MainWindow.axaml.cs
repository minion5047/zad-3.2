using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace notatnik;

public partial class MainWindow : Window
{
    private const string TimestampFormat = "yyyy-MM-dd HH:mm";
    private const string HeaderSeparator = " — ";
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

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
        var rawTitle = TitleBox.Text?.Trim() ?? string.Empty;
        var rawBody = (BodyBox.Text ?? string.Empty).Replace("\r\n", "\n").TrimEnd();

        if (string.IsNullOrEmpty(rawTitle) && string.IsNullOrEmpty(rawBody))
        {
            return;
        }

        var note = new Note
        {
            Title = string.IsNullOrEmpty(rawTitle) ? "Bez tytułu" : rawTitle,
            Body = rawBody,
            SavedAt = DateTime.Now
        };

        _notes.Insert(0, note);
        if (!SaveAll())
        {
            _notes.RemoveAt(0);
            return;
        }

        TitleBox.Text = string.Empty;
        BodyBox.Text = string.Empty;
        ShowNotes();
    }

    private bool SaveAll()
    {
        var blocks = new List<string>(_notes.Count);
        foreach (var note in _notes)
        {
            var header = $"## {note.SavedAt.ToString(TimestampFormat, CultureInfo.InvariantCulture)}{HeaderSeparator}{note.Title}";
            blocks.Add(string.IsNullOrEmpty(note.Body) ? header : $"{header}\n{note.Body}");
        }

        var output = blocks.Count > 0 ? string.Join("\n\n", blocks) + "\n" : string.Empty;
        try
        {
            File.WriteAllText(_path, output, Utf8NoBom);
            StatusText.Text = "Zapisano";
            return true;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Nie udało się zapisać: {ex.Message}";
            return false;
        }
    }

    private void Load()
    {
        _notes.Clear();
        if (!File.Exists(_path))
        {
            ShowNotes();
            return;
        }

        var lines = File.ReadAllLines(_path, Encoding.UTF8);
        Note? current = null;
        var bodyLines = new List<string>();

        void FlushCurrent()
        {
            if (current is null)
            {
                return;
            }

            current.Body = string.Join("\n", bodyLines).TrimEnd('\n');
            _notes.Add(current);
            bodyLines.Clear();
        }

        foreach (var line in lines)
        {
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                FlushCurrent();
                current = ParseHeader(line[3..]);
            }
            else if (current is not null)
            {
                bodyLines.Add(line);
            }
        }

        FlushCurrent();
        ShowNotes();
    }

    private static Note ParseHeader(string header)
    {
        var separatorIndex = header.IndexOf(HeaderSeparator, StringComparison.Ordinal);
        if (separatorIndex < 0)
        {
            return new Note { Title = header.Trim(), SavedAt = DateTime.Now };
        }

        var datePart = header[..separatorIndex].Trim();
        var titlePart = header[(separatorIndex + HeaderSeparator.Length)..].Trim();
        var parsedDate = DateTime.TryParseExact(
            datePart,
            TimestampFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var dt)
            ? dt
            : DateTime.Now;

        return new Note
        {
            Title = titlePart,
            SavedAt = parsedDate
        };
    }

    private void ShowNotes()
    {
        var items = new List<string>(_notes.Count);
        foreach (var note in _notes)
        {
            var header = $"{note.SavedAt.ToString(TimestampFormat, CultureInfo.InvariantCulture)} — {note.Title}";
            items.Add(string.IsNullOrEmpty(note.Body) ? header : $"{header}\n{note.Body}");
        }

        NotesList.ItemsSource = items;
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
