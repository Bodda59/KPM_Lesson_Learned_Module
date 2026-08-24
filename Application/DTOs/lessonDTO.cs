using System;
namespace Application.DTOs
{
    public class LessonDTO
    {
        public Guid id { get; set; }
        public string title { get; set; } = string.Empty;
        public string projectName { get; set; } = string.Empty;
        public Guid departmentId { get; set; }
        public Guid functionId { get; set; }
        public Guid industryId { get; set; }
        public string valueProposition { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public string? imageUrl { get; set; }
        public string? personToContact { get; set; }
    }
}