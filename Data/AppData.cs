using StudentGradeManager.Models;

namespace StudentGradeManager.Data
{
    public static class AppData
    {
        /* A static list to hold student data, a PIN for authentication,
         * a security answer for PIN recovery, and a theme preference. */
        public static List<Student> Students { get; } = new List<Student>
{
    new Student { StudentId = "S001", Name = "Aayush Shrestha", Programme = "BSc Computing", Semester = 1 },
    new Student { StudentId = "S002", Name = "Prakriti Adhikari", Programme = "BSc Computing", Semester = 2 },
    new Student { StudentId = "S003", Name = "Sujan Tamang", Programme = "BSc Networking", Semester = 3 },
    new Student { StudentId = "S004", Name = "Anusha Gurung", Programme = "BSc Networking", Semester = 4 },
    new Student { StudentId = "S005", Name = "Bibek Thapa", Programme = "BSc Computing", Semester = 5 },
    new Student { StudentId = "S006", Name = "Shristi Maharjan", Programme = "BSc Computing", Semester = 6 }
};
        public static string Pin { get; set; } = "";
        public static string SecurityAnswer { get; set; } = "";
        public static bool IsDark { get; set; }
    }
}