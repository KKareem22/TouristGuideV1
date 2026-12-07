using TouristGuide.Domain.Entities;

namespace TouristGuide.Application.Specification
{
    public class ChatSessionsSpecification : BaseSpecifications<AiChatSession, int>
    {
        public ChatSessionsSpecification(string userId)
            : base(s => s.UserId == userId)
        {
            AddInclude(s => s.Messages);
        }
    }
}