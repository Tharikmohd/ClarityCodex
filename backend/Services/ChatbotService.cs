
using System.Text.RegularExpressions;
using Claritycodex.DTOs.Chatbot;
using Claritycodex.Enums;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;

namespace Claritycodex.Services
{
    public class ChatbotService : IChatbotService
    {
        private readonly IParentRepository parentRepo;
        private readonly IGeminiService geminiService;
        private readonly ILogger<ChatbotService> logger;
        private readonly IAttendanceRepository attendanceRepo;
        private readonly ITestRepository testRepo;
        private readonly ITestResultRepository testResultRepo;

        public ChatbotService(
            IParentRepository parentRepo,
            IAttendanceRepository attendanceRepo,
            ITestRepository testRepo,
            ITestResultRepository testResultRepo,
            IGeminiService geminiService,
            ILogger<ChatbotService> logger)
        {
            this.parentRepo = parentRepo;
            this.attendanceRepo = attendanceRepo;
            this.testRepo = testRepo;
            this.testResultRepo = testResultRepo;
            this.geminiService = geminiService;
            this.logger = logger;
        }

        public async Task<ChatResponseDto> GetResponseAsync(
            int userId,
            string message,
            int? studentId)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return new ChatResponseDto
                {
                    Success = false,
                    Message = "Please enter a question."
                };
            }

            if (message.Length > 1000)
            {
                return new ChatResponseDto
                {
                    Success = false,
                    Message = "Your question cannot exceed 1000 characters."
                };
            }

