using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TrackCore.Domain.Entities;

namespace TrackCore.Infrastructure.Data
{
    public class TrackCoreDbContext : DbContext
    {
        public TrackCoreDbContext(DbContextOptions<TrackCoreDbContext> options) : base(options)
        {
        }

        public DbSet<ProjectEntity> Projects => Set<ProjectEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new Configurations.ProjectConfiguration());
            base.OnModelCreating(modelBuilder);
        }
    }
}
