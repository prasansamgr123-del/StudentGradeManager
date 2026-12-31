using System;
using System.Collections.Generic;
using System.Text;

namespace StudentGradeManager.Models
{
    public class Student
    {
        public string StudentId { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Programme { get; set; } = "";
        public int Semester { get; set; } = 1;
        public string? ProfilePicturePath { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
