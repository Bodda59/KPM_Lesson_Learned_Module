using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domains.Entities
{
    public class Function
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset LastModifiedDate { get; set; }
        public List<DepartmentFunction> DepartmentFunctions { get; set; } = new List<DepartmentFunction>();
        public List<Lesson> lessons { get; set; } = new List<Lesson>();

    }
}
