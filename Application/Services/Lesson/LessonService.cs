using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.DTOs;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Application.Services.Lesson
{
    public class LessonService
    {
        public readonly ApplicationDBContext _context;

        public LessonService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<LessonDTO?> CreateLesson(LessonDTO dto)
        {
            if (dto is null || string.IsNullOrWhiteSpace(dto.title))
                throw new ArgumentException("Lesson title is required.");

            var departmentExists = await _context.Department.AnyAsync(d => d.Id == dto.departmentId);
            var functionExists = await _context.Function.AnyAsync(f => f.Id == dto.functionId);
            var industryExists = await _context.Industry.AnyAsync(i => i.Id == dto.industryId);

            if (!departmentExists || !functionExists || !industryExists)
                return null;

            var newLesson = new Domain.Entities.Lesson
            {
                Id = Guid.NewGuid(),
                Title = dto.title,
                ProjectName = dto.projectName,
                DepartmentId = dto.departmentId,
                FunctionId = dto.functionId,
                industryId = dto.industryId,
                ValueProposition = dto.valueProposition,
                Description = dto.description,
                ImageUrl = dto.imageUrl,
                PersonToContact = dto.personToContact
            };

            _context.Lesson.Add(newLesson);
            await _context.SaveChangesAsync();

            return new LessonDTO
            {
                id = newLesson.Id,
                title = newLesson.Title,
                projectName = newLesson.ProjectName,
                departmentId = newLesson.DepartmentId,
                functionId = newLesson.FunctionId,
                industryId = newLesson.industryId,
                valueProposition = newLesson.ValueProposition,
                description = newLesson.Description,
                imageUrl = newLesson.ImageUrl,
                personToContact = newLesson.PersonToContact
            };
        }

        public async Task<List<LessonDTO>> GetAllLessons()
        {
            return await _context.Lesson
                .Select(x => new LessonDTO
                {
                    id = x.Id,
                    title = x.Title,
                    projectName = x.ProjectName,
                    departmentId = x.DepartmentId,
                    functionId = x.FunctionId,
                    industryId = x.industryId,
                    valueProposition = x.ValueProposition,
                    description = x.Description,
                    imageUrl = x.ImageUrl,
                    personToContact = x.PersonToContact
                })
                .ToListAsync();
        }

        public async Task<LessonDTO?> GetLessonById(Guid id)
        {
            var lesson = await _context.Lesson.FindAsync(id);
            if (lesson == null)
                return null;

            return new LessonDTO
            {
                id = lesson.Id,
                title = lesson.Title,
                projectName = lesson.ProjectName,
                departmentId = lesson.DepartmentId,
                functionId = lesson.FunctionId,
                industryId = lesson.industryId,
                valueProposition = lesson.ValueProposition,
                description = lesson.Description,
                imageUrl = lesson.ImageUrl,
                personToContact = lesson.PersonToContact
            };
        }

        public async Task<bool> UpdateLesson(LessonDTO dto)
        {
            var lesson = await _context.Lesson.FindAsync(dto.id);
            if (lesson == null)
                return false;

            lesson.Title = dto.title;
            lesson.ProjectName = dto.projectName;
            lesson.DepartmentId = dto.departmentId;
            lesson.FunctionId = dto.functionId;
            lesson.industryId = dto.industryId;
            lesson.ValueProposition = dto.valueProposition;
            lesson.Description = dto.description;
            lesson.ImageUrl = dto.imageUrl;
            lesson.PersonToContact = dto.personToContact;

            _context.Lesson.Update(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteLesson(Guid id)
        {
            var lesson = await _context.Lesson.FindAsync(id);
            if (lesson == null)
                return false;

            _context.Lesson.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}