using Microsoft.Extensions.Logging;

namespace NoteApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("supermarket.ttf", "Supermarket");
                    fonts.AddFont("EkkamaiNew-Regular.ttf", "EkkamaiNewRegular");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIconsRegular");
                    fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIconsOutlinedRegular");
                    fonts.AddFont("MaterialIconsRound-Regular.otf", "MaterialIconsRoundRegular");
                    
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
