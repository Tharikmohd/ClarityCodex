
using Claritycodex.DTOs.MonthlyReport;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.Globalization;

namespace Claritycodex.Services
{
    public static class MonthlyReportPdfGenerator
    {
        private static readonly XColor Navy =
            XColor.FromArgb(25, 43, 72);

        private static readonly XColor Teal =
            XColor.FromArgb(24, 145, 145);

        private static readonly XColor Gold =
            XColor.FromArgb(207, 165, 72);

        private static readonly XColor LightBackground =
            XColor.FromArgb(244, 247, 250);

        private static readonly XColor TextColor =
            XColor.FromArgb(55, 65, 81);

        private static readonly XColor Muted =
            XColor.FromArgb(115, 125, 140);

        public static byte[] Generate(MonthlyReportDto report)
        {
            using var document = new PdfDocument();

            document.Info.Title =
                $"Academic Progress Report - {report.StudentName}";

            var titleFont =
                new XFont("Arial", 19, XFontStyleEx.Bold);

            var subtitleFont =
                new XFont("Arial", 9, XFontStyleEx.Regular);

            var headingFont =
                new XFont("Arial", 11, XFontStyleEx.Bold);

            var normalFont =
                new XFont("Arial", 9, XFontStyleEx.Regular);

            var smallFont =
                new XFont("Arial", 8, XFontStyleEx.Regular);

            var boldFont =
                new XFont("Arial", 9, XFontStyleEx.Bold);

            PdfPage page = null!;
            XGraphics gfx = null!;
            double y = 0;

            const double margin = 38;
            const double contentWidth = 519;

            void AddPage(bool firstPage)
            {
                gfx?.Dispose();

                page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;

                gfx = XGraphics.FromPdfPage(page);

                // HEADER BACKGROUND
                gfx.DrawRectangle(
                    new XSolidBrush(Navy),
                    0, 0, page.Width, 86);

                // INSTITUTE NAME
                gfx.DrawString(
                    "CLARITY CODEX",
                    titleFont,
                    XBrushes.White,
                    new XRect(margin, 20, 300, 28),
                    XStringFormats.TopLeft);

                // TAGLINE
                gfx.DrawString(
                    "LEARNING, DECODED",
                    subtitleFont,
                    new XSolidBrush(
                        XColor.FromArgb(220, 225, 235)),
                    new XRect(margin + 2, 51, 300, 18),
                    XStringFormats.TopLeft);

                // GOLD HEADER ACCENT
                gfx.DrawRectangle(
                    new XSolidBrush(Gold),
                    page.Width - 105, 0, 105, 5);

                if (firstPage)
                {
                    // REPORT TITLE
                    gfx.DrawString(
                        "ACADEMIC PROGRESS REPORT",
                        headingFont,
                        XBrushes.White,
                        new XRect(
                            page.Width - 220,
                            35,
                            180,
                            20),
                        XStringFormats.TopLeft);

                    // PUBLISHED DATE - TOP RIGHT
                    string publishedDate =
                        $"Published: {report.PublishedAt:dd MMM yyyy}";

                    gfx.DrawString(
                        publishedDate,
                        smallFont,
                        XBrushes.White,
                        new XRect(
                            page.Width - 190,
                            62,
                            150,
                            15),
                        XStringFormats.TopRight);

                    y = 105;
                }
                else
                {
                    gfx.DrawString(
                        "ACADEMIC PROGRESS REPORT - CONTINUED",
                        smallFont,
                        XBrushes.White,
                        new XRect(
                            page.Width - 240,
                            35,
                            200,
                            20),
                        XStringFormats.TopLeft);

                    y = 105;
                }
            }

            void EnsureSpace(double requiredHeight)
            {
                if (y + requiredHeight > page.Height - 48)
                {
                    AddPage(false);
                }
            }

            void DrawSection(string heading)
            {
                EnsureSpace(38);

                gfx.DrawRectangle(
                    new XSolidBrush(LightBackground),
                    margin, y, contentWidth, 27);

                gfx.DrawRectangle(
                    new XSolidBrush(Teal),
                    margin, y, 4, 27);

                gfx.DrawString(
                    heading.ToUpperInvariant(),
                    headingFont,
                    new XSolidBrush(Navy),
                    new XRect(
                        margin + 13,
                        y + 6,
                        contentWidth - 20,
                        18),
                    XStringFormats.TopLeft);

                y += 36;
            }

            double DrawWrappedText(
                string text,
                XFont font,
                XBrush brush,
                double x,
                double startY,
                double width)
            {
                string[] words = (text ?? string.Empty)
                    .Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries);

                string line = string.Empty;
                double currentY = startY;

                const double lineHeight = 14;

                foreach (string word in words)
                {
                    string testLine =
                        string.IsNullOrEmpty(line)
                            ? word
                            : line + " " + word;

                    if (gfx.MeasureString(testLine, font).Width > width
                        && !string.IsNullOrEmpty(line))
                    {
                        gfx.DrawString(
                            line,
                            font,
                            brush,
                            new XRect(
                                x,
                                currentY,
                                width,
                                lineHeight),
                            XStringFormats.TopLeft);

                        currentY += lineHeight;
                        line = word;
                    }
                    else
                    {
                        line = testLine;
                    }
                }

                if (!string.IsNullOrEmpty(line))
                {
                    gfx.DrawString(
                        line,
                        font,
                        brush,
                        new XRect(
                            x,
                            currentY,
                            width,
                            lineHeight),
                        XStringFormats.TopLeft);

                    currentY += lineHeight;
                }

                return currentY;
            }

