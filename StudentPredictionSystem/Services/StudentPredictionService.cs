using System;
using System.Collections.Generic;
using System.Linq;
using StudentPredictionSystem.Models;

namespace StudentPredictionSystem.Services
{
    public class StudentPredictionService : IStudentPredictionService
    {
        private static readonly List<StudentAssessmentRecord> _records = new();
        private static readonly object _lock = new();

        static StudentPredictionService()
        {
            // Seed with realistic demo records so the dashboard is immediately interactive
            SeedInitialData();
        }

        private static void SeedInitialData()
        {
            var initialStudents = new List<Student>
            {
                new Student
                {
                    StudentName = "Aarav Sharma",
                    StudentId = "STU-2024-101",
                    Department = "Computer Science & Engineering",
                    Semester = "Semester 6",
                    Attendance = 94.0,
                    Marks = 89.0,
                    AssignmentScore = 92.0,
                    MidtermScore = 87.0,
                    StudyHoursPerWeek = 18.0,
                    PreviousGpa = 9.1,
                    ParticipationScore = 90.0
                },
                new Student
                {
                    StudentName = "Elena Rostova",
                    StudentId = "STU-2024-102",
                    Department = "Data Science & AI",
                    Semester = "Semester 4",
                    Attendance = 78.5,
                    Marks = 68.0,
                    AssignmentScore = 74.0,
                    MidtermScore = 65.0,
                    StudyHoursPerWeek = 10.0,
                    PreviousGpa = 7.2,
                    ParticipationScore = 70.0
                },
                new Student
                {
                    StudentName = "Marcus Vance",
                    StudentId = "STU-2024-103",
                    Department = "Electrical Engineering",
                    Semester = "Semester 4",
                    Attendance = 64.0,
                    Marks = 48.0,
                    AssignmentScore = 52.0,
                    MidtermScore = 45.0,
                    StudyHoursPerWeek = 6.0,
                    PreviousGpa = 5.8,
                    ParticipationScore = 55.0
                },
                new Student
                {
                    StudentName = "Sophia Lin",
                    StudentId = "STU-2024-104",
                    Department = "Information Technology",
                    Semester = "Semester 6",
                    Attendance = 91.0,
                    Marks = 84.0,
                    AssignmentScore = 88.0,
                    MidtermScore = 82.0,
                    StudyHoursPerWeek = 15.0,
                    PreviousGpa = 8.6,
                    ParticipationScore = 85.0
                }
            };

            var svc = new StudentPredictionService();
            foreach (var stu in initialStudents)
            {
                var result = svc.CalculateMetrics(stu);
                _records.Add(new StudentAssessmentRecord
                {
                    Student = stu,
                    Result = result,
                    Timestamp = DateTime.Now.AddHours(-new Random().Next(1, 48))
                });
            }
        }

        public PredictionResult AnalyzeStudent(Student student)
        {
            return CalculateMetrics(student);
        }

        public void SaveAssessment(Student student, PredictionResult result)
        {
            lock (_lock)
            {
                // Remove existing if student ID or name already matches
                _records.RemoveAll(r => r.Student.StudentId == student.StudentId || 
                                       (string.Equals(r.Student.StudentName, student.StudentName, StringComparison.OrdinalIgnoreCase) && 
                                        r.Student.Department == student.Department));

                _records.Insert(0, new StudentAssessmentRecord
                {
                    Student = student,
                    Result = result,
                    Timestamp = DateTime.Now
                });

                // Keep up to 50 recent records
                if (_records.Count > 50)
                {
                    _records.RemoveAt(_records.Count - 1);
                }
            }
        }

        public List<StudentAssessmentRecord> GetRecentAssessments()
        {
            lock (_lock)
            {
                return _records.OrderByDescending(r => r.Timestamp).ToList();
            }
        }

        public StudentAssessmentRecord? GetAssessmentById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            lock (_lock)
            {
                return _records.FirstOrDefault(r => 
                    string.Equals(r.Id, id, StringComparison.OrdinalIgnoreCase) || 
                    string.Equals(r.Student.StudentId, id, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(r.Student.StudentName, id, StringComparison.OrdinalIgnoreCase));
            }
        }

