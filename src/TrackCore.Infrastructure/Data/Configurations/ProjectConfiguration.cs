using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Domain.Entities;

namespace TrackCore.Infrastructure.Data.Configurations
{
    public class ProjectConfiguration : IEntityTypeConfiguration<ProjectEntity>
    {
        public void Configure(EntityTypeBuilder<ProjectEntity> builder)
        {
            builder.ToTable("Projects");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedOnAdd();

            builder.Property(p => p.ProjectGuid).IsRequired();
            builder.HasIndex(p => p.ProjectGuid).IsUnique();

            builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(2000);
            builder.Property(p => p.ProjectIcon).HasMaxLength(500);
            builder.Property(p => p.Status).HasMaxLength(50).IsRequired();
            builder.Property(p => p.ProjectLead).HasMaxLength(100).IsRequired();

            builder.Property(p => p.DevelopmentHours).HasColumnType("decimal(8,2)").HasDefaultValue(0.00m);
            builder.Property(p => p.QaHours).HasColumnType("decimal(8,2)").HasDefaultValue(0.00m);
            builder.Property(p => p.DevopsHours).HasColumnType("decimal(8,2)").HasDefaultValue(0.00m);
        }
    }
}
