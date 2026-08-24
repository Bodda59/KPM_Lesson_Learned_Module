using Application.DTOs;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.Department
{
    public class departmentService
    {
        public readonly ApplicationDBContext _context;

        public departmentService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<departmentDTO?> CreateDepartment(departmentDTO departmentDTO)
        {
            if (departmentDTO is null || string.IsNullOrWhiteSpace(departmentDTO.name))
                throw new ArgumentException("Department name is required.");
            var normalizedName = departmentDTO.name.Trim().ToLower();

            var exists = await _context.Department
                .AnyAsync(e => e.Name.ToLower().Trim() == normalizedName);

            if (exists)
                return null;

            var newDepartment = new Domains.Entities.Department
            {
                Id = Guid.NewGuid(),
                Name = departmentDTO.name,
                CreatedDate = DateTime.UtcNow
            };

            try
            {
                _context.Department.Add(newDepartment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return null;
            }

            return new departmentDTO
            {
                id = newDepartment.Id,
                name = newDepartment.Name

            };
        }

        public async Task<List<departmentDTO>> GetAllDepartments()
        {
            var departments = await _context.Department.ToListAsync();
            var departmentDTOs = new List<departmentDTO>();
            foreach (var department in departments)
            {
                departmentDTOs.Add(new departmentDTO
                {
                    id = department.Id,
                    name = department.Name
                });
            }
            return departmentDTOs;
        }

        public async Task<departmentDTO?> GetDepartmentById(Guid id)
        {
            var department = await _context.Department.FindAsync(id);
            if (department == null)
                return null;
            return new departmentDTO
            {
                id = department.Id,
                name = department.Name
            };
        }

        public async Task<bool> UpdateDepartment(Guid id, departmentDTO departmentDTO)
        {
            var department = await _context.Department.FindAsync(id);
            if (department == null)
                return false;
            department.Name = departmentDTO.name;
            department.ModifiedDate = DateTimeOffset.UtcNow;
            _context.Department.Update(department);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteDepartment(Guid id)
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
