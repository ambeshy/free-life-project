namespace FreeLife.Models;
public class Goal
{
 public int Id { get; set; }
 public string Name { get; set; } = "";
 public DateTime Start { get; set; }
 public int Duration { get; set; }
 public List<DayResult> Results { get; set; } = new();
 public override string ToString() => Name;
}
public class DayResult
{
 public int Id { get; set; }
 public int GoalId { get; set; }
 public DateTime Date { get; set; }
 public bool Success { get; set; }
}
