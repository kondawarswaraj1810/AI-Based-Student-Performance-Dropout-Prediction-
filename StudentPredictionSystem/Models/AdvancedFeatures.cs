using System;
using System.Collections.Generic;

namespace StudentPredictionSystem.Models
{
    public class TargetGpaRequest
    {
        public double TargetGpa { get; set; } = 3.5; // Scale 0.0 - 4.0
        public double CurrentAttendance { get; set; } = 80.0;
        public double CurrentMidterm { get; set; } = 75.0;
        public double CurrentAssignment { get; set; } = 80.0;
        public double CurrentParticipation { get; set; } = 75.0;
    }

    public class TargetGpaResponse
    {
        public double TargetGpa { get; set; }
        public double RequiredCompositeScore { get; set; }
        public double RequiredExamMarks { get; set; }
        public double RecommendedStudyHoursPerWeek { get; set; }
        public string Feasibility { get; set; } = "Achievable"; // Feasible, Challenging, Extreme, Unrealistic
        public string Advice { get; set; } = string.Empty;
    }

    public class StudyPlanMilestone
    {
        public int WeekNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FocusArea { get; set; } = string.Empty;
        public int RecommendedHours { get; set; }
        public List<string> ActionItems { get; set; } = new();
        public string HighYieldTechnique { get; set; } = string.Empty;
    }

    public class StudentStudyPlan
    {
        public string StudentName { get; set; } = string.Empty;
        public string GradeLetter { get; set; } = string.Empty;
        public string PrimaryFocus { get; set; } = string.Empty;
        public int WeeklyRecommendedHours { get; set; }
        public List<StudyPlanMilestone> Milestones { get; set; } = new();
        public List<string> DiagnosticTips { get; set; } = new();
    }

    public class DepartmentMetric
    {
        public string Department { get; set; } = string.Empty;
        public int StudentCount { get; set; }
        public double AverageScore { get; set; }
        public double AverageAttendance { get; set; }
        public double PassRate { get; set; }
        public int AtRiskCount { get; set; }
        public int HonorCount { get; set; }
    }

    public class StudentTrendPoint
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public double CompositeScore { get; set; }
        public double PassingProbability { get; set; }
        public double Attendance { get; set; }
        public string GradeLetter { get; set; } = string.Empty;
    }

    public class CohortAnalytics
    {
        public List<DepartmentMetric> DepartmentBreakdown { get; set; } = new();
        public Dictionary<string, int> GradeDistribution { get; set; } = new();
        public Dictionary<string, int> RiskDistribution { get; set; } = new();
        public List<StudentTrendPoint> ScoreTrends { get; set; } = new();
        public double HighestScore { get; set; }
        public double LowestScore { get; set; }
    }

    public class BatchUploadResult
    {
        public int TotalProcessed { get; set; }
        public int SuccessfulCount { get; set; }
        public int HighRiskCount { get; set; }
        public int DebarredAttendanceCount { get; set; }
        public List<string> Errors { get; set; } = new();
        public List<StudentAssessmentRecord> AddedRecords { get; set; } = new();
    }
}
