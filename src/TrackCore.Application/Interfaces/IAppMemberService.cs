using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.DTO.Auth;

namespace TrackCore.Application.Interfaces
{
    public interface IAppMemberService
    {
        Task<AuthResultDto> RegisterMemberAsync(SignUpDto signUpDto);
        Task<AuthResultDto> LoginMemberAsync(LoginDto loginDto);
        Task LogoutMemberAsync();
    }
}
