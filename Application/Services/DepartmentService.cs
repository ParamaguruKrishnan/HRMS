using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FirstProjectAPI.Domain.Entities;
using FirstProjectAPI.Infrastructure.Data;
using FirstProjectAPI.Application.Models;

namespace FirstProjectAPI.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VMDepartmentResponse>> GetAllAsync()
        {
            return await _context.Departments
                .Select(d => new VMDepartmentResponse
                {
                    Id = d.Id,
                    Name = d.Name,
                    Code = d.Code,
                    Description = d.Description,
                    IsActive = d.IsActive
                })
                .ToListAsync();
        }

        public async Task<VMDepartmentResponse?> GetByIdAsync(Guid id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return null;

            return new VMDepartmentResponse
            {
                Id = dept.Id,
                Name = dept.Name,
                Code = dept.Code,
                Description = dept.Description,
                IsActive = dept.IsActive
            };
        }

        public async Task<VMDepartmentResponse> CreateAsync(VMDepartmentCreate vm)
        {
            var dept = new Department
            {
                Name = vm.Name,
                Code = vm.Code,
                Description = vm.Description,
                IsActive = vm.IsActive
            };

            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();

            return new VMDepartmentResponse
            {
                Id = dept.Id,
                Name = dept.Name,
                Code = dept.Code,
                Description = dept.Description,
                IsActive = dept.IsActive
            };
        }

        public async Task<bool> UpdateAsync(VMDepartmentUpdate vm)
        {
            var dept = await _context.Departments.FindAsync(vm.Id);
            if (dept == null) return false;

            dept.Name = vm.Name;
            dept.Code = vm.Code;
            dept.Description = vm.Description;
            dept.IsActive = vm.IsActive;

            _context.Departments.Update(dept);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var dept = await _context.Departments.FindAsync(id);
            if (dept == null) return false;

            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
