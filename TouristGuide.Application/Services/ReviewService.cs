using TouristGuide.Application.DTOs.Review;
using TouristGuide.Application.Interfaces;
using TouristGuide.Domain.Entities;
using TouristGuide.Domain.Enums;
using TouristGuide.Domain.Interfaces;

namespace TouristGuide.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _uow;
        private readonly IUserLookupService _userLookup;

        public ReviewService(IUnitOfWork uow, IUserLookupService userLookup)
        {
            _uow = uow;
            _userLookup = userLookup;
        }

        public async Task<IReadOnlyList<ReviewDto>> GetForEntityAsync(
            string referenceType,
            int referenceId,
            string? currentUserId = null)
        {
            if (!Enum.TryParse<ReferenceType>(referenceType, true, out var rt))
                throw new Exception($"Invalid reference type: {referenceType}");

            var repo = _uow.GetRepository<Review, int>();
            var all = await repo.GetAllAsync();
            var reviews = all
                .Where(r => r.ReferenceType == rt && r.ReferenceId == referenceId && !r.IsDeleted)
                .OrderByDescending(r => r.ReviewDate)
                .ToList();

            if (reviews.Count == 0)
                return [];

            var profileRepo = _uow.GetRepository<TouristProfile, int>();
            var allProfiles = await profileRepo.GetAllAsync();
            var profileIds = reviews.Select(r => r.TouristProfileId).ToHashSet();
            var profilesMap = allProfiles
                .Where(p => profileIds.Contains(p.Id))
                .ToDictionary(p => p.Id);

            var userIds = profilesMap.Values.Select(p => p.UserId).Distinct();
            var usersMap = await _userLookup.GetUsersBasicInfoAsync(userIds);

            return reviews.Select(r =>
            {
                profilesMap.TryGetValue(r.TouristProfileId, out var profile);
                var reviewerUserId = profile?.UserId ?? string.Empty;
                var userInfo = !string.IsNullOrEmpty(reviewerUserId)
                    ? usersMap.GetValueOrDefault(reviewerUserId)
                    : null;

                var isOwner = !string.IsNullOrEmpty(currentUserId)
                              && !string.IsNullOrEmpty(reviewerUserId)
                              && string.Equals(currentUserId, reviewerUserId, StringComparison.Ordinal);

                return new ReviewDto
                {
                    Id = r.Id,
                    ReferenceType = r.ReferenceType.ToString(),
                    ReferenceId = r.ReferenceId,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    ReviewDate = r.ReviewDate,
                    UserId = reviewerUserId,
                    ReviewerName = userInfo?.FullName ?? string.Empty,
                    ReviewerImageUrl = profile?.ProfileImageUrl,
                    IsOwner = isOwner
                };
            }).ToList();
        }

        public async Task<ReviewDto> CreateAsync(string userId, CreateReviewDto dto)
        {
            if (!Enum.TryParse<ReferenceType>(dto.ReferenceType, true, out var rt))
                throw new Exception($"Invalid reference type: {dto.ReferenceType}");

            // Resolve TouristProfileId from UserId
            var profileRepo = _uow.GetRepository<TouristProfile, int>();
            var profiles = await profileRepo.GetAllAsync();
            var profile = profiles.FirstOrDefault(p => p.UserId == userId)
                ?? throw new Exception("Tourist profile not found.");

            var repo = _uow.GetRepository<Review, int>();
            var entity = new Review
            {
                ReferenceType = rt,
                ReferenceId = dto.ReferenceId,
                Rating = dto.Rating,
                Comment = dto.Comment,
                ReviewDate = DateTime.UtcNow,
                TouristProfileId = profile.Id
            };
            repo.Add(entity);
            await _uow.SaveChangesAsync();

            var userInfo = await _userLookup.GetUserBasicInfoAsync(userId);

            return new ReviewDto
            {
                Id = entity.Id,
                ReferenceType = entity.ReferenceType.ToString(),
                ReferenceId = entity.ReferenceId,
                Rating = entity.Rating,
                Comment = entity.Comment,
                ReviewDate = entity.ReviewDate,
                UserId = userId,
                ReviewerName = userInfo?.FullName ?? string.Empty,
                ReviewerImageUrl = profile.ProfileImageUrl,
                IsOwner = true
            };
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var profileRepo = _uow.GetRepository<TouristProfile, int>();
            var profiles = await profileRepo.GetAllAsync();
            var profile = profiles.FirstOrDefault(p => p.UserId == userId)
                ?? throw new UnauthorizedAccessException();

            var repo = _uow.GetRepository<Review, int>();
            var review = await repo.GetByIdAsync(id) ?? throw new Exception($"Review {id} not found.");
            if (review.TouristProfileId != profile.Id) throw new UnauthorizedAccessException();
            review.IsDeleted = true;
            repo.Update(review);
            await _uow.SaveChangesAsync();
        }
    }
}