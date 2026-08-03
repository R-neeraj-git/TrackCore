using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.DTO.Auth;
using TrackCore.Application.Interfaces;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Web.Common.Security;

namespace TrackCore.Infrastructure.Auth
{
    public class UmbracoMemberService : IAppMemberService
    {
        private const string DefaultMemberTypeAlias = "member";
        private const string DefaultMemberGroup = "Member";

        private readonly IMemberManager _memberManager;
        private readonly IMemberSignInManager _signInManager;
        private readonly ILogger<UmbracoMemberService> _logger;

        public UmbracoMemberService(IMemberManager memberManager, IMemberSignInManager signInManager, ILogger<UmbracoMemberService> logger)
        {
            _memberManager = memberManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<AuthResultDto> RegisterMemberAsync(SignUpDto signUpDto)
        {
            try
            {
                var existing = await _memberManager.FindByEmailAsync(signUpDto.Email);
                if (existing is not null)
                {
                    return new AuthResultDto
                    {
                        IsSuccess = false,
                        ErrorMessage = "A member with this email already exists."
                    };
                }

                var identityUser = MemberIdentityUser.CreateNew(
                    username: signUpDto.Email,
                    email: signUpDto.Email,
                    isApproved: true,
                    memberTypeAlias: DefaultMemberTypeAlias,
                    name: $"{signUpDto.FirstName} {signUpDto.LastName}".Trim());

                var createResult = await _memberManager.CreateAsync(identityUser, signUpDto.Password);

                if (!createResult.Succeeded)
                {
                    return new AuthResultDto
                    {
                        IsSuccess = false,
                        ErrorMessage = string.Join("; ", createResult.Errors.Select(e => e.Description))
                    };
                }

                await _memberManager.AddToRolesAsync(identityUser, new[] { DefaultMemberGroup });

                return new AuthResultDto
                {
                    IsSuccess = true
                };

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to register member with email {Email}", signUpDto.Email);
                return new AuthResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred while registering. Please try again."
                };
            }
        }

        public async Task<AuthResultDto> LoginMemberAsync(LoginDto dto)
        {
            try
            {
                var signInResult = await _signInManager.PasswordSignInAsync(dto.Email, dto.Password, isPersistent: false, lockoutOnFailure: true);

                if (!signInResult.Succeeded)
                {
                    var errorMessage = signInResult.IsLockedOut
                        ? "This account is locked out due to multiple failed attempts."
                        : "Invalid email or password.";

                    return new AuthResultDto { IsSuccess = false, ErrorMessage = errorMessage };
                }

                var member = await _memberManager.FindByEmailAsync(dto.Email);

                return new AuthResultDto
                {
                    IsSuccess = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log in member with email {Email}", dto.Email);

                return new AuthResultDto
                {
                    IsSuccess = false,
                    ErrorMessage = "An unexpected error occurred while logging in. Please try again."
                };
            }
        }
    }
}
