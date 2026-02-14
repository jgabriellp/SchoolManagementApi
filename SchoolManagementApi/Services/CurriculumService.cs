using SchoolManagementApi.DTOs.Curriculum;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class CurriculumService : ICurriculumService
{
    private readonly ICurriculumAreaRepository _areaRepo;
    private readonly ISubjectRepository _subjectRepo;

    public CurriculumService(ICurriculumAreaRepository areaRepo, ISubjectRepository subjectRepo)
    {
        _areaRepo = areaRepo;
        _subjectRepo = subjectRepo;
    }

    public async Task<List<CurriculumAreaResponse>> GetAllAreasAsync()
    {
        var areas = await _areaRepo.GetAllAsync();
        return areas.Select(a => new CurriculumAreaResponse
        {
            Id = a.Id, Name = a.Name, DisplayOrder = a.DisplayOrder, IsActive = a.IsActive
        }).ToList();
    }

    public async Task<CurriculumAreaResponse> CreateAreaAsync(CurriculumAreaRequest request)
    {
        var area = new CurriculumArea { Name = request.Name, DisplayOrder = request.DisplayOrder };
        await _areaRepo.CreateAsync(area);
        return new CurriculumAreaResponse
        {
            Id = area.Id, Name = area.Name, DisplayOrder = area.DisplayOrder, IsActive = area.IsActive
        };
    }

    public async Task<CurriculumAreaResponse> UpdateAreaAsync(string id, CurriculumAreaRequest request)
    {
        var area = await _areaRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Curriculum area not found.");

        area.Name = request.Name;
        area.DisplayOrder = request.DisplayOrder;
        await _areaRepo.UpdateAsync(area);

        return new CurriculumAreaResponse
        {
            Id = area.Id, Name = area.Name, DisplayOrder = area.DisplayOrder, IsActive = area.IsActive
        };
    }

    public async Task<List<SubjectResponse>> GetAllSubjectsAsync()
    {
        var subjects = await _subjectRepo.GetAllAsync();
        var areas = await _areaRepo.GetAllAsync();
        var areaDict = areas.ToDictionary(a => a.Id, a => a.Name);

        return subjects.Select(s => MapSubjectResponse(s, areaDict)).ToList();
    }

    public async Task<List<SubjectResponse>> GetSubjectsByAreaAsync(string curriculumAreaId)
    {
        var subjects = await _subjectRepo.GetByCurriculumAreaIdAsync(curriculumAreaId);
        var area = await _areaRepo.GetByIdAsync(curriculumAreaId);
        var areaDict = area != null
            ? new Dictionary<string, string> { { area.Id, area.Name } }
            : new Dictionary<string, string>();

        return subjects.Select(s => MapSubjectResponse(s, areaDict)).ToList();
    }

    public async Task<SubjectResponse> CreateSubjectAsync(SubjectRequest request)
    {
        var area = await _areaRepo.GetByIdAsync(request.CurriculumAreaId)
            ?? throw new KeyNotFoundException("Curriculum area not found.");

        var subject = new Subject
        {
            Name = request.Name,
            CurriculumAreaId = request.CurriculumAreaId,
            AnnualWorkloadHours = request.AnnualWorkloadHours,
            DisplayOrder = request.DisplayOrder
        };

        await _subjectRepo.CreateAsync(subject);

        return new SubjectResponse
        {
            Id = subject.Id,
            Name = subject.Name,
            CurriculumAreaId = subject.CurriculumAreaId,
            CurriculumAreaName = area.Name,
            AnnualWorkloadHours = subject.AnnualWorkloadHours,
            DisplayOrder = subject.DisplayOrder,
            IsActive = subject.IsActive
        };
    }

    public async Task<SubjectResponse> UpdateSubjectAsync(string id, SubjectRequest request)
    {
        var subject = await _subjectRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Subject not found.");

        var area = await _areaRepo.GetByIdAsync(request.CurriculumAreaId)
            ?? throw new KeyNotFoundException("Curriculum area not found.");

        subject.Name = request.Name;
        subject.CurriculumAreaId = request.CurriculumAreaId;
        subject.AnnualWorkloadHours = request.AnnualWorkloadHours;
        subject.DisplayOrder = request.DisplayOrder;

        await _subjectRepo.UpdateAsync(subject);

        return new SubjectResponse
        {
            Id = subject.Id,
            Name = subject.Name,
            CurriculumAreaId = subject.CurriculumAreaId,
            CurriculumAreaName = area.Name,
            AnnualWorkloadHours = subject.AnnualWorkloadHours,
            DisplayOrder = subject.DisplayOrder,
            IsActive = subject.IsActive
        };
    }

    private static SubjectResponse MapSubjectResponse(Subject s, Dictionary<string, string> areaDict) => new()
    {
        Id = s.Id,
        Name = s.Name,
        CurriculumAreaId = s.CurriculumAreaId,
        CurriculumAreaName = areaDict.GetValueOrDefault(s.CurriculumAreaId, ""),
        AnnualWorkloadHours = s.AnnualWorkloadHours,
        DisplayOrder = s.DisplayOrder,
        IsActive = s.IsActive
    };
}
