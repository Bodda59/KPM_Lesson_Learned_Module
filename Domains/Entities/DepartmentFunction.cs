using System;
using System.Collections.Generic;
using System.Text;

namespace Domains.Entities
{
    public class DepartmentFunction
    {
        public Guid FunctionId { get; set; }
        public Function Function { get; set; }
        public Guid DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
