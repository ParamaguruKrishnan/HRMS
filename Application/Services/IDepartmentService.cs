using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FirstProjectAPI.Application.Models;

namespace FirstProjectAPI.Application.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<VMDepartmentResponse>> GetAllAsync();
        Task<VMDepartmentResponse?> GetByIdAsync(Guid id);
        Task<VMDepartmentResponse> CreateAsync(VMDepartmentCreate vm);
        Task<bool> UpdateAsync(VMDepartmentUpdate vm);
        Task<bool> DeleteAsync(Guid id);
    }
}
