using FreeLife.ViewModels;
namespace FreeLife.Views;
public partial class MainPage : ContentPage
{
 private readonly MainViewModel vm;
 private bool loaded;
 public MainPage(MainViewModel vm){InitializeComponent();BindingContext=this.vm=vm; Show(0);}
 protected override async void OnAppearing(){base.OnAppearing();if(!loaded){loaded=true;await vm.LoadCommand.ExecuteAsync(null);}}
 private void Show(int index){var sections=new[]{Home,Calendar,NewGoal,Stats};var tabs=new[]{HomeTab,CalendarTab,NewTab,StatsTab};for(int i=0;i<4;i++){sections[i].IsVisible=i==index;tabs[i].BackgroundColor=Color.FromArgb(i==index?"#C4E326":"#292C29");tabs[i].TextColor=Color.FromArgb(i==index?"#202221":"#A4AAA5");}}
 private void HomeClicked(object? s,EventArgs e)=>Show(0);
 private void CalendarClicked(object? s,EventArgs e)=>Show(1);
 private void NewClicked(object? s,EventArgs e)=>Show(2);
 private void StatsClicked(object? s,EventArgs e)=>Show(3);
 private void DayClicked(object? sender, EventArgs e){if(sender is Button {BindingContext:CalendarDay day} && day.Date!=null)vm.SelectedDay=day;}
}