        public ClassStatistics GetClassStatistics()
        {
            lock (_lock)
            {
                if (!_records.Any())
                {
                    return new ClassStatistics();
                }

                int total = _records.Count;
                double avgScore = Math.Round(_records.Average(r => r.Result.CompositeScore), 1);
                double passRate = Math.Round((double)_records.Count(r => r.Result.CompositeScore >= 50) / total * 100, 1);
                int atRisk = _records.Count(r => r.Result.DropoutRisk == "High" || r.Result.DropoutRisk == "Critical");
                int honor = _records.Count(r => r.Result.CompositeScore >= 80);
                double avgAttendance = Math.Round(_records.Average(r => r.Student.Attendance), 1);

                return new ClassStatistics
                {
                    TotalAssessed = total,
                    AverageScore = avgScore,
                    PassRate = passRate,
                    AtRiskCount = atRisk,
                    HonorRollCount = honor,
                    AverageAttendance = avgAttendance
                };
            }
        }

        public void ClearAssessments()
        {
            lock (_lock)
            {
                _records.Clear();
            }
        }

        public Student GetSampleProfile(string profileType)
        {
            switch (profileType?.ToLowerInvariant())
            {
                case "high-achiever":
                    return new Student
                    {
                        StudentName = "Aria Montgomery",
                        StudentId = "STU-HONOR-" + new Random().Next(100, 999),
                        Department = "Computer Science & AI",
                        Semester = "Semester 6",
                        Attendance = 96.5,
                        Marks = 94.0,
                        MidtermScore = 91.0,
                        AssignmentScore = 95.0,
                        StudyHoursPerWeek = 22.0,
                        PreviousGpa = 9.4,
                        ParticipationScore = 92.0
                    };
                case "at-risk":
                    return new Student
                    {
                        StudentName = "Daniel Miller",
                        StudentId = "STU-RISK-" + new Random().Next(100, 999),
                        Department = "Mechanical Engineering",
                        Semester = "Semester 3",
                        Attendance = 62.0,
                        Marks = 43.0,
                        MidtermScore = 41.0,
                        AssignmentScore = 48.0,
                        StudyHoursPerWeek = 4.0,
                        PreviousGpa = 5.1,
                        ParticipationScore = 45.0
                    };
                case "attendance-warning":
                    return new Student
                    {
                        StudentName = "Kenji Takahashi",
                        StudentId = "STU-ATT-" + new Random().Next(100, 999),
                        Department = "Data Science",
                        Semester = "Semester 5",
                        Attendance = 68.0, // Below 75% threshold
                        Marks = 79.0,
                        MidtermScore = 80.0,
                        AssignmentScore = 84.0,
                        StudyHoursPerWeek = 14.0,
                        PreviousGpa = 7.8,
                        ParticipationScore = 75.0
                    };
                case "average-striver":
                default:
                    return new Student
                    {
                        StudentName = "Priya Nambiar",
                        StudentId = "STU-AVG-" + new Random().Next(100, 999),
                        Department = "Electronics & Communication",
                        Semester = "Semester 4",
                        Attendance = 82.0,
                        Marks = 68.0,
                        MidtermScore = 71.0,
                        AssignmentScore = 75.0,
                        StudyHoursPerWeek = 11.0,
                        PreviousGpa = 7.0,
                        ParticipationScore = 74.0
                    };
            }
        }

