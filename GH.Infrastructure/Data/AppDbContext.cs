using GH.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GH.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<EventParticipant> EventParticipants => Set<EventParticipant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Event>(b =>
        {
            b.Property(x => x.Title).IsRequired().HasMaxLength(200);
            b.Property(x => x.Location).IsRequired().HasMaxLength(200);
            b.Property(x => x.Details).HasMaxLength(2000);
        });

        modelBuilder.Entity<Participant>(b =>
        {
            b.Property(x => x.FirstName).IsRequired().HasMaxLength(100);
            b.Property(x => x.LastName).IsRequired().HasMaxLength(100);
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
            b.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<EventParticipant>(b =>
        {
            b.HasKey(x => new { x.EventId, x.ParticipantId });
            b.HasOne(x => x.Event).WithMany(x => x.Attendees).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Participant).WithMany(x => x.Events).HasForeignKey(x => x.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}

