using CommunityToolkit.Maui;
using InputKit.Shared.Controls;
using MyUraniumDemo.ViewModels;
using MyUraniumDemo.Views;
using UraniumUI;
using UraniumUI.Icons.MaterialSymbols;

namespace MyUraniumDemo
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseUraniumUIBlurs()
                .UseUraniumUI()
                .UseUraniumUIMaterial()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");

                    fonts.AddMaterialSymbolsFonts();

                });

            builder.Services.AddCommunityToolkitDialogs();
            builder.Services.AddTransient<WithOutUranium>();
            builder.Services.AddTransient<WithUranium>();
            builder.Services.AddTransient<WithOutUraniumViewModel>();
            builder.Services.AddTransient<WithUraniumViewModel>();
            builder.Services.AddSingleton< MainPage>();


            return builder.Build();
        }
    }
}
