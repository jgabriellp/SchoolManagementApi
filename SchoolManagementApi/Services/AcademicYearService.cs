using SchoolManagementApi.DTOs.AcademicYear;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class AcademicYearService : IAcademicYearService
{
    private readonly IAcademicYearRepository _repo;

    public AcademicYearService(IAcademicYearRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<AcademicYearResponse>> GetAllAsync()
    {
        var years = await _repo.GetAllAsync();
        return years.Select(MapToResponse).ToList();
    }

    public async Task<AcademicYearResponse> GetByIdAsync(string id)
    {
        var year = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Academic year not found.");
        return MapToResponse(year);
    }

    public async Task<AcademicYearResponse> CreateAsync(AcademicYearRequest request)
    {
        var year = new AcademicYear
        {
            Year = request.Year,
            TotalSchoolDays = request.TotalSchoolDays,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        await _repo.CreateAsync(year);
        return MapToResponse(year);
    }

    public async Task<AcademicYearResponse> UpdateAsync(string id, AcademicYearRequest request)
    {
        var year = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Academic year not found.");

        year.Year = request.Year;
        year.TotalSchoolDays = request.TotalSchoolDays;
        year.StartDate = request.StartDate;
        year.EndDate = request.EndDate;

        await _repo.UpdateAsync(year);
        return MapToResponse(year);
    }

    public async Task SetActiveAsync(string id)
    {
        var target = await _repo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Academic year not found.");

        // Deactivate current active year
        var current = await _repo.GetActiveAsync();
        if (current != null && current.Id != id)
        {
            current.IsActive = false;
            await _repo.UpdateAsync(current);
        }

        target.IsActive = true;
        await _repo.UpdateAsync(target);
    }

    private static AcademicYearResponse MapToResponse(AcademicYear y) => new()
    {
        Id = y.Id,
        Year = y.Year,
        TotalSchoolDays = y.TotalSchoolDays,
        StartDate = y.StartDate,
        EndDate = y.EndDate,
        IsActive = y.IsActive
    };
}
