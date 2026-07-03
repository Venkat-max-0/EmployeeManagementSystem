using EMS.Application.DTOs;
using EMS.Domain.Entities;
using EMS.Application.Interfaces;

namespace EMS.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;

    public DepartmentService(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();

        return departments.Select(d => new DepartmentDto
        {
            DepartmentId = d.DepartmentId,
            DepartmentCode = d.DepartmentCode,
            DepartmentName = d.DepartmentName,
            Description = d.Description ?? string.Empty
        });
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        if (department == null)
            return null;

        return new DepartmentDto
        {
            DepartmentId = department.DepartmentId,
            DepartmentCode = department.DepartmentCode,
            DepartmentName = department.DepartmentName,
            Description = department.Description ?? string.Empty
        };
    }

    public async Task<int> CreateAsync(CreateDepartmentDto dto)
    {
        var department = new Department
        {
            DepartmentCode = dto.DepartmentCode,
            DepartmentName = dto.DepartmentName,
            Description = dto.Description
        };

        return await _repository.CreateAsync(department);
    }
}