            try
            {
                // Identify authenticated parent
                var parent = await parentRepo.GetUserIdAsync(userId);

                if (parent == null ||
                    !parent.IsActive ||
                    parent.User == null ||
                    !parent.User.IsActive ||
                    !string.Equals(
                        parent.User.role,
                        "Parent",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return new ChatResponseDto
                    {
                        Success = false,
                        Message = "Parent account not found or inactive."
                    };
                }

                // Get active linked students
                var linkedStudents = parent.ParentStudents
                    .Where(ps =>
                        ps.Student != null &&
                        ps.Student.IsActive)
                    .Select(ps => ps.Student)
                    .DistinctBy(s => s.Id)
                    .ToList();

                Student? selectedStudent = null;

                // Handle student-specific questions
                if (RequiresStudentContext(message))
                {
                    if (!linkedStudents.Any())
                    {
                        return new ChatResponseDto
                        {
                            Success = false,
                            Message = "No active students are linked to your account."
                        };
                    }

                    // Ask parent to select a student
                    if (linkedStudents.Count > 1 && studentId == null)
                    {
                        return new ChatResponseDto
                        {
                            Success = true,
                            Message = "Please select which child's information you want to know.",
                            Reply = "Which child's information would you like to know?",
                            RequiresStudentSelection = true,
                            Students = linkedStudents.Select(s =>
                                new ChatStudentOptionDto
                                {
                                    StudentId = s.Id,
                                    StudentName = s.Name,
                                    StudentCode = s.StudentCode,
                                    Class = s.Class
                                }).ToList()
                        };
                    }

                    // Validate student ownership
                    selectedStudent = linkedStudents.FirstOrDefault(s =>
                        s.Id == (studentId ?? linkedStudents.First().Id));

                    if (selectedStudent == null)
                    {
                        return new ChatResponseDto
                        {
                            Success = false,
                            Message = "Invalid student selection."
                        };
                    }

                    var today = DateOnly.FromDateTime(DateTime.Today);

                    // Attendance response
                    if (message.Contains("attendance", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("absent", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("present", StringComparison.OrdinalIgnoreCase))
                    {
                        var attendanceRecords =
                            await attendanceRepo.GetAttendanceByStudentCodeAsync(
                                selectedStudent.StudentCode);

                        var attendanceReply = BuildAttendanceReply(
                            attendanceRecords,
                            selectedStudent.Name,
                            message);

                        return new ChatResponseDto
                        {
                            Success = true,
                            Message = "Attendance details retrieved successfully.",
                            Reply = attendanceReply,
                            SelectedStudentId = selectedStudent.Id
                        };
                    }

                    // Upcoming tests response
                    if ((message.Contains("test", StringComparison.OrdinalIgnoreCase) ||
                         message.Contains("exam", StringComparison.OrdinalIgnoreCase)) &&
                        !message.Contains("result", StringComparison.OrdinalIgnoreCase) &&
                        !message.Contains("marks", StringComparison.OrdinalIgnoreCase) &&
                        !message.Contains("mark", StringComparison.OrdinalIgnoreCase) &&
                        !message.Contains("grade", StringComparison.OrdinalIgnoreCase) &&
                        !message.Contains("score", StringComparison.OrdinalIgnoreCase) &&
                        !message.Contains("performance", StringComparison.OrdinalIgnoreCase))
                    {
                        var upcomingTests =
                            await testRepo.GetUpcomingTestsByClassAsync(
                                selectedStudent.Class,
                                today);

                        var filteredTests = upcomingTests;

                        if (message.Contains("this month", StringComparison.OrdinalIgnoreCase))
                        {
                            filteredTests = upcomingTests
                                .Where(t =>
                                    t.TestDate.Month == today.Month &&
                                    t.TestDate.Year == today.Year)
                                .ToList();
                        }
                        else if (message.Contains("next month", StringComparison.OrdinalIgnoreCase))
                        {
                            var nextMonth = today.AddMonths(1);

                            filteredTests = upcomingTests
                                .Where(t =>
                                    t.TestDate.Month == nextMonth.Month &&
                                    t.TestDate.Year == nextMonth.Year)
                                .ToList();
                        }

                        if (!filteredTests.Any())
                        {
                            return new ChatResponseDto
                            {
                                Success = true,
                                Message = "No upcoming tests found.",
                                Reply = $"There are no upcoming tests scheduled for {selectedStudent.Name}.",
                                SelectedStudentId = selectedStudent.Id
                            };
                        }

                        var testDetails = string.Join("\n\n",
                            filteredTests.Select(t =>
                                $"Test: {t.TestName}\n" +
                                $"Subject: {t.Subject}\n" +
                                $"Date: {t.TestDate:dd-MM-yyyy}\n" +
                                $"Maximum Marks: {t.MaxMarks}"
                            ));

                        return new ChatResponseDto
                        {
                            Success = true,
                            Message = "Upcoming tests retrieved successfully.",
                            Reply = $"Upcoming Tests for {selectedStudent.Name}:\n\n{testDetails}",
                            SelectedStudentId = selectedStudent.Id
                        };
                    }

                    // Test results response
                    if (message.Contains("result", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("marks", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("mark", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("grade", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("score", StringComparison.OrdinalIgnoreCase) ||
                        message.Contains("performance", StringComparison.OrdinalIgnoreCase))
                    {
                        var testResults =
                            (await testResultRepo.GetByStudentCodeAsync(
                                selectedStudent.StudentCode))
                            .Where(r => r.Test != null)
                            .OrderByDescending(r => r.Test.TestDate)
                            .ToList();

                        // Identify requested subject (from known subjects or student's recorded subjects)
                        var matchingSubject = GetRequestedSubject(message, testResults);

                        // Check for an unrecognized subject
                        if (matchingSubject == null &&
                            HasSubjectMention(message, selectedStudent))
                        {
                            var availableSubjects = testResults
                                .Select(r => r.Test.Subject)
                                .Where(s => !string.IsNullOrWhiteSpace(s))
                                .Distinct(StringComparer.OrdinalIgnoreCase)
                                .ToList();

                            var subjectHint = availableSubjects.Any()
                                ? $"You can ask about {string.Join(", ", availableSubjects)}, or ask for all test results."
                                : "You can ask for all test results or specify a standard school subject.";

                            return new ChatResponseDto
                            {
                                Success = true,
                                Message = "Please provide a valid subject name.",
                                Reply = $"I couldn't recognize that subject for {selectedStudent.Name}. {subjectHint}",
                                SelectedStudentId = selectedStudent.Id
                            };
                        }

                        var filteredResults = testResults;

                        // Filter results when a subject was requested
                        if (matchingSubject != null)
                        {
                            filteredResults = testResults
                                .Where(r =>
                                    AreSameSubject(
                                        r.Test.Subject,
                                        matchingSubject))
                                .ToList();
                        }

                        // Filter by month if requested
                        string? periodLabel = null;
                        if (message.Contains("this month", StringComparison.OrdinalIgnoreCase))
                        {
                            filteredResults = filteredResults
                                .Where(r =>
                                    r.Test.TestDate.Month == today.Month &&
                                    r.Test.TestDate.Year == today.Year)
                                .ToList();
                            periodLabel = "this month";
                        }
                        else if (message.Contains("last month", StringComparison.OrdinalIgnoreCase))
                        {
                            var lastMonth = today.AddMonths(-1);
                            filteredResults = filteredResults
                                .Where(r =>
                                    r.Test.TestDate.Month == lastMonth.Month &&
                                    r.Test.TestDate.Year == lastMonth.Year)
                                .ToList();
                            periodLabel = "last month";
                        }

                        var parentName = !string.IsNullOrWhiteSpace(parent.FullName)
                            ? parent.FullName
                            : parent.User.Fullname;

                        // Check whether results exist
                        if (!filteredResults.Any())
                        {
                            var scope = (matchingSubject, periodLabel) switch
                            {
                                (not null, not null) => $"{matchingSubject} test results for {periodLabel}",
                                (not null, null) => $"{matchingSubject} test results",
                                (null, not null) => $"test results for {periodLabel}",
                                _ => "test results"
                            };

                            return new ChatResponseDto
                            {
                                Success = true,
                                Message = "No test results found.",
                                Reply = $"Hi {GetFirstName(parentName)}, there are no {scope} recorded for {selectedStudent.Name} yet. Once the marks are published, I'll be glad to share them with you.",
                                SelectedStudentId = selectedStudent.Id
                            };
                        }

                        var naturalReply = await BuildNaturalTestResultsReplyAsync(
                            parentName,
                            selectedStudent,
                            filteredResults,
                            matchingSubject,
                            periodLabel,
                            message);

                        return new ChatResponseDto
                        {
                            Success = true,
                            Message = "Test results retrieved successfully.",
                            Reply = naturalReply,
                            SelectedStudentId = selectedStudent.Id
                        };
                    }
                }

                // General educational assistance through Gemini
                var prompt = $"""
                    You are the Clarity Codex Parent Assistance Chatbot.

                    Your responsibilities:
                    1. Help parents with general tuition-related questions.
                    2. Explain educational concepts in simple language.
                    3. Answer general questions about studying and learning.
                    4. Be polite, friendly and professional.
                    5. Keep answers clear and concise.
                    6. Never invent centre policies, fees, schedules or announcements.
                    7. Never invent student records or academic performance.
                    8. Do not request passwords, OTPs or sensitive personal details.

                    Parent's question:
                    {message}
                    """;

                var reply =
                    await geminiService.GenerateResponseAsync(prompt);

                return new ChatResponseDto
                {
                    Success = true,
                    Message = "Response generated successfully.",
                    Reply = reply
                };
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Chatbot response failed for UserId: {UserId}",
                    userId);

                return new ChatResponseDto
                {
                    Success = false,
                    Message = "Unable to process your question. Please try again later."
                };
            }
        }

        // Identify whether the question requires student information
        private bool RequiresStudentContext(string message)
        {
            string[] keywords =
            {
                "attendance",
                "absent",
                "present",
                "absence",
                "marks",
                "mark",
                "result",
                "results",
                "test",
                "tests",
                "exam",
                "exams",
                "grade",
                "grades",
                "performance",
                "score",
                "scores"
            };

            return keywords.Any(keyword =>
                message.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Available school subjects
        private List<string> GetSchoolSubjects()
        {
            return new List<string>
            {
                // Languages
                "English",
                "Tamil",
                "Hindi",
                "Sanskrit",
                "French",
                "German",
                "Arabic",
                "Urdu",

                // Mathematics
                "Maths",
                "Mathematics",

                // Science
                "Science",
                "Physics",
                "Chemistry",
                "Biology",
                "Botany",
                "Zoology",

                // Computer subjects
                "Computer Science",
                "Computer Applications",
                "Artificial Intelligence",
                "Information Technology",

                // Social Science
                "Social Science",
                "Social",
                "History",
                "Geography",
                "Civics",
                "Economics",
                "Political Science",

                // Commerce
                "Commerce",
                "Accountancy",
                "Business Studies",
                "Statistics",

                // Other subjects
                "Environmental Science",
                "General Knowledge",
                "Moral Science",
                "Physical Education",
                "Home Science"
            };
        }

        // Find the requested subject in the parent's question
        private string? GetRequestedSubject(string message, List<TestResults> testResults)
        {
            // Handle common aliases first
            if (ContainsPhrase(message, "artificial intelligence") ||
                ContainsPhrase(message, "ai"))
            {
                return "Artificial Intelligence";
            }

            if (ContainsPhrase(message, "maths") ||
                ContainsPhrase(message, "mathematics") ||
                ContainsPhrase(message, "math"))
            {
                return "Maths";
            }

            if (ContainsPhrase(message, "cs"))
            {
                return "Computer Science";
            }

            if (ContainsPhrase(message, "evs"))
            {
                return "Environmental Science";
            }

            if (ContainsPhrase(message, "gk"))
            {
                return "General Knowledge";
            }

            var subjects = GetSchoolSubjects()
                .Concat(testResults
                    .Select(r => r.Test.Subject)
                    .Where(s => !string.IsNullOrWhiteSpace(s)))
                .Where(s => !string.Equals(s, "Mathematics", StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(s => s.Length);

            return subjects.FirstOrDefault(subject =>
                ContainsPhrase(message, subject));
        }

        // Compare database subject and requested subject
        private bool AreSameSubject(string databaseSubject, string requestedSubject)
        {
            if (string.IsNullOrWhiteSpace(databaseSubject))
                return false;

            var dbSubject = NormalizeText(databaseSubject);
            var requested = NormalizeText(requestedSubject);

            // Maths aliases
            if (requested == "maths" || requested == "math")
            {
                return dbSubject == "maths" ||
                       dbSubject == "math" ||
                       dbSubject == "mathematics";
            }

            // Artificial Intelligence alias
            if (requested == "artificial intelligence")
            {
                return dbSubject == "artificial intelligence" ||
                       dbSubject == "ai";
            }

            return dbSubject == requested;
        }

        // Match complete words or phrases
        private bool ContainsPhrase(string message, string phrase)
        {
            var normalizedMessage = NormalizeText(message);
            var normalizedPhrase = NormalizeText(phrase);

            return $" {normalizedMessage} "
                .Contains(
                    $" {normalizedPhrase} ",
                    StringComparison.OrdinalIgnoreCase);
        }

        // Normalize text to simplify matching
        private string NormalizeText(string value)
        {
            return Regex.Replace(
                value.ToLowerInvariant(),
                @"[^a-z0-9]+",
                " ").Trim();
        }

        // Check whether the parent mentioned an unknown subject
        private bool HasSubjectMention(string message, Student selectedStudent)
        {
            string[] ignoredWords =
            {
                "show", "get", "give", "tell", "display", "share", "send", "provide",
                "explain", "summarize", "summary", "overview", "report", "details",
                "info", "information", "status", "update", "list", "full", "complete",
                "my", "child", "childs", "children", "son", "daughter", "kid", "kids",
                "student", "students", "his", "her", "their", "the", "me", "i", "we",
                "he", "she", "they", "all", "any", "every", "each", "overall", "total",
                "test", "tests", "exam", "exams", "result", "results", "mark", "marks",
                "grade", "grades", "score", "scores", "scored", "scoring", "performance",
                "performing", "progress", "please", "pls", "hi", "hello", "hey",
                "what", "which", "when", "where", "how", "are", "is", "was", "were",
                "am", "be", "been", "do", "does", "did", "done", "has", "have", "had",
                "can", "could", "will", "would", "should", "in", "for", "of", "about",
                "and", "or", "with", "without", "check", "s", "a", "an", "to", "on",
                "from", "at", "by", "as", "want", "need", "know", "view", "see", "find",
                "latest", "recent", "recently", "last", "previous", "new", "newest",
                "current", "this", "that", "month", "week", "year", "today", "yesterday",
                "average", "highest", "lowest", "best", "worst", "good", "well", "bad",
                "better", "pass", "passed", "fail", "failed", "improve", "improved",
                "got", "much", "many", "out", "just", "only", "taken", "wrote", "written"
            };

            var studentTokens = NormalizeText(
                    $"{selectedStudent.Name} {selectedStudent.StudentCode} {selectedStudent.Class}")
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var words = NormalizeText(message)
                .Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

            return words.Any(word =>
                !ignoredWords.Contains(word, StringComparer.OrdinalIgnoreCase) &&
                !studentTokens.Contains(word, StringComparer.OrdinalIgnoreCase));
        }

        // Build natural, conversational test results reply using linked child details
        private async Task<string> BuildNaturalTestResultsReplyAsync(
            string parentName,
            Student selectedStudent,
            List<TestResults> results,
            string? matchingSubject,
            string? periodLabel,
            string parentQuestion)
        {
            var parentFirstName = GetFirstName(parentName);
            var totalObtained = results.Sum(r => r.Marks);
            var totalMax = results.Sum(r => r.Test.MaxMarks);
            var overallPercentage = totalMax > 0
                ? Math.Round((totalObtained / totalMax) * 100, 2)
                : 0;

            var formattedRecords = string.Join("\n", results.Select(r =>
            {
                var pct = r.Test.MaxMarks > 0
                    ? Math.Round((r.Marks / r.Test.MaxMarks) * 100, 2)
                    : 0;
                var gradeText = FormatGrade(r.Grade);
                return $"- Test: {r.Test.TestName} | Subject: {r.Test.Subject} | Date: {r.Test.TestDate:dd MMM yyyy} | Marks: {r.Marks}/{r.Test.MaxMarks} ({pct}%) | Grade: {gradeText}";
            }));

            var scopeDescription = (matchingSubject, periodLabel) switch
            {
                (not null, not null) => $"{matchingSubject} tests ({periodLabel})",
                (not null, null) => $"{matchingSubject} tests",
                (null, not null) => $"tests ({periodLabel})",
                _ => "all recorded tests"
            };

            var prompt = $"""
                You are the Clarity Codex Parent Assistance Chatbot replying to a parent about their child's test results.

                Linked Parent & Child Details:
                - Parent Name: {parentName}
                - Child Name: {selectedStudent.Name}
                - Student Code: {selectedStudent.StudentCode}
                - Class: {selectedStudent.Class}
                - School: {selectedStudent.SchoolName} ({selectedStudent.Board})
                - Filter Applied: {scopeDescription}
                - Total Tests: {results.Count}
                - Overall Score: {totalObtained} / {totalMax} ({overallPercentage}%)

                Verified Test Results (ordered from newest to oldest):
                {formattedRecords}

                Parent's Question:
                {parentQuestion}

                Instructions:
                1. Reply in a warm, natural, conversational tone directly to the parent (e.g., greet {parentFirstName} naturally).
                2. Refer to the child naturally by name ({selectedStudent.Name}) and include relevant linked details (like Class {selectedStudent.Class}) smoothly without sounding robotic.
                3. Answer the parent's specific question directly using ONLY the verified data above.
                4. Mention the exact test name, subject, date, marks, percentage, and grade accurately. If there are multiple tests, summarize the overall performance clearly and list each test cleanly.
                5. Never invent any marks, dates, subjects, rankings, or teacher feedback that are not in the data above.
                6. Keep the response concise, clear, and encouraging.
                """;

            try
            {
                return await geminiService.GenerateResponseAsync(prompt);
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Gemini natural reply failed for test results of StudentId: {StudentId}. Using fallback reply.",
                    selectedStudent.Id);

                return BuildFallbackTestResultsReply(
                    parentFirstName,
                    selectedStudent,
                    results,
                    matchingSubject,
                    periodLabel,
                    totalObtained,
                    totalMax,
                    overallPercentage);
            }
        }

        private string BuildFallbackTestResultsReply(
            string parentFirstName,
            Student selectedStudent,
            List<TestResults> results,
            string? matchingSubject,
            string? periodLabel,
            double totalObtained,
            double totalMax,
            double overallPercentage)
        {
            if (results.Count == 1)
            {
                var single = results[0];
                var pct = single.Test.MaxMarks > 0
                    ? Math.Round((single.Marks / single.Test.MaxMarks) * 100, 2)
                    : 0;

                return $"Hi {parentFirstName}, here is {selectedStudent.Name}'s (Class {selectedStudent.Class}) latest result: " +
                       $"in {single.Test.TestName} ({single.Test.Subject}) held on {single.Test.TestDate:dd MMM yyyy}, " +
                       $"{selectedStudent.Name} scored {single.Marks} out of {single.Test.MaxMarks} ({pct}%), achieving Grade {FormatGrade(single.Grade)}.";
            }

            var scopeText = (matchingSubject, periodLabel) switch
            {
                (not null, not null) => $"{matchingSubject} test results for {periodLabel}",
                (not null, null) => $"{matchingSubject} test results",
                (null, not null) => $"test results for {periodLabel}",
                _ => "test results"
            };

            var lines = results.Select(r =>
            {
                var pct = r.Test.MaxMarks > 0
                    ? Math.Round((r.Marks / r.Test.MaxMarks) * 100, 2)
                    : 0;
                return $"- {r.Test.TestName} ({r.Test.Subject}, {r.Test.TestDate:dd MMM yyyy}): {r.Marks}/{r.Test.MaxMarks} ({pct}%) — Grade {FormatGrade(r.Grade)}";
            });

            return $"""
                Hi {parentFirstName}, here are {selectedStudent.Name}'s (Class {selectedStudent.Class}) {scopeText}:

                {string.Join("\n", lines)}

                Overall, {selectedStudent.Name} has scored {totalObtained} out of {totalMax} ({overallPercentage}%) across {results.Count} tests. Let me know if you'd like to check a specific subject!
                """;
        }

        private static string GetFirstName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "there";

            return fullName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];
        }

        private static string FormatGrade(Grade grade)
        {
            return grade == Grade.APlus
                ? "A+"
                : grade == Grade.BPlus
                    ? "B+"
                    : grade.ToString();
        }

        // Build attendance response
        private string BuildAttendanceReply(
            List<Attendance> records,
            string studentName,
            string message)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            var filteredRecords = records;

            string period = "All-time";

            if (message.Contains("this month", StringComparison.OrdinalIgnoreCase))
            {
                filteredRecords = records
                    .Where(a =>
                        a.Date.Month == today.Month &&
                        a.Date.Year == today.Year)
                    .ToList();

                period = "This month";
            }
            else if (message.Contains("last month", StringComparison.OrdinalIgnoreCase))
            {
                var lastMonth = today.AddMonths(-1);

                filteredRecords = records
                    .Where(a =>
                        a.Date.Month == lastMonth.Month &&
                        a.Date.Year == lastMonth.Year)
                    .ToList();

                period = "Last month";
            }

            var totalPresent = filteredRecords.Count(
                a => a.Status == AttendanceStatus.Present);

            var totalAbsent = filteredRecords.Count(
                a => a.Status == AttendanceStatus.Absent);

            var totalLate = filteredRecords.Count(
                a => a.Status == AttendanceStatus.Late);

            var totalLeave = filteredRecords.Count(
                a => a.Status == AttendanceStatus.Leave);

            var totalMarked =
                totalPresent + totalAbsent + totalLate + totalLeave;

            var percentage = totalMarked == 0
                ? 0
                : Math.Round(
                    (decimal)(totalPresent + totalLate) /
                    totalMarked * 100,
                    2);

            if (totalMarked == 0)
            {
                return $"No attendance records found for {studentName} ({period}).";
            }

            return $"""
                Attendance Summary for {studentName}

                Period: {period}

                Total Days Marked: {totalMarked}
                Present: {totalPresent}
                Absent: {totalAbsent}
                Late: {totalLate}
                Leave: {totalLeave}

                Attendance Percentage: {percentage}%

                Note: Late days are counted as attended.
                """;
        }
    }
}
