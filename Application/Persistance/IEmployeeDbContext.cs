using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Persistance
{
    public interface IEmployeeDbContext
    {
        public DbSet<EmployeeEntity> Employees { get; set; }
    }
}
