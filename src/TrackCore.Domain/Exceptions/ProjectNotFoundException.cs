using System;
using System.Collections.Generic;
using System.Text;

namespace TrackCore.Domain.Exceptions
{
    public class ProjectNotFoundException : Exception
    {
        public Guid ProjectGuid { get; }

        public ProjectNotFoundException(Guid projectGuid)
            : base($"Project with GUID '{projectGuid}' was not found.")
        {
            ProjectGuid = projectGuid;
        }
    }
}
