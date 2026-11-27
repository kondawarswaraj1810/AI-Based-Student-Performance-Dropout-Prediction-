using System.ComponentModel.DataAnnotations;

namespace StudentPredictionSystem.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student name is required.")]
        [StringLength(80, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 80 characters.")]
        [Display(Name = "Student Full Name")]
        public string StudentName { get; set; } = "";

        [Display(Name = "Student ID / Roll No")]
        public string StudentId { get; set; } = "STU-" + new Random().Next(1000, 9999);

        [Display(Name = "Academic Department")]
        public string Department { get; set; } = "Computer Science & Engineering";

        [Display(Name = "Current Semester")]
        public string Semester { get; set; } = "Semester 4";

        [Required(ErrorMessage = "Attendance percentage is required.")]
        [Range(0, 100, ErrorMessage = "Attendance must be between 0% and 100%.")]
        [Display(Name = "Attendance Rate (%)")]
        public double Attendance { get; set; } = 85.0;

        [Required(ErrorMessage = "Marks are required.")]
        [Range(0, 100, ErrorMessage = "Marks must be between 0 and 100.")]
        [Display(Name = "Exam Score / Marks (%)")]
        public double Marks { get; set; } = 78.0;

        [Required(ErrorMessage = "Assignment score is required.")]
        [Range(0, 100, ErrorMessage = "Assignment score must be between 0 and 100.")]
        [Display(Name = "Assignment & Project Score (%)")]
        public double AssignmentScore { get; set; } = 82.0;

        [Range(0, 100, ErrorMessage = "Midterm score must be between 0 and 100.")]
        [Display(Name = "Midterm Assessment (%)")]
        public double MidtermScore { get; set; } = 75.0;

        [Range(0, 70, ErrorMessage = "Study hours must be between 0 and 70 hours per week.")]
        [Display(Name = "Weekly Self-Study (Hours)")]
        public double StudyHoursPerWeek { get; set; } = 14.0;

        [Range(0.0, 10.0, ErrorMessage = "Prior GPA must be between 0.0 and 10.0.")]
        [Display(Name = "Previous Cumulative GPA (10 pt scale)")]
        public double PreviousGpa { get; set; } = 8.0;

        [Range(0, 100, ErrorMessage = "Participation score must be between 0 and 100.")]
        [Display(Name = "Lab & Class Participation (%)")]
        public double ParticipationScore { get; set; } = 80.0;
    }
}
