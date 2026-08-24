using Application.DTOs;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Department
{
    public class functionService        
    {
        public readonly ApplicationDBContext _context;

        public functionService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<functionDTO?> CreateFunction(functionDTO functionDTO)
        {
            if (functionDTO is null || string.IsNullOrWhiteSpace(functionDTO.name))
                throw new ArgumentException("Function name is required.");
            var normalizedName = functionDTO.name.Trim().ToLower();

            var exists = await _context.Function
                .AnyAsync(e => e.Name.ToLower().Trim() == normalizedName);

            if (exists)
                return null;

            var newFunction = new Domains.Entities.Function 
            {
                Id = Guid.NewGuid(),
                Name = functionDTO.name,
                CreatedDate = DateTime.UtcNow
            };

            try
            {
                _context.Function.Add(newFunction);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return null;
            }

            return new functionDTO
            {
                id = newFunction.Id,
                name = newFunction.Name
            };
        }

        public async Task<List<functionDTO>> GetAllFunctions()
        {
            var functions = await _context.Function.ToListAsync();
            var functionDTOs = new List<functionDTO>();
            foreach (var function in functions)
            {
                functionDTOs.Add(new functionDTO
                {
                    id = function.Id,
                    name = function.Name
                });
            }
            return functionDTOs;
        }

        public async Task<functionDTO?> GetFunctionById(Guid id)
        {
            var function = await _context.Function.FindAsync(id);
            if (function == null)
                return null;
            return new functionDTO
            {
                id = function.Id,
                name = function.Name
            };
        }

        public async Task<bool> UpdateFunction(Guid id, functionDTO functionDTO)
        {
            var function = await _context.Function.FindAsync(id);
            if (function == null)
                return false;
            function.Name = functionDTO.name;
            function.LastModifiedDate = DateTimeOffset.UtcNow;
            _context.Function.Update(function);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteFunction(Guid id)
        {
            var department = await _context.Department.FindAsync(id);
            if (department == null)
                return false;
            _context.Department.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
