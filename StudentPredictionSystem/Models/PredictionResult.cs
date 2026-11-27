using System;
using System.Collections.Generic;

namespace StudentPredictionSystem.Models
{
    public class PredictionResult
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Semester { get; set; } = string.Empty;

        // Overall Weighted Composite Index (0 - 100)
        public double CompositeScore { get; set; }

        // Letter Grade: A+, A, B, C, D, F
        public string GradeLetter { get; set; } = "B";

        // Projected GPA on 4.0 and 10.0 scales
        public double ProjectedGpa4 { get; set; }
        public double ProjectedGpa10 { get; set; }

        // Performance Classification Tier
        public string PerformanceCategory { get; set; } = "Average Performance";

        // Probability of passing semester/course (0 - 100%)
        public double PassingProbability { get; set; }

        // Risk of failure or academic probation: "Low", "Moderate", "High", "Critical"
        public string DropoutRisk { get; set; } = "Low";

        // Visual badge theme color: "success", "info", "warning", "danger"
        public string RiskBadgeClass { get; set; } = "success";

        // Attendance Examination Eligibility
        public bool IsEligibleForExam { get; set; } = true;
        public string EligibilityNotice { get; set; } = "Eligible for final examinations (Attendance >= 75%).";

        // Dimension Scores (0-100)
        public double AcademicScore { get; set; }
        public double PracticalScore { get; set; }
        public double ConsistencyScore { get; set; }
        public double EffortScore { get; set; }

        // Qualitative Diagnostic Insights
        public List<string> KeyStrengths { get; set; } = new();
        public List<string> CriticalBottlenecks { get; set; } = new();
        public List<string> RecommendedActions { get; set; } = new();

        // Evaluation Timestamp
        public DateTime AssessedAt { get; set; } = DateTime.Now;
    }

    public class StudentAssessmentRecord
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public Student Student { get; set; } = new();
        public PredictionResult Result { get; set; } = new();
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class ClassStatistics
    {
        public int TotalAssessed { get; set; }
        public double AverageScore { get; set; }
        public double PassRate { get; set; }
        public int AtRiskCount { get; set; }
        public int HonorRollCount { get; set; }
        public double AverageAttendance { get; set; }
    }

    public class DashboardViewModel
    {
        public Student StudentInput { get; set; } = new();
        public PredictionResult? Result { get; set; }
        public List<StudentAssessmentRecord> RecentAssessments { get; set; } = new();
        public ClassStatistics ClassStats { get; set; } = new();
    }
}