        private PredictionResult CalculateMetrics(Student student)
        {
            var result = new PredictionResult
            {
                StudentName = student.StudentName,
                StudentId = student.StudentId,
                Department = student.Department,
                Semester = student.Semester,
                AssessedAt = DateTime.Now
            };

            // 1. Normalized Dimension Scores
            // Academic: Final marks (60%) + Midterm (40%)
            double academic = (student.Marks * 0.6) + (student.MidtermScore * 0.4);
            // Practical: Assignments
            double practical = student.AssignmentScore;
            // Consistency: Attendance
            double consistency = student.Attendance;
            // Effort: Study hours (normalized to 100 with 25h/week as full mark) + Participation
            double studyScore = Math.Min(100.0, (student.StudyHoursPerWeek / 20.0) * 100.0);
            double effort = (studyScore * 0.6) + (student.ParticipationScore * 0.4);

            result.AcademicScore = Math.Round(academic, 1);
            result.PracticalScore = Math.Round(practical, 1);
            result.ConsistencyScore = Math.Round(consistency, 1);
            result.EffortScore = Math.Round(effort, 1);

            // 2. Weighted Composite Index
            // Academic 35%, Practical 25%, Consistency 20%, Effort 20%
            double composite = (academic * 0.35) + (practical * 0.25) + (consistency * 0.20) + (effort * 0.20);
            result.CompositeScore = Math.Round(composite, 1);

            // 3. Grade & GPA Calculation
            if (composite >= 90)
            {
                result.GradeLetter = "A+";
                result.ProjectedGpa4 = 4.0;
                result.ProjectedGpa10 = 9.5;
            }
            else if (composite >= 80)
            {
                result.GradeLetter = "A";
                result.ProjectedGpa4 = 3.75;
                result.ProjectedGpa10 = 8.7;
            }
            else if (composite >= 70)
            {
                result.GradeLetter = "B";
                result.ProjectedGpa4 = 3.25;
                result.ProjectedGpa10 = 7.6;
            }
            else if (composite >= 60)
            {
                result.GradeLetter = "C";
                result.ProjectedGpa4 = 2.65;
                result.ProjectedGpa10 = 6.5;
            }
            else if (composite >= 50)
            {
                result.GradeLetter = "D";
                result.ProjectedGpa4 = 2.0;
                result.ProjectedGpa10 = 5.4;
            }
            else
            {
                result.GradeLetter = "F";
                result.ProjectedGpa4 = 1.0;
                result.ProjectedGpa10 = 4.0;
            }

            // Adjust GPA proportionally based on composite within bracket
            result.ProjectedGpa4 = Math.Round(Math.Clamp((composite / 100.0) * 4.0, 0.0, 4.0), 2);
            result.ProjectedGpa10 = Math.Round(Math.Clamp((composite / 10.0), 0.0, 10.0), 1);

            // 4. Performance Category & Risk
            if (composite >= 85)
            {
                result.PerformanceCategory = "Distinction & Honor Roll";
                result.DropoutRisk = "Low";
                result.RiskBadgeClass = "success";
            }
            else if (composite >= 70)
            {
                result.PerformanceCategory = "Good Academic Standing";
                result.DropoutRisk = "Low";
                result.RiskBadgeClass = "success";
            }
            else if (composite >= 55)
            {
                result.PerformanceCategory = "Satisfactory / Average";
                result.DropoutRisk = "Moderate";
                result.RiskBadgeClass = "warning";
            }
            else if (composite >= 45)
            {
                result.PerformanceCategory = "Needs Academic Support";
                result.DropoutRisk = "High";
                result.RiskBadgeClass = "warning";
            }
            else
            {
                result.PerformanceCategory = "Critical Intervention Required";
                result.DropoutRisk = "Critical";
                result.RiskBadgeClass = "danger";
            }

            // 5. Passing Probability
            // Logistic curve centered at 50%
            double z = (composite - 50.0) / 12.0;
            double sigmoid = 1.0 / (1.0 + Math.Exp(-z));
            double passProb = sigmoid * 100.0;

            // Penalty if attendance is critically low
            if (student.Attendance < 75.0)
            {
                passProb *= 0.85; // 15% reduction due to exam debarment risk
            }
            result.PassingProbability = Math.Round(Math.Clamp(passProb, 5.0, 99.4), 1);

            // 6. Attendance Eligibility Check
            if (student.Attendance >= 75.0)
            {
                result.IsEligibleForExam = true;
                result.EligibilityNotice = "Eligible for semester examinations (Attendance fulfills standard ≥75% threshold).";
            }
            else
            {
                result.IsEligibleForExam = false;
                result.EligibilityNotice = $"CRITICAL ATTENDANCE ALERT: Current attendance ({student.Attendance}%) is below the mandatory 75% threshold. Dean/HOD condonation or remedial attendance required.";
                if (result.DropoutRisk != "Critical")
                {
                    result.DropoutRisk = "High";
                    result.RiskBadgeClass = "warning";
                }
            }

            // 7. Qualitative Strengths
            var strengths = new List<string>();
            if (student.Attendance >= 90) strengths.Add("Exemplary classroom attendance consistency (>90%)");
            if (student.Marks >= 80) strengths.Add("Demonstrates deep conceptual mastery in formal examinations");
            if (student.AssignmentScore >= 85) strengths.Add("High assignment diligence and continuous evaluation track record");
            if (student.StudyHoursPerWeek >= 15) strengths.Add($"Disciplined weekly independent study schedule ({student.StudyHoursPerWeek} hrs/week)");
            if (student.ParticipationScore >= 80) strengths.Add("Active lab and classroom collaborative participation");
            if (!strengths.Any())
            {
                if (composite >= 50) strengths.Add("Meets baseline academic benchmark expectations across core subjects");
                else strengths.Add("Enthusiasm and room for rapid turnaround with structured support");
            }
            result.KeyStrengths = strengths;

            // 8. Qualitative Bottlenecks
            var bottlenecks = new List<string>();
            if (student.Attendance < 75) bottlenecks.Add($"Attendance deficit: Currently at {student.Attendance}% (Needs {Math.Ceiling((75 - student.Attendance))} more percentage points to attain 75%)");
            if (student.Marks < 50) bottlenecks.Add($"Exam performance deficit: Scored {student.Marks}% on primary evaluations");
            if (student.MidtermScore < student.Marks - 15) bottlenecks.Add("Midterm score lag suggests inconsistent study pacing during the term");
            if (student.AssignmentScore < 60) bottlenecks.Add("Low project/assignment delivery scores affecting internal continuous assessment");
            if (student.StudyHoursPerWeek < 8) bottlenecks.Add($"Insufficient self-study time: Only {student.StudyHoursPerWeek} hours/week compared to recommended 12-16 hours");
            if (!bottlenecks.Any())
            {
                bottlenecks.Add("No critical deficits detected. Continue maintaining steady pacing and challenge with advanced honors topics.");
            }
            result.CriticalBottlenecks = bottlenecks;

            // 9. Personalized Action Recommendations
            var recs = new List<string>();
            if (student.Attendance < 75)
            {
                recs.Add("Immediate Action: Attend all upcoming lecture and tutorial hours without unexcused absences to clear exam threshold.");
            }
            if (student.Marks < 60)
            {
                recs.Add("Faculty Consultation: Schedule bi-weekly mentoring office hours with course instructors on challenging modules.");
                recs.Add("Targeted Practice: Complete past 5 years' question papers and seek grading rubric reviews.");
            }
            if (student.StudyHoursPerWeek < 12)
            {
                double targetHours = Math.Min(20, student.StudyHoursPerWeek + 5);
                recs.Add($"Study Block Routine: Increment self-study by 1 hour daily to reach target {targetHours} hours/week.");
            }
            if (student.AssignmentScore < 70)
            {
                recs.Add("Peer Study Group: Form or join a collaborative study circle for lab projects and milestone check-ins.");
            }
            if (composite >= 85)
            {
                recs.Add("Advanced Growth: Explore undergraduate research opportunities, competitive hackathons, or teaching assistantships.");
            }
            if (!recs.Any())
            {
                recs.Add("Maintain regular review intervals and utilize campus academic learning resources.");
            }
            result.RecommendedActions = recs;

            return result;
        }

