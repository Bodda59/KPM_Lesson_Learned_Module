using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.DepartmentFunction
{
    public class departmentFunctionService
    {
        public readonly ApplicationDBContext _context;

        public departmentFunctionService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<departmentFunctionDTO?> CreateDepartmentFunction(departmentFunctionDTO dto)
        {
            if (dto is null)
                throw new ArgumentException("Invalid data.");

            var functionExists = await _context.Function.AnyAsync(f => f.Id == dto.functionID);
            var departmentExists = await _context.Department.AnyAsync(d => d.Id == dto.departmentID);

            if (!functionExists || !departmentExists)
                return null;

            var exists = await _context.DepartmentFunction
                .AnyAsync(x => x.FunctionId == dto.functionID && x.DepartmentId == dto.departmentID);

            if (exists)
                return null;

            var newDepartmentFunction = new Domains.Entities.DepartmentFunction
            {
                FunctionId = dto.functionID,
                DepartmentId = dto.departmentID
            };

            _context.DepartmentFunction.Add(newDepartmentFunction);
            await _context.SaveChangesAsync();

            return new departmentFunctionDTO
            {
                functionID = newDepartmentFunction.FunctionId,
                departmentID = newDepartmentFunction.DepartmentId
            };
        }

        public async Task<List<departmentFunctionDTO>> GetAllDepartmentFunctions()
        {
            return await _context.DepartmentFunction
                .Select(x => new departmentFunctionDTO
                {
                    functionID = x.FunctionId,
                    departmentID = x.DepartmentId
                })
                .ToListAsync();
        }

        public async Task<departmentFunctionDTO?> GetDepartmentFunction(Guid functionId, Guid departmentId)
        {
            var entity = await _context.DepartmentFunction
                .FirstOrDefaultAsync(x => x.FunctionId == functionId && x.DepartmentId == departmentId);

            if (entity == null)
                return null;

            return new departmentFunctionDTO
            {
                functionID = entity.FunctionId,
                departmentID = entity.DepartmentId
            };
        }

        public async Task<bool> DeleteDepartmentFunction(Guid functionId, Guid departmentId)
        {
            var entity = await _context.DepartmentFunction
                .FirstOrDefaultAsync(x => x.FunctionId == functionId && x.DepartmentId == departmentId);

            if (entity == null)
                return false;

            _context.DepartmentFunction.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}