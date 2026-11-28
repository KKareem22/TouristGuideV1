namespace TouristGuide.Application.Interfaces
{
    public record UserBasicInfo(string FirstName, string LastName, string FullName);

    public interface IUserLookupService
    {
        Task<UserBasicInfo?> GetUserBasicInfoAsync(string userId);
        Task<Dictionary<string, UserBasicInfo>> GetUsersBasicInfoAsync(IEnumerable<string> userIds);
    }
}
