using backend.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.Infrastructure.Persistence.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.Property(r => r.Description).HasMaxLength(500);

            builder.HasOne(r => r.Tenant)
                   .WithMany(t => t.Roles)
                   .HasForeignKey(r => r.TenantId)
                   .OnDelete(DeleteBehavior.Restrict); // 👈 FIX: Changed from Cascade to Restrict
        }
    }
}
