using FreeLife.Data;
using FreeLife.ViewModels;
using FreeLife.Views;
namespace FreeLife;
public static class MauiProgram
{
 public static MauiApp CreateMauiApp() => MauiApp.CreateBuilder().UseMauiApp<App>()
 .ServicesSetup().Build();
 private static MauiAppBuilder ServicesSetup(this MauiAppBuilder builder)
 {
  builder.Services.AddSingleton<GoalStore>();
  builder.Services.AddSingleton<MainViewModel>();
  builder.Services.AddSingleton<MainPage>();
  return builder;
 }
}
