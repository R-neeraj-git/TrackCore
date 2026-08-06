using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TrackCore.Application.DTO.Auth;
using TrackCore.Application.Interfaces.Auth;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Security;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.Security;

namespace TrackCore.Infrastructure.Auth
{
    public class UmbracoMemberService : IAppMemberService
    {
        private const string DefaultMemberTypeAlias = "member";
        private const string DefaultMemberGroup = "Member";
        private const int MemberIdStartingValue = 1001;
        private const string MemberIdPropertyAlias = "memberId";
        private const string MemberIdCookieName = "memberId";

        private readonly IMemberManager _memberManager;
        private readonly IMemberSignInManager _signInManager;
        private readonly IMemberService _memberService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<UmbracoMemberService> _logger;

        public UmbracoMemberService(IMemberManager memberManager, IMemberSignInManager signInManager, ILogger<UmbracoMemberService> logger, IHttpContextAccessor httpContextAccessor, IMemberService memberService)
        {
            _memberManager = memberManager;
            _signInManager = signInManager;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _memberService = memberService;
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

                // Assign the sequential numeric memberId to the underlying IMember
                var member = _memberService.GetByKey(identityUser.Key);
                if (member is null)
                {
                    _logger.LogError("Member {Key} was created but could not be re-fetched to assign memberId", identityUser.Key);
                    return new AuthResultDto { IsSuccess = false, ErrorMessage = "Registration failed. Please try again." };
                }

                var nextMemberId = GetNextMemberId();
                member.SetValue(MemberIdPropertyAlias, nextMemberId);
                _memberService.Save(member);

                // Registration signs the member in immediately (cookie-based session)
                await _signInManager.SignInAsync(identityUser, isPersistent: false);

                // Set cookie
                SetMemberIdCookie(nextMemberId);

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

                var identityMember = await _memberManager.FindByEmailAsync(dto.Email);

                if (identityMember != null)
                {
                    var member = _memberService.GetByKey(identityMember.Key);

                    if (member != null)
                    {
                        var memberId = member.GetValue<int>(MemberIdPropertyAlias);
                        SetMemberIdCookie(memberId);
                    }
                }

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

        public async Task LogoutMemberAsync()
        {
            try
            {
                await _signInManager.SignOutAsync();

                DeleteMemberIdCookie();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log out member.");
                throw new InvalidOperationException("An unexpected error occurred while logging out. Please try again.", ex);
            }
        }

        #region Private Helper Methods
        private int GetNextMemberId()
        {
            var allMembers = _memberService.GetAll(0, int.MaxValue, out _);
            var maxId = allMembers
                .Select(m => m.GetValue<int>(MemberIdPropertyAlias))
                .DefaultIfEmpty(MemberIdStartingValue - 1)
                .Max();

            return maxId < MemberIdStartingValue ? MemberIdStartingValue : maxId + 1;
        }

        private void SetMemberIdCookie(int memberId)
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Append(
                MemberIdCookieName,
                memberId.ToString(),
                new CookieOptions
                {
                    HttpOnly = false,                      
                    Secure = true,                         
                    SameSite = SameSiteMode.None,          
                    Expires = DateTimeOffset.UtcNow.AddMinutes(30),
                    IsEssential = true
                });
        }

        private void DeleteMemberIdCookie()
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(
                MemberIdCookieName,
                new CookieOptions
                {
                    Secure = true,
                    SameSite = SameSiteMode.None
                });
        }
        #endregion
    }
}
