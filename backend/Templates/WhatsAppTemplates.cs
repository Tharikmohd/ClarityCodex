
namespace Claritycodex.Templates
{
    public static class WhatsAppNotificationTemplates
    {
        public const string LanguageCode = "en";

        public static class StudentAbsent
        {
            public const string Name = "tuition_absence";

            public static string[] GetParameters(string studentName,string className,string attendanceDate)
            {
                return new[]
                {
                    studentName,
                    className,
                    attendanceDate
                };
            }
        }

        public static class UpcomingTest
        {
            public const string Name = "upcoming_test";
            public const string LanguageCode = "en_US";

            public static string[] GetParameters(string parentName,string studentName,string subject,string testName,
                                                                    string testDate,string maximumMarks)
            {
                return new[]
                {
                    parentName,
                    studentName,
                    subject,
                    testName,
                    testDate,
                    maximumMarks
                };
            }
        }

        public static class MarksPublished
        {
            public const string Name = "marks_published";

            public static string[] GetParameters(string parentName,string studentName,string subject,string testName,
                                                                string obtainedMarks,string maximumMarks)
            {
                return new[]
                {
                    parentName,
                    studentName,
                    subject,
                    testName,
                    obtainedMarks,
                    maximumMarks
                };
            }
        }


        public static class FeeDueReminder
        {
            public const string Name = "fee_due_reminder";

            public static string[] GetParameters(string balance,string studentName,string month,
                                                        string duePhrase,string dueDate)
            {
                return new[]
                {
                    balance,
                    studentName,
                    month,
                    duePhrase,
                    dueDate
                };
            }
        }

        public static class FeePaymentConfirmation
        {
            public const string Name = "fee_payment_received";

            public static string[] GetParameters(string amount,string studentName,string month,
                                        string receiptNumber,string remainingBalance)
            {
                return new[]
                {
                    amount,
                    studentName,
                    month,
                    receiptNumber,
                    remainingBalance
                };
            }
        }

        public static class Announcement
        {
            public const string Name = "centre_announcement";

            public static string[] GetParameters(string title,string message)
            {
                return new[]
                {
                    title,
                    message
                };
            }
        }

        public static class MonthlyReportReady
        {
            public const string Name = "monthly_report_published";

            public static string[] GetParameters(string studentName, string month)
            {
                return new[]
                {
                    studentName,
                    month
                };
            }
        }

    }
}
