namespace TouristGuide.Application.DTOs.AI
{
    public class ChatSessionDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? LastMessage { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}