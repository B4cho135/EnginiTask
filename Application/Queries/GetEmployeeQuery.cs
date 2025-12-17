using Application.Models;
using Application.Persistance;
using Application.Services;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OneOf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Queries
{
    public class GetEmployeeQuery : IRequest<OneOf<EmployeeModel, string>>
    {
        public required int Id { get; set; }
    }

    public class GetEmployeeQueryHandler : IRequestHandler<GetEmployeeQuery, OneOf<EmployeeModel, string>>
    {
        private readonly IEmployeeService _employeeService;

        public GetEmployeeQueryHandler(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        public async Task<OneOf<EmployeeModel, string>> Handle(GetEmployeeQuery request, CancellationToken cancellationToken)
        {
            return await _employeeService.GetEmployeeWithSubordinates(request.Id);
        }
    }
}
