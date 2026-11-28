using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Application.Interfaces;

namespace TouristGuide.Infrastructure.Identity
{
    public class UserLookupService : IUserLookupService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserLookupService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<UserBasicInfo?> GetUserBasicInfoAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return null;

            return new UserBasicInfo(
                user.FirstName,
                user.LastName,
                $"{user.FirstName} {user.LastName}".Trim()
            );
        }

        public async Task<Dictionary<string, UserBasicInfo>> GetUsersBasicInfoAsync(IEnumerable<string> userIds)
        {
            var distinctIds = userIds.Distinct().ToList();
            if (distinctIds.Count == 0) return new();

            var users = await _userManager.Users
                .Where(u => distinctIds.Contains(u.Id))
                .Select(u => new
                {
                    u.Id,
                    u.FirstName,
                    u.LastName
                })
                .ToListAsync();

            return users.ToDictionary(
                u => u.Id,
                u => new UserBasicInfo(
                    u.FirstName,
                    u.LastName,
                    $"{u.FirstName} {u.LastName}".Trim()
                )
            );
        }
    }
}