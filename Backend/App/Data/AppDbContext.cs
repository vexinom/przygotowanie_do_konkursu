using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Backend.Models;

namespace Backend.Data;

public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Problem> Problems { get; set; } = default!;
    public DbSet<Answer> Answers { get; set; } = default!;
    public DbSet<ProblemSet> ProblemSets { get; set; } = default!;
    public DbSet<HistoryEntry> History { get; set; } = default!;
    public DbSet<RoleRequest> Requests { get; set; } = default!;
    public DbSet<Group> Groups { get; set; } = default!;
    public DbSet<BugReport> BugReports { get; set; }
    public DbSet<Assignment> Assignments {get; set; }


    // w zasadzie nie wiem czy to będzie konieczne, ale żeby ef się nie gubił...
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // właściciel grupy (jeden użytkownik, wiele grup)
        modelBuilder.Entity<Group>()
            .HasOne(g => g.Owner)
            .WithMany()
            .HasForeignKey(g => g.OwnerId)
            .OnDelete(DeleteBehavior.Cascade);

        // członkowie grupy (wielu do wielu)
        modelBuilder.Entity<Group>()
            .HasMany(g => g.Users)
            .WithMany(u => u.Groups);

        modelBuilder.Entity<BugReport>()
            .HasOne(b => b.User)
            .WithMany()
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Group)
            .WithMany()
            .HasForeignKey(a => a.GroupId)
            .OnDelete(DeleteBehavior.Cascade);   // usunięcie grupy usuwa jej zadania

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.ProblemSet)
            .WithMany()
            .HasForeignKey(a => a.ProblemSetId)
            .OnDelete(DeleteBehavior.Restrict);  // nie da się usunąć ProblemSetu użytego w zadaniu

        modelBuilder.Entity<ProblemSet>() // wiele do wielu problem - problemSet
            .HasMany(s => s.Problems)
            .WithMany(p => p.ProblemSets);

        modelBuilder.Entity<Group>() // grupa 1:wiele ma wiele setów zadań
            .HasMany(g => g.ProblemSets)
            .WithMany();
    }
}
