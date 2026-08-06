using System;
using System.Collections.Generic;
using System.Text;

namespace TrackCore.Domain.Entities
{
    public class ProjectEntity
    {
        public int Id { get; set; }
        public Guid ProjectGuid { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public string? ProjectIcon { get; set; }
        public string Status { get; set; } = default!;
        public string ProjectLead { get; set; } = default!;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal DevelopmentHours { get; set; }
        public decimal QaHours { get; set; }
        public decimal DevopsHours { get; set; }
    }
}