        public TargetGpaResponse SolveTargetGpa(TargetGpaRequest request)
        {
            double targetGpa = Math.Clamp(request.TargetGpa, 0.5, 4.0);
            // composite = (gpa / 4.0) * 100
            double requiredComposite = Math.Round((targetGpa / 4.0) * 100.0, 1);

            // Recall formula:
            // academic = (Marks * 0.6) + (Midterm * 0.4)
            // practical = Assignment
            // consistency = Attendance
            // studyScore = Min(100, (Hours / 20.0) * 100)
            // effort = (studyScore * 0.6) + (Participation * 0.4)
            // composite = (academic * 0.35) + (practical * 0.25) + (consistency * 0.20) + (effort * 0.20)
            //
            // academic * 0.35 = composite - (practical * 0.25) - (consistency * 0.20) - (effort * 0.20)
            // Marks * 0.6 * 0.35 = composite - (Midterm * 0.4 * 0.35) - (practical * 0.25) - (consistency * 0.20) - (effort * 0.20)
            // Marks * 0.21 = composite - (Midterm * 0.14) - (Assignment * 0.25) - (Attendance * 0.20) - (effort * 0.20)

            // Assume recommended study hours scales with GPA target
            double recommendedHours = Math.Round(Math.Clamp(targetGpa * 5.0 + 2.0, 8.0, 28.0), 1);
            double studyScore = Math.Min(100.0, (recommendedHours / 20.0) * 100.0);
            double effort = (studyScore * 0.6) + (request.CurrentParticipation * 0.4);

            double fixedComponents = (request.CurrentMidterm * 0.14) +
                                    (request.CurrentAssignment * 0.25) +
                                    (request.CurrentAttendance * 0.20) +
                                    (effort * 0.20);

            double neededMarks = (requiredComposite - fixedComponents) / 0.21;
            neededMarks = Math.Round(neededMarks, 1);

            string feasibility;
            string advice;

            if (neededMarks <= 50.0)
            {
                feasibility = "Easily Achievable";
                advice = $"You need only {Math.Max(35.0, neededMarks):0.0}% in final exams. Maintain consistent attendance and routine revision.";
            }
            else if (neededMarks <= 80.0)
            {
                feasibility = "Achievable with Steady Effort";
                advice = $"Score ~{neededMarks:0.0}% on the final exam with ~{recommendedHours:0.0} study hours/week to reach your target GPA of {targetGpa:0.00}.";
            }
            else if (neededMarks <= 95.0)
            {
                feasibility = "Challenging (High Focus Needed)";
                advice = $"Requires a demanding final exam score of {neededMarks:0.0}%. Dedicate at least {recommendedHours:0.0} hours/week and focus heavily on high-weight syllabus units.";
            }
            else if (neededMarks <= 100.0)
            {
                feasibility = "Very Demanding";
                advice = $"Requires near-perfection ({neededMarks:0.0}%) on the final exams. Consider seeking bonus credit or maximizing lab participation if possible.";
            }
            else
            {
                feasibility = "Mathematically Difficult with Current Pre-requisites";
                advice = $"Requires {neededMarks:0.0}%, which exceeds 100%. To realistically reach a {targetGpa:0.00} GPA, boost assignment scores, attendance, or explore credit redemption.";
            }

            return new TargetGpaResponse
            {
                TargetGpa = targetGpa,
                RequiredCompositeScore = requiredComposite,
                RequiredExamMarks = Math.Clamp(neededMarks, 0.0, 100.0),
                RecommendedStudyHoursPerWeek = recommendedHours,
                Feasibility = feasibility,
                Advice = advice
            };
        }

