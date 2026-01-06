using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WhatsAppNotificationAPI.Common.Constants;
using WhatsAppNotificationAPI.Infrastructure.Models;
using static WhatsAppNotificationAPI.Common.Constants.AppConstants;

namespace WhatsAppNotificationAPI.Infrastructure.Data
{
    public class WhatsAppAPIDbContext : DbContext
    {
        internal DbSet<WaUser> WaUsers { get; set; }
        internal DbSet<WaLog> WaLogs { get; set; }
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public WhatsAppAPIDbContext(
            DbContextOptions<WhatsAppAPIDbContext> options,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor
        )
            : base(options)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(_configuration.GetSection(SCHEMA_NAME).Value);

            base.OnModelCreating(modelBuilder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetAuditFields();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void SetAuditFields()
        {
            var entries = ChangeTracker
                .Entries<BaseRecord>()
                .Where(e => e.State == EntityState.Added);

            var httpContext = _httpContextAccessor.HttpContext;
            string ipAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? "Unknown";

            foreach (var entry in entries)
            {
                entry.Entity.EntryDate = DateTime.UtcNow;
                entry.Entity.MachineUser = Environment.UserName;
                entry.Entity.MachineName = Environment.MachineName;
                entry.Entity.MachineIp = ipAddress;
            }
        }
    }
}
