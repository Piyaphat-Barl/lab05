using System.Collections.ObjectModel;
using NoteApp.Models;

namespace NoteApp.Views;

public partial class NotesPage : ContentPage
{
    ObservableCollection<Models.Note> Notes { get; set; }

    public NotesPage()
    {
        InitializeComponent();
        Notes = new ObservableCollection<Models.Note>();
        listView.ItemsSource = Notes;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        Notes.Clear();

        var files = Directory.EnumerateFiles(App.FolderPath, "*.notes.txt");
        files = files.OrderByDescending(x => x);                    

        foreach (var filename in files)
        {
            Notes.Add(new Models.Note
            {
                Filename = filename,
                Text = File.ReadAllText(filename),
                Date = File.GetCreationTime(filename)
            });
        }
    }

    async void OnNoteAddedClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NoteEntryPage
        {
            BindingContext = new Note()
        });
    }

    async void OnListViewItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem != null)
        { 

            await Navigation.PushAsync(new NoteEntryPage
            {
            BindingContext = e.SelectedItem as Note
            });

        }
    }
}