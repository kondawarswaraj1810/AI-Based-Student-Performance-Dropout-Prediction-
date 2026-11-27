using System.Collections.Generic;
using StudentPredictionSystem.Models;

namespace StudentPredictionSystem.Services
{
    public interface IStudentPredictionService
    {
        PredictionResult AnalyzeStudent(Student student);
        void SaveAssessment(Student student, PredictionResult result);
        List<StudentAssessmentRecord> GetRecentAssessments();
        ClassStatistics GetClassStatistics();
        void ClearAssessments();
        Student GetSampleProfile(string profileType);
        StudentAssessmentRecord? GetAssessmentById(string id);
        TargetGpaResponse SolveTargetGpa(TargetGpaRequest request);
        StudentStudyPlan GenerateStudyPlan(Student student, PredictionResult result);
        CohortAnalytics GetCohortAnalytics();
        BatchUploadResult ProcessBatchCsv(string csvContent);
    }
}
