using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domains.Entities
{
    public class Industry
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset ModifiedDate { get; set; }
        public List<Lesson> lessons { get; set; } = new List<Lesson>();
    }
}
