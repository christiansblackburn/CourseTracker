using Microsoft.Extensions.Logging;

namespace TermPlanner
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
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

#if ANDROID
            builder.Services.AddSingleton<INotificationManagerService, TermPlanner.Platforms.Android.NotificationManagerService>();

#endif


            /*
             * #elif IOS
                        builder.Services.AddSingleton<INotificationManagerService, TermPlanner.Platforms.iOS.NotificationManagerService>();
            #elif MACCATALYST
                        builder.Services.AddSingleton<INotificationManagerService, TermPlanner.Platforms.MacCatalyst.NotificationManagerService>();
            */

            return builder.Build();
        }
    }
}
