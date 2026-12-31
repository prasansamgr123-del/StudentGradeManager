using StudentGradeManager.Data;
using StudentGradeManager.Models;

namespace StudentGradeManager.Components.Pages
{
    public partial class Students
    {
        private const int PageSize = 5;

        private string studentId = "";
        private string name = "";
        private string programme = "";
        private int semester = 1;
        private string searchText = "";
        private string message = "";
        private int currentPage = 1;

        private Student? selected;          // student being edited
        private Student? studentToDelete;   // waiting for a second click

        private void Save()
        {
            if (studentId.Trim() == "" || name.Trim() == "" || programme.Trim() == "")
            {
                message = "Please fill in ID, name and programme.";
                return;
            }
            if (semester < 1 || semester > 8)
            {
                message = "Semester must be between 1 and 8.";
                return;
            }
            foreach (Student s in AppData.Students)
            {
                if (s != selected && s.StudentId == studentId.Trim())
                {
                    message = "That student ID already exists.";
                    return;
                }
            }

            Student student = selected ?? new Student();
            student.StudentId = studentId.Trim();
            student.Name = name.Trim();
            student.Programme = programme.Trim();
            student.Semester = semester;

            if (selected == null)
            {
                AppData.Students.Add(student);
            }
            Clear();
        }

        private void Edit(Student student)
        {
            selected = student;
            studentId = student.StudentId;
            name = student.Name;
            programme = student.Programme;
            semester = student.Semester;
            message = "";
        }

        private void Clear()
        {
            selected = null;
            studentId = "";
            name = "";
            programme = "";
            semester = 1;
            message = "";
        }

        private void ToggleActive(Student student)
        {
            student.IsActive = !student.IsActive;
        }

        private void Delete(Student student)
        {
            if (studentToDelete != student)
            {
                studentToDelete = student;
                return;
            }
            AppData.Students.Remove(student);
            studentToDelete = null;
            if (selected == student)
            {
                Clear();
            }
        }

        private List<Student> GetFilteredStudents()
        {
            List<Student> result = new List<Student>();
            foreach (Student s in AppData.Students)
            {
                if (s.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.StudentId.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(s);
                }
            }
            return result;
        }

        private int GetPageCount()
        {
            int count = GetFilteredStudents().Count;
            return Math.Max(1, (count + PageSize - 1) / PageSize);
        }

        private List<Student> GetPageStudents()
        {
            List<Student> filtered = GetFilteredStudents();
            // Stay in range after a search or delete reduces the pages.
            currentPage = Math.Min(currentPage, GetPageCount());

            int start = (currentPage - 1) * PageSize;
            int count = Math.Min(PageSize, filtered.Count - start);
            return filtered.GetRange(start, count);
        }

        private void PreviousPage()
        {
            if (currentPage > 1) currentPage--;
        }

        private void NextPage()
        {
            if (currentPage < GetPageCount()) currentPage++;
        }
    }
}