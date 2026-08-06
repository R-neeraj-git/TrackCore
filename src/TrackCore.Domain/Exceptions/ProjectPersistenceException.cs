using System;
using System.Collections.Generic;
using System.Text;

namespace TrackCore.Domain.Exceptions
{
    public class ProjectPersistenceException : Exception
    {
        public ProjectPersistenceException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
