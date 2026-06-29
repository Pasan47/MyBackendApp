using Microsoft.EntityFrameworkCore;
//using System.Data.Entity;
using MyBackendApp.Models;
using MyBackendApp.Models.Interfaces;
using System.Security.AccessControl;
namespace MyBackendApp.Models
{
    public class AppDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Models.Voter> Voters { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // 1. Get all entities that are Added or Modified
            var modifiedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var auditLogs = new List<AuditLog>();

            foreach (var entry in modifiedEntries)
            {
                // 2. Capture changes (Example using simple JSON serialization)
                var changes = new
                {
                    Original = entry.State == EntityState.Modified ? entry.OriginalValues.ToObject() : null,
                    Current = entry.CurrentValues.ToObject()
                };

                auditLogs.Add(new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString(),
                    Changes = System.Text.Json.JsonSerializer.Serialize(changes),
                    Timestamp = DateTime.UtcNow
                });

                // 3. Handle IAuditable timestamps (as before)
                if (entry.Entity is IAuditable auditable)
                {
                    if (entry.State == EntityState.Added) auditable.CreatedAt = DateTime.UtcNow;
                    if (entry.State == EntityState.Modified) auditable.UpdatedAt = DateTime.UtcNow;
                }
            }

            // 4. Add logs to the context and save everything
            if (auditLogs.Any())
            {
                AuditLogs.AddRange(auditLogs);
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
