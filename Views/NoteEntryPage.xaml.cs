using NoteApp.Models;

namespace NoteApp.Views;

public partial class NoteEntryPage : ContentPage
{
    public NoteEntryPage()
    {
        InitializeComponent();
    }

    async void OnsaveButtonClicked(object sender, EventArgs e)
    {
        var note = (Note)BindingContext;

        if (string.IsNullOrWhiteSpace(note.Filename))
        {
            note.Filename = Path.Combine(App.FolderPath, $"{Path.GetRandomFileName()}.notes.txt");
        }

        File.WriteAllText(note.Filename, note.Text);
        await Navigation.PopAsync();
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var note = (Note)BindingContext;

        if (File.Exists(note.Filename))
            File.Delete(note.Filename);

        await Navigation.PopAsync();
    }
}