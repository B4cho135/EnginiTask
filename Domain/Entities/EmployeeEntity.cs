using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class EmployeeEntity : BaseEntity<int>
    {
        public int? ManagerId { get; set; }
        public EmployeeEntity? Manager { get; set; }
        public required string Name { get; set; }
    }
}
