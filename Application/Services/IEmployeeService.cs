using Application.Models;
using Domain.Entities;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public interface IEmployeeService
    {
        Task<OneOf<EmployeeModel, string>> GetEmployeeWithSubordinates(int employeeId);
    }
}
