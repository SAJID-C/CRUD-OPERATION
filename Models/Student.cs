using System;
using System.Collections.Generic;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Gender { get; set; } = "";
        public DateTime DOB { get; set; }
        public string Class { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";

        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
