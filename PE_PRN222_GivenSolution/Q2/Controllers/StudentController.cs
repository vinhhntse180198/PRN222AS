using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Q2.Data;
using Q2.Models;

namespace Q2.Controllers;

public class StudentController : Controller
{
    private readonly AppDbContext _sisDb;

    public StudentController(AppDbContext sisDb)
    {
        _sisDb = sisDb;
    }

    public async Task<IActionResult> List(string? major, int? selectedStudentId)
    {
        var bag = new SisScreenBag
        {
            StudyTracks = await LoadTrackLabelsAsync(),
            LearnerRows = await ResolveLearnerSliceAsync(major),
            TrackFilter = major,
            EmphasisStudentId = selectedStudentId,
        };

        if (selectedStudentId is { } key)
        {
            var tape = await PullEnrollmentTapeAsync(key);
            bag.EnrollmentTape = tape;
            bag.TapeRowCount = tape.Count;
            bag.TapeCreditSum = tape.Sum(x => x.Credits);
        }

        return View(bag);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var tracks = await LoadTrackLabelsAsync();
        return View(tracks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string studentName, string email, string major)
    {
        var row = new Student
        {
            StudentName = studentName ?? "",
            Email = email ?? "",
            Major = major ?? "",
        };
        _sisDb.Students.Add(row);
        await _sisDb.SaveChangesAsync();
        return RedirectToAction(nameof(List));
    }

    private Task<List<string>> LoadTrackLabelsAsync() =>
        _sisDb.Students
            .Select(z => z.Major)
            .Distinct()
            .OrderBy(z => z)
            .ToListAsync();

    private async Task<List<Student>> ResolveLearnerSliceAsync(string? major)
    {
        IQueryable<Student> beam = _sisDb.Students.AsNoTracking();
        if (!string.IsNullOrEmpty(major))
            beam = beam.Where(z => z.Major == major);
        return await beam.OrderBy(z => z.StudentId).ToListAsync();
    }

    private Task<List<Registration>> PullEnrollmentTapeAsync(int studentKey) =>
        _sisDb.Registrations
            .AsNoTracking()
            .Where(z => z.StudentId == studentKey)
            .OrderBy(z => z.RegId)
            .ToListAsync();
}
