using Domains.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Lesson
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; } = default!;

        public Guid FunctionId { get; set; }
        public Function Function { get; set; } = default!;
        public Guid industryId { get; set; }
        public Industry Industry { get; set; } = default!;
        public string ValueProposition { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public string? PersonToContact { get; set; }

    }
}