using System;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using StudentPredictionSystem.Models;
using StudentPredictionSystem.Services;

namespace StudentPredictionSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IStudentPredictionService _predictionService;

        public HomeController(IStudentPredictionService predictionService)
        {
            _predictionService = predictionService;
        }

        [HttpGet]
        public IActionResult Welcome()
        {
            var stats = _predictionService.GetClassStatistics();
            ViewBag.ClassStats = stats;
            return View();
        }

        [HttpGet]
        public IActionResult Index()
        {
            var defaultStudent = new Student
            {
                StudentName = "Aarav Sharma",
                StudentId = "STU-2024-101",
                Department = "Computer Science & Engineering",
                Semester = "Semester 6",
                Attendance = 88.0,
                Marks = 82.0,
                AssignmentScore = 85.0,
                MidtermScore = 79.0,
                StudyHoursPerWeek = 14.0,
                PreviousGpa = 8.4,
                ParticipationScore = 80.0
            };

            // Run initial prediction so the user gets a rich view immediately
            var initialResult = _predictionService.AnalyzeStudent(defaultStudent);

            // Backward compatibility for ViewBag properties
            ViewBag.Average = Math.Round(initialResult.CompositeScore, 2);
            ViewBag.Result = initialResult.PerformanceCategory;

            var viewModel = new DashboardViewModel
            {
                StudentInput = defaultStudent,
                Result = initialResult,
                RecentAssessments = _predictionService.GetRecentAssessments(),
                ClassStats = _predictionService.GetClassStatistics()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Student student)
        {
            if (!ModelState.IsValid)
            {
                var fallbackModel = new DashboardViewModel
                {
                    StudentInput = student,
                    Result = null,
                    RecentAssessments = _predictionService.GetRecentAssessments(),
                    ClassStats = _predictionService.GetClassStatistics()
                };
                return View(fallbackModel);
            }

            var result = _predictionService.AnalyzeStudent(student);
            _predictionService.SaveAssessment(student, result);

            // Backward compatibility for legacy tests/views
            ViewBag.Average = Math.Round(result.CompositeScore, 2);
            ViewBag.Result = result.PerformanceCategory;

            var viewModel = new DashboardViewModel
            {
                StudentInput = student,
                Result = result,
                RecentAssessments = _predictionService.GetRecentAssessments(),
                ClassStats = _predictionService.GetClassStatistics()
            };

            return View(viewModel);
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult QuickAnalyze([FromBody] Student student, [FromQuery] bool save = false)
        {
            if (student == null)
            {
                return BadRequest(new { success = false, message = "Invalid student data provided." });
            }

            var result = _predictionService.AnalyzeStudent(student);
            if (save)
            {
                _predictionService.SaveAssessment(student, result);
            }
            var stats = _predictionService.GetClassStatistics();

            return Json(new
            {
                success = true,
                result = result,
                classStats = stats
            });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult CreateStudent([FromBody] Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.StudentName))
            {
                return BadRequest(new { success = false, message = "Student name is required to create a new student record." });
            }

            student.StudentName = student.StudentName.Trim();
            if (string.IsNullOrWhiteSpace(student.StudentId))
            {
                student.StudentId = $"STU-{DateTime.Now:yyyy}-{new Random().Next(100, 999)}";
            }
            else
            {
                student.StudentId = student.StudentId.Trim();
            }

            var result = _predictionService.AnalyzeStudent(student);
            _predictionService.SaveAssessment(student, result);

            var stats = _predictionService.GetClassStatistics();
            var analytics = _predictionService.GetCohortAnalytics();
            var recent = _predictionService.GetRecentAssessments();
            var savedRecord = recent.FirstOrDefault();

            return Json(new
            {
                success = true,
                message = $"Created assessment record for {student.StudentName} ({student.StudentId}).",
                record = savedRecord,
                result = result,
                classStats = stats,
                analytics = analytics,
                recentAssessments = recent
            });
        }

        [HttpGet]
        public IActionResult Sample(string type)
        {
            var student = _predictionService.GetSampleProfile(type);
            var result = _predictionService.AnalyzeStudent(student);

            return Json(new
            {
                success = true,
                student = student,
                result = result
            });
        }

        [HttpGet]
        public IActionResult GradeCard(string? id, string? studentId)
        {
            StudentAssessmentRecord? record = null;
            if (!string.IsNullOrWhiteSpace(id))
            {
                record = _predictionService.GetAssessmentById(id);
            }
            if (record == null && !string.IsNullOrWhiteSpace(studentId))
            {
                record = _predictionService.GetAssessmentById(studentId);
            }
            if (record == null)
            {
                // Fallback to the latest record in history or standard archetype
                var latest = _predictionService.GetRecentAssessments().FirstOrDefault();
                if (latest != null)
                {
                    record = latest;
                }
                else
                {
                    var defaultStudent = new Student
                    {
                        StudentName = "Aarav Sharma",
                        StudentId = "STU-2024-101",
                        Department = "Computer Science & Engineering",
                        Semester = "Semester 6",
                        Attendance = 88.0,
                        Marks = 82.0,
                        AssignmentScore = 85.0,
                        MidtermScore = 79.0,
                        StudyHoursPerWeek = 14.0,
                        PreviousGpa = 8.4,
                        ParticipationScore = 80.0
                    };
                    var res = _predictionService.AnalyzeStudent(defaultStudent);
                    record = new StudentAssessmentRecord
                    {
                        Student = defaultStudent,
                        Result = res,
                        Timestamp = DateTime.Now
                    };
                }
            }

            return View(record);
        }

        [HttpGet]
        public IActionResult ExportCsv()
        {
            var records = _predictionService.GetRecentAssessments();
            var sb = new StringBuilder();
            sb.AppendLine("Student ID,Student Name,Department,Semester,Attendance (%),Exam Marks (%),Midterm (%),Assignment (%),Study Hours/Week,Prior GPA,Composite Index,Letter Grade,Projected GPA,Passing Prob (%),Risk Level,Exam Eligible,Assessed At");

            foreach (var r in records)
            {
                sb.AppendLine($"\"{r.Student.StudentId}\",\"{r.Student.StudentName}\",\"{r.Student.Department}\",\"{r.Student.Semester}\",{r.Student.Attendance},{r.Student.Marks},{r.Student.MidtermScore},{r.Student.AssignmentScore},{r.Student.StudyHoursPerWeek},{r.Student.PreviousGpa},{r.Result.CompositeScore},\"{r.Result.GradeLetter}\",{r.Result.ProjectedGpa4},{r.Result.PassingProbability}%,\"{r.Result.DropoutRisk}\",\"{r.Result.IsEligibleForExam}\",\"{r.Timestamp:yyyy-MM-dd HH:mm}\"");
            }

            byte[] buffer = Encoding.UTF8.GetBytes(sb.ToString());
            return File(buffer, "text/csv", $"Student_Performance_Roster_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        [HttpPost]
        public IActionResult ClearHistory()
        {
            _predictionService.ClearAssessments();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult SolveTargetGpa([FromBody] TargetGpaRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { success = false, message = "Invalid parameters." });
            }

            var solution = _predictionService.SolveTargetGpa(request);
            return Json(new { success = true, solution });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult GenerateStudyPlan([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest(new { success = false, message = "Invalid student details." });
            }

            var result = _predictionService.AnalyzeStudent(student);
            var plan = _predictionService.GenerateStudyPlan(student, result);

            return Json(new { success = true, plan, result });
        }

        [HttpGet]
        public IActionResult GetCohortAnalytics()
        {
            var analytics = _predictionService.GetCohortAnalytics();
            var stats = _predictionService.GetClassStatistics();

            return Json(new { success = true, analytics, stats });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public IActionResult BatchUploadCsv([FromBody] BatchUploadPayload payload)
        {
            if (payload == null || string.IsNullOrWhiteSpace(payload.CsvContent))
            {
                return BadRequest(new { success = false, message = "No CSV content provided." });
            }

            var batchResult = _predictionService.ProcessBatchCsv(payload.CsvContent);
            var stats = _predictionService.GetClassStatistics();

            return Json(new { success = true, batchResult, stats });
        }

        [HttpGet]
        public IActionResult Error()
        {
            return View();
        }
    }

    public class BatchUploadPayload
    {
        public string CsvContent { get; set; } = string.Empty;
    }
}