        public StudentStudyPlan GenerateStudyPlan(Student student, PredictionResult result)
        {
            var plan = new StudentStudyPlan
            {
                StudentName = student.StudentName,
                GradeLetter = result.GradeLetter
            };

            int baseHours = (int)Math.Clamp(Math.Round(student.StudyHoursPerWeek), 6, 26);
            int recommendedHours = Math.Max(baseHours + 4, 14);
            plan.WeeklyRecommendedHours = recommendedHours;

            if (result.CompositeScore >= 80)
            {
                plan.PrimaryFocus = "Mastery & Distinction: Advanced Problem Solving & Capstone Excellence";
                plan.Milestones = new List<StudyPlanMilestone>
                {
                    new StudyPlanMilestone
                    {
                        WeekNumber = 1,
                        Title = "Deep Conceptual Synthesis & Edge Cases",
                        FocusArea = $"{student.Department} Core Foundations",
                        RecommendedHours = recommendedHours,
                        HighYieldTechnique = "Feynman Technique & Teaching Peers",
                        ActionItems = new List<string>
                        {
                            "Draft comprehensive cheat-sheets summarizing complex algorithmic and design proofs.",
                            "Review previous year exam papers with a strict 3-hour timed sprint.",
                            "Assist peers in study groups to expose hidden knowledge gaps."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 2,
                        Title = "Applied Projects & Capstone Precision",
                        FocusArea = "Lab Projects & Assignment Rigor",
                        RecommendedHours = recommendedHours,
                        HighYieldTechnique = "Deliberate Code/Theory Refactoring",
                        ActionItems = new List<string>
                        {
                            "Audit lab assignments against highest grading rubric criteria before submission.",
                            "Implement unit tests or validation checks on all practical course deliverables.",
                            "Consult instructors on elective advanced reading topics for extra distinction."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 3,
                        Title = "Mock Exam Simulations & Speed Calibration",
                        FocusArea = "Exam Simulation & Error Log Audit",
                        RecommendedHours = recommendedHours + 2,
                        HighYieldTechnique = "Full-Length Exam Simulation under Real Test Conditions",
                        ActionItems = new List<string>
                        {
                            "Conduct 2 full-length closed-book mock exams matching university time limits.",
                            "Document all missed sub-questions in a dedicated 'Error Journal'.",
                            "Consolidate formula sheets and high-frequency question patterns."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 4,
                        Title = "Final Polish & Mental Readiness",
                        FocusArea = "High-Yield Summary & Cognitive Rest",
                        RecommendedHours = recommendedHours - 2,
                        HighYieldTechnique = "Spaced Flashcard Review & Sleep Optimization (8h/night)",
                        ActionItems = new List<string>
                        {
                            "Perform rapid-fire active recall passes over all 5 syllabus modules.",
                            "Verify exam clearance eligibility and room/hall ticket requirements.",
                            "Prioritize sleep hygiene to maximize memory consolidation before testing day."
                        }
                    }
                };
            }
            else if (result.CompositeScore >= 55)
            {
                plan.PrimaryFocus = "Targeted Grade Elevation: Strengthening Core Course Units & Study Habits";
                plan.Milestones = new List<StudyPlanMilestone>
                {
                    new StudyPlanMilestone
                    {
                        WeekNumber = 1,
                        Title = "Syllabus Audit & High-Weightage Concept Triage",
                        FocusArea = "Core Foundational Modules",
                        RecommendedHours = recommendedHours,
                        HighYieldTechnique = "25/5 Pomodoro Technique with Active Recall",
                        ActionItems = new List<string>
                        {
                            "Categorize all course topics into Green (Strong), Yellow (Moderate), and Red (Weak).",
                            "Dedicate 70% of weekly study time exclusively to Yellow and Red concepts.",
                            "Re-solve all midterm questions answered incorrectly with detailed step-by-step notes."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 2,
                        Title = "Assignment Quality Overhaul & Lab Defense",
                        FocusArea = "Assignments & Continuous Assessment",
                        RecommendedHours = recommendedHours,
                        HighYieldTechnique = "Structured Practice Problem Sets",
                        ActionItems = new List<string>
                        {
                            "Submit all pending or upcoming assignments at least 48 hours prior to deadline.",
                            "Attend professor or teaching assistant office hours to review grading criteria.",
                            "Form a 2-3 person focused accountability study partnership."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 3,
                        Title = "Past 3-Year Question Bank Sprints",
                        FocusArea = "Exam Pattern Recognition",
                        RecommendedHours = recommendedHours + 2,
                        HighYieldTechnique = "Timed Topic Question Blocks",
                        ActionItems = new List<string>
                        {
                            "Solve 3 complete prior university exam papers under timed conditions.",
                            "Identify the top 10 recurring question types across exams.",
                            "Create concise 1-page visual concept maps for each module."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 4,
                        Title = "Comprehensive Mock Exam & Pre-Test Polish",
                        FocusArea = "Final Exam Preparation",
                        RecommendedHours = recommendedHours,
                        HighYieldTechnique = "Confidence-Building Spaced Repetition",
                        ActionItems = new List<string>
                        {
                            "Complete one full diagnostic test; review any lingering doubts with instructors.",
                            "Ensure 100% attendance in revision lectures this week.",
                            "Prepare stationery, calculators, and exam credentials in advance."
                        }
                    }
                };
            }
            else
            {
                plan.PrimaryFocus = "Emergency Academic Recovery & Probation Prevention Protocol";
                plan.Milestones = new List<StudyPlanMilestone>
                {
                    new StudyPlanMilestone
                    {
                        WeekNumber = 1,
                        Title = "Attendance Stabilization & Immediate Instructor Check-in",
                        FocusArea = "Academic Clearance & Crisis Intervention",
                        RecommendedHours = Math.Max(recommendedHours, 16),
                        HighYieldTechnique = "Strict Daily Fixed-Hour Study Routine (No Distractions)",
                        ActionItems = new List<string>
                        {
                            "CRITICAL: Maintain 100% attendance across all remaining classes without unexcused absences.",
                            "Meet academic advisor or mentor this week to establish an approved remediation agreement.",
                            "Turn off social media/phone notifications during designated 2-hour daily study windows."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 2,
                        Title = "Essential Passing Topics Bootcamp",
                        FocusArea = "Guaranteed 40-50% Scoring Threshold Modules",
                        RecommendedHours = Math.Max(recommendedHours, 16),
                        HighYieldTechnique = "Step-by-Step Worked Example Memorization & Reproduction",
                        ActionItems = new List<string>
                        {
                            "Identify the top 3 easiest, high-credit chapters that guarantee passing marks.",
                            "Master definitions, standard derivations, and primary numerical formulas.",
                            "Submit all outstanding lab journals and coursework immediately."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 3,
                        Title = "Intensive Question Bank Drills",
                        FocusArea = "High-Probability Exam Questions",
                        RecommendedHours = Math.Max(recommendedHours + 2, 18),
                        HighYieldTechnique = "Repeated Active Writing Practice (No Passive Reading)",
                        ActionItems = new List<string>
                        {
                            "Practice handwriting full answers to past 5 years' compulsory questions.",
                            "Seek tutoring or study buddy feedback on answer presentation and clarity.",
                            "Take a graded diagnostic mock test to verify score improvement above 50%."
                        }
                    },
                    new StudyPlanMilestone
                    {
                        WeekNumber = 4,
                        Title = "Pre-Exam Formula Retention & Mindset Readiness",
                        FocusArea = "Exam Day Execution Strategy",
                        RecommendedHours = Math.Max(recommendedHours, 16),
                        HighYieldTechnique = "Calm Confidence & Step-Mark Maximization Strategy",
                        ActionItems = new List<string>
                        {
                            "Memorize standard formulas and diagrams needed for partial-credit scoring.",
                            "Develop a test-taking strategy: answer easiest questions first to lock in passing marks.",
                            "Ensure 8 hours of sleep the night before each exam."
                        }
                    }
                };
            }

            plan.DiagnosticTips = new List<string>
            {
                "Active Recall beats re-reading notes by 300% in long-term memory retention tests.",
                "Spaced repetition intervals (1 day, 3 days, 7 days) solidify neurological pathways before exams.",
                student.Attendance < 75 
                    ? "URGENT: Your attendance is under 75%. Every attended hour reduces risk of debarment." 
                    : "Consistent class presence provides first-hand cues on exam emphases from professors."
            };

            return plan;
        }

        public CohortAnalytics GetCohortAnalytics()
        {
            lock (_lock)
            {
                var records = _records.ToList();
                var analytics = new CohortAnalytics();

                if (!records.Any())
                {
                    return analytics;
                }

                analytics.HighestScore = records.Max(r => r.Result.CompositeScore);
                analytics.LowestScore = records.Min(r => r.Result.CompositeScore);

                // Grade distribution
                var grades = new[] { "A+", "A", "B", "C", "D", "F" };
                foreach (var g in grades)
                {
                    analytics.GradeDistribution[g] = records.Count(r => r.Result.GradeLetter == g);
                }

                // Risk distribution
                var risks = new[] { "Low", "Moderate", "High", "Critical" };
                foreach (var rk in risks)
                {
                    analytics.RiskDistribution[rk] = records.Count(r => r.Result.DropoutRisk == rk);
                }

                // Chronological student score & passing trend graph points (up to latest 15)
                analytics.ScoreTrends = records
                    .OrderBy(r => r.Timestamp)
                    .TakeLast(15)
                    .Select(r => new StudentTrendPoint
                    {
                        StudentName = r.Student.StudentName,
                        StudentId = r.Student.StudentId,
                        CompositeScore = r.Result.CompositeScore,
                        PassingProbability = r.Result.PassingProbability,
                        Attendance = r.Student.Attendance,
                        GradeLetter = r.Result.GradeLetter
                    })
                    .ToList();

                // Department breakdown
                analytics.DepartmentBreakdown = records
                    .GroupBy(r => string.IsNullOrWhiteSpace(r.Student.Department) ? "General Studies" : r.Student.Department)
                    .Select(g => new DepartmentMetric
                    {
                        Department = g.Key,
                        StudentCount = g.Count(),
                        AverageScore = Math.Round(g.Average(r => r.Result.CompositeScore), 1),
                        AverageAttendance = Math.Round(g.Average(r => r.Student.Attendance), 1),
                        PassRate = Math.Round((double)g.Count(r => r.Result.CompositeScore >= 50) / g.Count() * 100.0, 1),
                        AtRiskCount = g.Count(r => r.Result.DropoutRisk == "High" || r.Result.DropoutRisk == "Critical"),
                        HonorCount = g.Count(r => r.Result.CompositeScore >= 80)
                    })
                    .OrderByDescending(d => d.StudentCount)
                    .ToList();

                return analytics;
            }
        }

        public BatchUploadResult ProcessBatchCsv(string csvContent)
        {
            var result = new BatchUploadResult();
            if (string.IsNullOrWhiteSpace(csvContent))
            {
                result.Errors.Add("CSV content is empty.");
                return result;
            }

            var lines = csvContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length <= 1)
            {
                result.Errors.Add("CSV contains no data rows.");
                return result;
            }

            // Detect header line or first data row
            int startIndex = lines[0].Contains("Name", StringComparison.OrdinalIgnoreCase) || lines[0].Contains("Student", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

            for (int i = startIndex; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                result.TotalProcessed++;

                try
                {
                    // Split with comma awareness
                    var parts = line.Split(',');
                    if (parts.Length < 3)
                    {
                        result.Errors.Add($"Row {i + 1}: Insufficient columns. Minimum required: Name, Attendance, Exam Marks.");
                        continue;
                    }

                    string name = parts[0].Trim('"', ' ', '\'');
                    string studentId = parts.Length > 1 && !string.IsNullOrWhiteSpace(parts[1]) ? parts[1].Trim('"', ' ', '\'') : $"STU-BATCH-{new Random().Next(1000, 9999)}";
                    string department = parts.Length > 2 && !string.IsNullOrWhiteSpace(parts[2]) ? parts[2].Trim('"', ' ', '\'') : "Computer Science & Engineering";
                    string semester = parts.Length > 3 && !string.IsNullOrWhiteSpace(parts[3]) ? parts[3].Trim('"', ' ', '\'') : "Semester 4";

                    // Try parsing numbers with fallbacks
                    double attendance = TryParseDouble(parts, 4, 80.0);
                    double marks = TryParseDouble(parts, 5, 75.0);
                    double midterm = TryParseDouble(parts, 6, marks * 0.95);
                    double assignment = TryParseDouble(parts, 7, marks * 0.98);
                    double studyHours = TryParseDouble(parts, 8, 12.0);
                    double prevGpa = TryParseDouble(parts, 9, 7.5);
                    double participation = TryParseDouble(parts, 10, 80.0);

                    // If column positions were shorter:
                    // e.g. Name, Attendance, Marks
                    if (parts.Length == 3)
                    {
                        attendance = TryParseDouble(parts, 1, 80.0);
                        marks = TryParseDouble(parts, 2, 70.0);
                        midterm = marks;
                        assignment = marks;
                    }
                    else if (parts.Length == 4)
                    {
                        studentId = parts[1].Trim('"', ' ', '\'');
                        attendance = TryParseDouble(parts, 2, 80.0);
                        marks = TryParseDouble(parts, 3, 70.0);
                        midterm = marks;
                        assignment = marks;
                    }

                    var student = new Student
                    {
                        StudentName = string.IsNullOrWhiteSpace(name) ? $"Student #{result.TotalProcessed}" : name,
                        StudentId = studentId,
                        Department = department,
                        Semester = semester,
                        Attendance = Math.Clamp(attendance, 0.0, 100.0),
                        Marks = Math.Clamp(marks, 0.0, 100.0),
                        MidtermScore = Math.Clamp(midterm, 0.0, 100.0),
                        AssignmentScore = Math.Clamp(assignment, 0.0, 100.0),
                        StudyHoursPerWeek = Math.Clamp(studyHours, 0.0, 70.0),
                        PreviousGpa = Math.Clamp(prevGpa, 0.0, 10.0),
                        ParticipationScore = Math.Clamp(participation, 0.0, 100.0)
                    };

                    var pred = AnalyzeStudent(student);
                    SaveAssessment(student, pred);

                    if (pred.DropoutRisk == "High" || pred.DropoutRisk == "Critical")
                    {
                        result.HighRiskCount++;
                    }
                    if (!pred.IsEligibleForExam)
                    {
                        result.DebarredAttendanceCount++;
                    }

                    result.AddedRecords.Add(new StudentAssessmentRecord
                    {
                        Student = student,
                        Result = pred,
                        Timestamp = DateTime.Now
                    });

                    result.SuccessfulCount++;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"Row {i + 1}: Failed to parse ({ex.Message})");
                }
            }

            return result;
        }

        private static double TryParseDouble(string[] parts, int index, double fallback)
        {
            if (index < parts.Length && double.TryParse(parts[index].Trim('"', ' ', '%'), out double val))
            {
                return val;
            }
            return fallback;
        }
    }
}

