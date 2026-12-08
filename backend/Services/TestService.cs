using Claritycodex.DTOs.Auth;
using Claritycodex.DTOs.Test;
using Claritycodex.Interfaces.Repositories;
using Claritycodex.Interfaces.Services;
using Claritycodex.Models;
using Claritycodex.Templates;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace Claritycodex.Services
{
    public class TestService : ITestService
    {
        private readonly ITestRepository testrepo;
        private readonly IStudentRepository studentrepo;
        private readonly INotificationService notificationService;

        public TestService(ITestRepository tests, IStudentRepository stdrepo, INotificationService service)
        {
            testrepo = tests;
            studentrepo = stdrepo;
            notificationService = service;
        }


        public async Task<AuthResponseDto> CreateTestAsync(TestCreateDto dto)
        {
            var tests = new Test
            {
                TestName = dto.TestName,
                Subject = dto.Subject,
                Class = dto.Class,
                TestDate = dto.TestDate,
                MaxMarks = dto.MaxMarks,
                TestCode = "TMP" + Guid.NewGuid().ToString("N")[..7]
            };

            bool alreadyExists = await testrepo.ExistsByDetailsAsync(
                    dto.TestName,
                    dto.TestDate,
                    dto.Class,
                    dto.Subject);

            if (alreadyExists)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test already created on this date with same class and subject"
                };
            }

            try
            {
                await testrepo.AddAsync(tests);
            }
            catch (DbUpdateException ex) when (
                ex.GetBaseException() is MySqlException mysqlException &&
                mysqlException.Number == 1062)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Test already created on this date with same class and subject"
                };
            }

            tests.TestCode = "Tst-" + tests.Id.ToString("D3");

            await testrepo.UpdateTestAsync(tests);

            var students = await studentrepo.GetStudentsByClassWithParentsAsync(tests.Class);

            foreach (var student in students)
            {
                foreach (var parentStudent in student.ParentStudents)
                {
                    var parent = parentStudent.Parent;

                    if (parent == null || !parent.IsActive)
                        continue;

                    string title = "Upcoming Test Reminder";

                    string message =
                        $"Upcoming test for {student.Name}: {tests.TestName} " +
                        $"({tests.Subject}) on {tests.TestDate:dd MMMM yyyy}. " +
                        $"Maximum marks: {tests.MaxMarks}.";

                    string[] parameters =
                        WhatsAppNotificationTemplates.UpcomingTest.GetParameters(
                            parent.FullName,
                            student.Name,
                            tests.Subject,
                            tests.TestName,
                            tests.TestDate.ToString("dd MMMM yyyy"),
                            tests.MaxMarks.ToString());

                        await notificationService.CreateAsync(
                             parent.UserId,
                             title,
                             message,
                             "Test",
                             WhatsAppNotificationTemplates.UpcomingTest.Name,
                             WhatsAppNotificationTemplates.UpcomingTest.LanguageCode,
                             parameters,
                             $"Test:{tests.Id}:User:{parent.UserId}");
                }
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Test Created Successfully"
            };
        }


        public async Task<AuthResponseDto> DeleteTestAsync(int id)
        {
            var deletetest = await testrepo.GetTestbyIdAsync(id);

            if (deletetest == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Test Found"
                };
            }

            await testrepo.DeleteTestAsync(deletetest);

            return new AuthResponseDto
            {
                success = true,
                message = "Test Deleted Successfully"
            };
        }

        public async Task<List<TestDto>> GetAllTestAsync()
        {
            var tests = await testrepo.GetAllTestAsync();

            return tests.Select(a => new TestDto
            {
                Id = a.Id,
                TestName = a.TestName,
                TestDate = a.TestDate,
                TestCode = a.TestCode,
                Subject = a.Subject,
                Class = a.Class,
                MaxMarks = a.MaxMarks
            }).ToList();
        }

        public async Task<TestDto?> GetTestByIdAsync(int id)
        {
            var tt = await testrepo.GetTestbyIdAsync(id);

            if (tt == null)
                return null;

            return new TestDto
            {
                Id = tt.Id,
                TestCode = tt.TestCode,
                TestDate = tt.TestDate,
                TestName = tt.TestName,
                Subject = tt.Subject,
                Class = tt.Class,
                MaxMarks = tt.MaxMarks
            };
        }

        public async Task<TestDto> GetTestByTestcodeAsync(string testcode)
        {
            var test = await testrepo.GetTestByCodeAsync(testcode);

            if (test == null)
                return null;

            return new TestDto
            {
                Id = test.Id,
                TestCode = test.TestCode,
                TestName = test.TestName,
                TestDate = test.TestDate,
                Subject = test.Subject,
                Class = test.Class,
                MaxMarks = test.MaxMarks
            };
        }

        public async Task<AuthResponseDto> UpdateTestAsync(int id, TestCreateDto dto)
        {
            var tests = await testrepo.GetTestbyIdAsync(id);

            if (tests == null)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "No Test found on this ID"
                };
            }

            bool alreadyExists = await testrepo.ExistsByDetailsAsync(dto.TestName,dto.TestDate,dto.Class,dto.Subject,id);

            if (alreadyExists)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Another test already exists on this date with the same class and subject"
                };
            }

            tests.TestName = dto.TestName;
            tests.TestDate = dto.TestDate;
            tests.Subject = dto.Subject;
            tests.Class = dto.Class;
            tests.MaxMarks = dto.MaxMarks;

            try
            {
                await testrepo.UpdateTestAsync(tests);
            }
            catch (DbUpdateException ex) when (
                ex.GetBaseException() is MySqlException mysqlException &&
                mysqlException.Number == 1062)
            {
                return new AuthResponseDto
                {
                    success = false,
                    message = "Another test already exists on this date with the same class and subject"
                };
            }

            return new AuthResponseDto
            {
                success = true,
                message = "Test Details are updated"
            };
        }
    }
}