using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Models
{
    public class EmployeeModel
    {
        public required int Id { get; set; }
        public int? ManagerId { get; set; }
        public required string Name { get; set; }
        public List<EmployeeModel> Subordinates { get; set; } = new List<EmployeeModel>();
    }
}
