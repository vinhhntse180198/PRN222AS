namespace Q2.Models;

public class SisScreenBag
{
    public IList<string> StudyTracks { get; set; } = new List<string>();
    public IList<Student> LearnerRows { get; set; } = new List<Student>();
    public string? TrackFilter { get; set; }
    public int? EmphasisStudentId { get; set; }
    public IList<Registration> EnrollmentTape { get; set; } = new List<Registration>();
    public int TapeRowCount { get; set; }
    public int TapeCreditSum { get; set; }
}
