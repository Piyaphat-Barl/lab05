using Microsoft.Extensions.DependencyInjection;

namespace NoteApp;
using System.IO;


    public partial class App : Application
    {
    public static string FolderPath { get; private set; }
    public App()
        {
            InitializeComponent();
            FolderPath = FileSystem.AppDataDirectory;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new MainPage()));
        }
    }