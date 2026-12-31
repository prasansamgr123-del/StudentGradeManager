using StudentGradeManager.Models;

namespace StudentGradeManager.Data
{
    public static class AppData
    {
        /* A static list to hold student data, a PIN for authentication,
         * a security answer for PIN recovery, and a theme preference. */
        public static List<Student> Students { get; } = new List<Student>();
        public static string Pin { get; set; } = "";
        public static string SecurityAnswer { get; set; } = "";
        public static bool IsDark { get; set; }
    }
}