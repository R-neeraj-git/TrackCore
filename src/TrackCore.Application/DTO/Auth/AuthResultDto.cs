using System;
using System.Collections.Generic;
using System.Text;

namespace TrackCore.Application.DTO.Auth
{
    public class AuthResultDto
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
