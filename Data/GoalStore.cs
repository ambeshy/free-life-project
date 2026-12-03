using FreeLife.Models;
using Microsoft.EntityFrameworkCore;
namespace FreeLife.Data;
public class GoalContext : DbContext
{
 public DbSet<Goal> Goals => Set<Goal>();
 public DbSet<DayResult> Results => Set<DayResult>();
 protected override void OnConfiguring(DbContextOptionsBuilder b) => b.UseSqlite($"Data Source={Path.Combine(FileSystem.AppDataDirectory, "freelife.db")}");
 protected override void OnModelCreating(ModelBuilder b)
 {
  b.Entity<Goal>().HasMany(x=>x.Results).WithOne().HasForeignKey(x=>x.GoalId).OnDelete(DeleteBehavior.Cascade);
  b.Entity<DayResult>().HasIndex(x=>new {x.GoalId,x.Date}).IsUnique();
 }
}
public class GoalStore
{
 public async Task<List<Goal>> LoadAsync()
 {
  await using var db = new GoalContext(); await db.Database.EnsureCreatedAsync();
  return await db.Goals.AsNoTracking().Include(x=>x.Results).OrderBy(x=>x.Id).ToListAsync();
 }
 public async Task AddAsync(Goal goal) { await using var db = new GoalContext(); db.Goals.Add(goal); await db.SaveChangesAsync(); }
 public async Task DeleteAsync(int id) { await using var db = new GoalContext(); var g=await db.Goals.FindAsync(id); if(g!=null) {db.Goals.Remove(g); await db.SaveChangesAsync();} }
 public async Task MarkAsync(int id, DateTime date, bool? success)
 {
  await using var db = new GoalContext();
  var g=await db.Goals.FindAsync(id) ?? throw new InvalidOperationException("Цель не найдена");
  date=date.Date;
  if(date<g.Start || date>=g.Start.AddDays(g.Duration) || date>DateTime.Today) throw new InvalidOperationException("Дата вне доступного периода");
  var r=await db.Results.SingleOrDefaultAsync(x=>x.GoalId==id && x.Date==date);
  if(success==null) {if(r!=null) db.Results.Remove(r);}
  else if(r==null) db.Results.Add(new DayResult {GoalId=id,Date=date,Success=success.Value});
  else r.Success=success.Value;
  await db.SaveChangesAsync();
 }
}
