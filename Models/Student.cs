namespace StudentGradeManager.Models
{
    public class Student
    {
        public string StudentId { get; set; } = "";
        public string Name { get; set; } = "";
        public string Programme { get; set; } = "";
        public int Semester { get; set; } = 1;
        public bool IsActive { get; set; } = true;
    }
}
