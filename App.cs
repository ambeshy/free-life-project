using FreeLife.Views;
using Microsoft.Extensions.DependencyInjection;
namespace FreeLife;
public class App(IServiceProvider services) : Application
{
 protected override Window CreateWindow(IActivationState? activationState)
 {
  try { return new Window(services.GetRequiredService<MainPage>()); }
  catch(Exception ex) { return new Window(new ContentPage { Content = new ScrollView { Content = new Label { Text = ex.ToString(), Margin = 20, TextColor = Colors.Black } }, BackgroundColor = Colors.White }); }
 }
}
