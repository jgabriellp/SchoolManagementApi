using SchoolManagementApi.DTOs.Class;
using SchoolManagementApi.Models.Tenant;
using SchoolManagementApi.Repositories.Interfaces;
using SchoolManagementApi.Services.Interfaces;

namespace SchoolManagementApi.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepo;
    private readonly IUserRepository _userRepo;
    private readonly ISubjectRepository _subjectRepo;

    public ClassService(IClassRepository classRepo, IUserRepository userRepo, ISubjectRepository subjectRepo)
    {
        _classRepo = classRepo;
        _userRepo = userRepo;
        _subjectRepo = subjectRepo;
    }

    public async Task<List<ClassResponse>> GetAllAsync()
    {
        var classes = await _classRepo.GetAllAsync();
        var responses = await Task.WhenAll(classes.Select(BuildResponse));
        return responses.ToList();
    }

    public async Task<List<ClassResponse>> GetByAcademicYearAsync(string academicYearId)
    {
        var classes = await _classRepo.GetByAcademicYearAsync(academicYearId);
        var responses = await Task.WhenAll(classes.Select(BuildResponse));
        return responses.ToList();
    }

    public async Task<ClassResponse> GetByIdAsync(string id)
    {
        var cls = await _classRepo.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Class not found.");
        return await BuildResponse(cls);
    }

    public async Task<ClassResponse> CreateAsync(CreateClassRequest request)
    {
        var cls = new Class
        {
            Name = request.Name,
            Type = request.Type,
            AcademicYearId = request.AcademicYearId,
            GradeLevel = request.GradeLevel,
            Shift = request.Shift
        };

        await _classRepo.CreateAsync(cls);
        return await BuildResponse(cls);
    }

    public async Task<ClassResponse> AssignTeacherAsync(string classId, AssignTeacherRequest request)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        var existing = cls.TeacherAssignments.FirstOrDefault(
            ta => ta.TeacherId == request.TeacherId && ta.SubjectId == request.SubjectId);
        if (existing != null)
            throw new ArgumentException("This teacher is already assigned to this subject in this class.");

        cls.TeacherAssignments.Add(new TeacherAssignment
        {
            TeacherId = request.TeacherId,
            SubjectId = request.SubjectId
        });

        await _classRepo.UpdateAsync(cls);
        return await BuildResponse(cls);
    }

    public async Task<ClassResponse> RemoveTeacherAssignmentAsync(string classId, string teacherId, string subjectId)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        cls.TeacherAssignments.RemoveAll(ta => ta.TeacherId == teacherId && ta.SubjectId == subjectId);
        await _classRepo.UpdateAsync(cls);
        return await BuildResponse(cls);
    }

    public async Task<ClassResponse> EnrollStudentsAsync(string classId, EnrollStudentsRequest request)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        foreach (var studentId in request.StudentIds)
        {
            if (!cls.StudentIds.Contains(studentId))
                cls.StudentIds.Add(studentId);
        }

        await _classRepo.UpdateAsync(cls);
        return await BuildResponse(cls);
    }

    public async Task<ClassResponse> RemoveStudentAsync(string classId, string studentId)
    {
        var cls = await _classRepo.GetByIdAsync(classId)
            ?? throw new KeyNotFoundException("Class not found.");

        cls.StudentIds.Remove(studentId);
        await _classRepo.UpdateAsync(cls);
        return await BuildResponse(cls);
    }

    private async Task<ClassResponse> BuildResponse(Class cls)
    {
        var teacherIds = cls.TeacherAssignments.Select(ta => ta.TeacherId).Distinct().ToList();
        var subjectIds = cls.TeacherAssignments.Select(ta => ta.SubjectId).Distinct().ToList();

        var teachers = teacherIds.Any() ? await _userRepo.GetByIdsAsync(teacherIds) : new List<User>();
        var teacherDict = teachers.ToDictionary(t => t.Id, t => t.FullName);

        var subjects = new List<Subject>();
        foreach (var subjectId in subjectIds)
        {
            var subject = await _subjectRepo.GetByIdAsync(subjectId);
            if (subject != null) subjects.Add(subject);
        }
        var subjectDict = subjects.ToDictionary(s => s.Id, s => s.Name);

        var students = cls.StudentIds.Any() ? await _userRepo.GetByIdsAsync(cls.StudentIds) : new List<User>();

        return new ClassResponse
        {
            Id = cls.Id,
            Name = cls.Name,
            Type = cls.Type.ToString(),
            AcademicYearId = cls.AcademicYearId,
            GradeLevel = cls.GradeLevel,
            Shift = cls.Shift,
            TeacherAssignments = cls.TeacherAssignments.Select(ta => new TeacherAssignmentResponse
            {
                TeacherId = ta.TeacherId,
                TeacherName = teacherDict.GetValueOrDefault(ta.TeacherId, ""),
                SubjectId = ta.SubjectId,
                SubjectName = subjectDict.GetValueOrDefault(ta.SubjectId, "")
            }).ToList(),
            Students = students.Select(s => new StudentSummary
            {
                Id = s.Id,
                FullName = s.FullName,
                RegistrationNumber = s.RegistrationNumber
            }).ToList(),
            CreatedAt = cls.CreatedAt
        };
    }
}