            void DrawMetricCard(
                double x,
                string label,
                string value,
                XColor accent)
            {
                gfx.DrawRectangle(
                    new XSolidBrush(LightBackground),
                    x, y, 165, 65);

                gfx.DrawRectangle(
                    new XSolidBrush(accent),
                    x, y, 4, 65);

                gfx.DrawString(
                    label,
                    smallFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        x + 12,
                        y + 12,
                        145,
                        15),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    value,
                    new XFont(
                        "Arial",
                        15,
                        XFontStyleEx.Bold),
                    new XSolidBrush(Navy),
                    new XRect(
                        x + 12,
                        y + 32,
                        145,
                        22),
                    XStringFormats.TopLeft);
            }

            // ==========================================
            // PAGE 1 HEADER
            // ==========================================

            AddPage(true);

            // ==========================================
            // STUDENT DETAILS
            // ==========================================

            gfx.DrawRectangle(
                new XSolidBrush(LightBackground),
                margin, y, contentWidth, 66);

            gfx.DrawString(
                report.StudentName,
                new XFont(
                    "Arial",
                    14,
                    XFontStyleEx.Bold),
                new XSolidBrush(Navy),
                new XRect(
                    margin + 14,
                    y + 10,
                    300,
                    22),
                XStringFormats.TopLeft);

            gfx.DrawString(
                $"Student Code: {report.StudentCode}",
                normalFont,
                new XSolidBrush(TextColor),
                new XRect(
                    margin + 14,
                    y + 37,
                    230,
                    16),
                XStringFormats.TopLeft);

            gfx.DrawString(
                $"Class: {report.Class}",
                normalFont,
                new XSolidBrush(TextColor),
                new XRect(
                    margin + 280,
                    y + 37,
                    190,
                    16),
                XStringFormats.TopLeft);

            y += 78;

            string monthName =
                CultureInfo.CurrentCulture
                    .DateTimeFormat.GetMonthName(report.Month);

            gfx.DrawString(
                $"REPORT PERIOD: {monthName.ToUpper()} {report.Year}",
                boldFont,
                new XSolidBrush(Teal),
                new XRect(
                    margin,
                    y,
                    contentWidth,
                    18),
                XStringFormats.TopLeft);

            y += 27;

            // ==========================================
            // PERFORMANCE OVERVIEW
            // ==========================================

            DrawSection("Performance Overview");

            EnsureSpace(75);

            DrawMetricCard(
                margin,
                "ATTENDANCE",
                $"{report.Attendance.AttendancePercentage:N1}%",
                Teal);

            DrawMetricCard(
                margin + 177,
                "TESTS COMPLETED",
                report.TestResults.Count.ToString(),
                Gold);

            DrawMetricCard(
                margin + 354,
                "FEE PENDING",
                $"Rs. {report.PendingAmount:N0}",
                Navy);

            y += 79;

            // ==========================================
            // ATTENDANCE SUMMARY
            // ==========================================

            DrawSection("Attendance Summary");

            string[,] attendanceRows =
            {
                { "Total Days", report.Attendance.TotalDays.ToString() },
                { "Present", report.Attendance.Present.ToString() },
                { "Absent", report.Attendance.Absent.ToString() },
                { "Excused Absent", report.Attendance.AbsentExcused.ToString() },
                { "Late", report.Attendance.Late.ToString() },
                { "Leave", report.Attendance.Leave.ToString() },
                { "Holiday", report.Attendance.Holiday.ToString() }
            };

            for (int i = 0;
                i < attendanceRows.GetLength(0);
                i++)
            {
                EnsureSpace(23);

                double rowY = y;

                if (i % 2 == 0)
                {
                    gfx.DrawRectangle(
                        new XSolidBrush(LightBackground),
                        margin, rowY, contentWidth, 22);
                }

                gfx.DrawString(
                    attendanceRows[i, 0],
                    normalFont,
                    new XSolidBrush(TextColor),
                    new XRect(
                        margin + 10,
                        rowY + 4,
                        300,
                        15),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    attendanceRows[i, 1],
                    boldFont,
                    new XSolidBrush(Navy),
                    new XRect(
                        margin + 400,
                        rowY + 4,
                        100,
                        15),
                    XStringFormats.TopLeft);

                y += 23;
            }

            y += 12;

            // ==========================================
            // ACADEMIC PERFORMANCE
            // ==========================================

            DrawSection("Academic Performance");

