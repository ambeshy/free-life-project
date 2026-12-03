using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FreeLife.Data;
using FreeLife.Models;
using System.Collections.ObjectModel;
using System.Globalization;
namespace FreeLife.ViewModels;
public record CalendarDay(string Label, DateTime? Date, Color Background);
public partial class MainViewModel(GoalStore store) : ObservableObject
{
 public string[] Categories {get;} = ["Курение","Алкоголь","Социальные сети","Компьютерные игры","Сладкое","Своя зависимость"];
 public ObservableCollection<Goal> Goals {get;} = new();
 public ObservableCollection<CalendarDay> Days {get;} = new();
 [ObservableProperty] private string category="Курение";
 [ObservableProperty] private string customName="";
 [ObservableProperty] private string duration="30";
 [ObservableProperty] private DateTime start=DateTime.Today;
 [ObservableProperty] private Goal? selectedGoal;
 [ObservableProperty] private CalendarDay? selectedDay;
 [ObservableProperty] private string monthTitle="";
 [ObservableProperty] private string statistics="Выберите или создайте цель";
 [ObservableProperty] private string message="";
 [ObservableProperty] private double progress;
 [ObservableProperty] private bool busy;
 private DateTime month=new(DateTime.Today.Year,DateTime.Today.Month,1);
 public bool IsCustom => Category=="Своя зависимость";
 partial void OnCategoryChanged(string value)=>OnPropertyChanged(nameof(IsCustom));
 partial void OnSelectedGoalChanged(Goal? value) { if(value!=null) month=new(value.Start.Year,value.Start.Month,1); Render(); }
 private async Task Run(Func<Task> action) { if(Busy)return; Busy=true; Message=""; try {await action();} catch(Exception e){Message=e.Message;} finally{Busy=false;} }
 private async Task Reload(int? id=null) {var list=await store.LoadAsync(); Goals.Clear(); foreach(var g in list) Goals.Add(g); SelectedGoal=Goals.FirstOrDefault(x=>x.Id==id)??Goals.FirstOrDefault(); Render();}
 [RelayCommand] private Task Load()=>Run(()=>Reload(SelectedGoal?.Id));
 [RelayCommand] private Task Add()=>Run(async()=> {var name=IsCustom?CustomName.Trim():Category; if(string.IsNullOrWhiteSpace(name)||name.Length>100||!int.TryParse(Duration,out int n)||n<1||n>3650){Message="Введите название (до 100 символов) и срок от 1 до 3650 дней";return;} var g=new Goal{Name=name,Start=Start.Date,Duration=n}; await store.AddAsync(g); await Reload(g.Id); CustomName=""; Message="Цель создана";});
 [RelayCommand] private Task Delete()=>Run(async()=>{if(SelectedGoal==null)return; var page=Application.Current?.Windows.FirstOrDefault()?.Page; if(page==null||!await page.DisplayAlertAsync("Удаление","Удалить цель и все её записи?","Удалить","Отмена"))return; await store.DeleteAsync(SelectedGoal.Id);await Reload();});
 [RelayCommand] private void Previous(){month=month.AddMonths(-1);Render();}
 [RelayCommand] private void Next(){month=month.AddMonths(1);Render();}
 [RelayCommand] private Task Success()=>Mark(true);
 [RelayCommand] private Task Relapse()=>Mark(false);
 [RelayCommand] private Task Clear()=>Mark(null);
 private Task Mark(bool? value)=>Run(async()=>{if(SelectedGoal==null||SelectedDay?.Date is not DateTime date){Message="Выберите цель и дату";return;} var id=SelectedGoal.Id;var oldMonth=month; await store.MarkAsync(id,date,value); await Reload(id);month=oldMonth;Render();SelectedDay=Days.FirstOrDefault(x=>x.Date==date);});
 private void Render()
 {
  SelectedDay=null; Days.Clear(); MonthTitle=month.ToString("MMMM yyyy",CultureInfo.GetCultureInfo("ru-RU"));
  foreach(var s in new[]{"Пн","Вт","Ср","Чт","Пт","Сб","Вс"}) Days.Add(new(s,null,Color.FromArgb("#8A8C8F")));
  for(int i=0;i<((int)month.DayOfWeek+6)%7;i++) Days.Add(new("",null,Color.FromArgb("#8A8C8F")));
  var g=SelectedGoal;
  for(int d=1;d<=DateTime.DaysInMonth(month.Year,month.Month);d++) {var date=month.AddDays(d-1);var r=g?.Results.FirstOrDefault(x=>x.Date==date);var enabled=g!=null&&date>=g.Start&&date<g.Start.AddDays(g.Duration)&&date<=DateTime.Today;Days.Add(new(d.ToString(),date,Color.FromArgb(r!=null?(r.Success?"#C4E326":"#E6A6A6"):enabled?"#EBECEE":"#8A8C8F")));}
  if(g==null){Progress=0;Statistics="Выберите или создайте цель";return;}
  int ok=g.Results.Count(x=>x.Success), fail=g.Results.Count(x=>!x.Success), best=0, streak=0; DateTime? prev=null;
  foreach(var r in g.Results.Where(x=>x.Success).OrderBy(x=>x.Date)){streak=prev?.AddDays(1)==r.Date?streak+1:1;best=Math.Max(best,streak);prev=r.Date;}
  Progress=(double)ok/g.Duration; Statistics=$"Успешные дни: {ok} из {g.Duration} ({Progress:P0})\nСрывы: {fail} · Лучшая серия: {best}\nПериод: {g.Start:dd.MM.yyyy} — {g.Start.AddDays(g.Duration-1):dd.MM.yyyy}"+(ok==g.Duration?"\nЦель достигнута!":"");
 }
}
