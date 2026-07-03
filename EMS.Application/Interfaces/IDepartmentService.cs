using EMS.Application.DTOs;

namespace EMS.Application.Interfaces;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentDto>> GetAllAsync();
    Task<DepartmentDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateDepartmentDto dto);
}