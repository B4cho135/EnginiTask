using Application.Models;
using Application.Persistance;
using Application.Services;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OneOf;
using OneOf.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeDbContext _employeeDbContext;

        public EmployeeService(IEmployeeDbContext employeeDbContext)
        {
            _employeeDbContext = employeeDbContext;
        }

        public async Task<OneOf<EmployeeModel, string>> GetEmployeeWithSubordinates(int employeeId)
        {
            var employee = await _employeeDbContext.Employees
                .FirstOrDefaultAsync(x => x.Id == employeeId);

            if(employee == null)
            {
                return $"Employee with id {employeeId} can't be found";
            }

            var response = new EmployeeModel()
            {
                Id = employee.Id,
                Name = employee.Name,
                ManagerId = employee.ManagerId,
            };

            response = await GetSubordinatesAsync(response);

            return response;
        }

        private async Task<EmployeeModel> GetSubordinatesAsync(EmployeeModel model)
        {
            // Single call to db to retrieve all subordinates from the root
            // with an index on ManagerId, even with millions of rows
            // the response will be instantaneous

            //function code here:
            //
            //CREATE OR REPLACE FUNCTION public.get_subordinates(root_id int)
            //RETURNS SETOF public."Employees"
            //LANGUAGE sql
            //STABLE
            //AS $$
            //    WITH RECURSIVE "Subordinates" AS(
            //        SELECT*
            //        FROM public."Employees"
            //        WHERE "Id" = root_id

            //        UNION ALL

            //        SELECT e.*
            //        FROM public."Employees" e
            //        INNER JOIN "Subordinates" r ON e."ManagerId" = r."Id"
            //    )
            //    SELECT*
            //    FROM "Subordinates"
            //    WHERE "Id" <> root_id;
            //$$;

            var rootEmployeeSubordinates = await _employeeDbContext.Employees
            .FromSqlInterpolated($@"SELECT * FROM public.get_subordinates({model.Id})")
            .AsNoTracking()
            .Select(x => new EmployeeModel
            {
                Id = x.Id,
                Name = x.Name,
                ManagerId = x.ManagerId
            })
            .ToListAsync();

            //rearrange subordinates so each subordinate contains only employees below them
            model.Subordinates = rootEmployeeSubordinates.Where(x => x.ManagerId == model.Id).ToList();

            foreach(var subordinate in model.Subordinates)
            {
                subordinate.Subordinates = rootEmployeeSubordinates.Where(x => x.ManagerId == subordinate.Id).ToList();
            }

            return model;
        }
    }
}