            if (report.TestResults.Count == 0)
            {
                EnsureSpace(25);

                gfx.DrawString(
                    "No test records available for this month.",
                    normalFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        margin,
                        y,
                        contentWidth,
                        20),
                    XStringFormats.TopLeft);

                y += 25;
            }

            foreach (var test in report.TestResults)
            {
                EnsureSpace(66);

                gfx.DrawRectangle(
                    new XSolidBrush(LightBackground),
                    margin, y, contentWidth, 59);

                gfx.DrawString(
                    test.TestName,
                    boldFont,
                    new XSolidBrush(Navy),
                    new XRect(
                        margin + 12,
                        y + 8,
                        300,
                        16),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    test.Subject,
                    smallFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        margin + 12,
                        y + 30,
                        200,
                        15),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    $"{test.ObtainedMarks:N1} / {test.MaximumMarks:N1}",
                    boldFont,
                    new XSolidBrush(Teal),
                    new XRect(
                        margin + 340,
                        y + 8,
                        160,
                        16),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    $"{test.Percentage:N1}%   |   Grade: {test.Grade}",
                    smallFont,
                    new XSolidBrush(TextColor),
                    new XRect(
                        margin + 300,
                        y + 30,
                        200,
                        15),
                    XStringFormats.TopLeft);

                y += 65;
            }

            y += 8;

            // ==========================================
            // FEE PAYMENT SUMMARY
            // ==========================================

            DrawSection("Fee Payment Summary");

            EnsureSpace(80);

            string[] feeLabels =
            {
                "TOTAL FEES",
                "TOTAL PAID",
                "PENDING"
            };

            decimal[] feeValues =
            {
                report.TotalFees,
                report.TotalPaid,
                report.PendingAmount
            };

            XColor[] feeColors =
            {
                Navy,
                Teal,
                Gold
            };

            for (int i = 0; i < 3; i++)
            {
                double x = margin + (i * 177);

                gfx.DrawRectangle(
                    new XSolidBrush(LightBackground),
                    x, y, 165, 67);

                gfx.DrawString(
                    feeLabels[i],
                    smallFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        x + 10,
                        y + 11,
                        145,
                        15),
                    XStringFormats.TopLeft);

                gfx.DrawString(
                    $"Rs. {feeValues[i]:N2}",
                    new XFont(
                        "Arial",
                        12,
                        XFontStyleEx.Bold),
                    new XSolidBrush(feeColors[i]),
                    new XRect(
                        x + 10,
                        y + 34,
                        145,
                        20),
                    XStringFormats.TopLeft);
            }

            y += 82;

            // ==========================================
            // TEACHER REMARKS
            // ==========================================

            DrawSection("Teacher Remarks");

            if (report.TeacherRemarks.Count == 0)
            {
                EnsureSpace(25);

                gfx.DrawString(
                    "No teacher remarks available.",
                    normalFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        margin,
                        y,
                        contentWidth,
                        18),
                    XStringFormats.TopLeft);

                y += 23;
            }

            foreach (string remark in report.TeacherRemarks)
            {
                double estimatedHeight =
                    Math.Max(
                        35,
                        Math.Ceiling(
                            gfx.MeasureString(
                                remark,
                                normalFont).Width /
                            (contentWidth - 30)) * 18 + 15);

                EnsureSpace(estimatedHeight);

                gfx.DrawRectangle(
                    new XSolidBrush(LightBackground),
                    margin, y, contentWidth, estimatedHeight);

                gfx.DrawRectangle(
                    new XSolidBrush(Gold),
                    margin, y, 3, estimatedHeight);

                double remarkEndY = DrawWrappedText(
                    remark,
                    normalFont,
                    new XSolidBrush(TextColor),
                    margin + 12,
                    y + 10,
                    contentWidth - 25);

                y = Math.Max(
                    y + estimatedHeight,
                    remarkEndY + 5);
            }

            // ==========================================
            // FOOTER ON EVERY PAGE
            // ==========================================

            gfx.Dispose();

            for (int i = 0;
                i < document.Pages.Count;
                i++)
            {
                var footerGraphics =
                    XGraphics.FromPdfPage(document.Pages[i]);

                footerGraphics.DrawLine(
                    new XPen(Gold, 1),
                    margin,
                    document.Pages[i].Height - 38,
                    document.Pages[i].Width - margin,
                    document.Pages[i].Height - 38);

                footerGraphics.DrawString(
                    "CLARITY CODEX | Academic Progress Report",
                    smallFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        margin,
                        document.Pages[i].Height - 30,
                        350,
                        15),
                    XStringFormats.TopLeft);

                footerGraphics.DrawString(
                    $"Page {i + 1} of {document.Pages.Count}",
                    smallFont,
                    new XSolidBrush(Muted),
                    new XRect(
                        document.Pages[i].Width - 110,
                        document.Pages[i].Height - 30,
                        75,
                        15),
                    XStringFormats.TopLeft);

                footerGraphics.Dispose();
            }

            using var stream = new MemoryStream();

            document.Save(stream, false);

            return stream.ToArray();
        }
    }
}
