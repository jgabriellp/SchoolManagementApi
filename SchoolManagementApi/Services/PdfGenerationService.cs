using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SchoolManagementApi.DTOs.Attendance;
using SchoolManagementApi.DTOs.Grade;
using SchoolManagementApi.DTOs.Report;
using SchoolManagementApi.Models.Enums;

namespace SchoolManagementApi.Services;

public class PdfGenerationService
{
    public byte[] GenerateAttendanceSheet(AttendanceGridResponse grid)
    {
        var daysInMonth = DateTime.DaysInMonth(grid.Year, grid.Month);
        var monthName = new DateTime(grid.Year, grid.Month, 1).ToString("MMMM yyyy",
            new System.Globalization.CultureInfo("pt-BR"));

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header().Text(text =>
                {
                    text.AlignCenter();
                    text.Line($"FOLHA DE FREQUÊNCIA - {grid.ClassName}").Bold().FontSize(12);
                    text.Line($"{monthName.ToUpper()}").FontSize(10);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    // Define columns: Nº, Aluno, Day1..DayN, F, P, FJ
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(20); // Nº
                        columns.RelativeColumn(3); // Nome
                        for (int i = 0; i < daysInMonth; i++)
                            columns.ConstantColumn(16);
                        columns.ConstantColumn(20); // F
                        columns.ConstantColumn(20); // P
                        columns.ConstantColumn(20); // FJ
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Border(0.5f).AlignCenter().Text("Nº").Bold();
                        header.Cell().Border(0.5f).PaddingLeft(3).Text("ALUNO").Bold();
                        for (int d = 1; d <= daysInMonth; d++)
                            header.Cell().Border(0.5f).AlignCenter().Text(d.ToString()).Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("F").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("P").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("FJ").Bold();
                    });

                    // Data rows
                    int rowNum = 1;
                    foreach (var student in grid.Students)
                    {
                        table.Cell().Border(0.5f).AlignCenter().Text(rowNum.ToString());
                        table.Cell().Border(0.5f).PaddingLeft(3).Text(student.StudentName);

                        for (int d = 1; d <= daysInMonth; d++)
                        {
                            var cell = table.Cell().Border(0.5f).AlignCenter();
                            if (student.Days.TryGetValue(d.ToString(), out var status))
                            {
                                var symbol = status switch
                                {
                                    AttendanceStatus.Present => "C",
                                    AttendanceStatus.Absent => "F",
                                    AttendanceStatus.Justified => "FJ",
                                    _ => ""
                                };
                                cell.Text(symbol);
                            }
                        }

                        table.Cell().Border(0.5f).AlignCenter().Text(student.TotalAbsences.ToString());
                        table.Cell().Border(0.5f).AlignCenter().Text(student.TotalPresences.ToString());
                        table.Cell().Border(0.5f).AlignCenter().Text(student.TotalJustified.ToString());
                        rowNum++;
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateGradeSheet(GradeSheetResponse sheet)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header().Text(text =>
                {
                    text.AlignCenter();
                    text.Line($"MAPA DE NOTAS - {sheet.ClassName}").Bold().FontSize(12);
                    text.Line($"Disciplina: {sheet.SubjectName}").FontSize(10);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    // Columns: Nº, Aluno, Unit1..UnitN, MS1, MS2, MA, Rec, MF
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(20); // Nº
                        columns.RelativeColumn(3); // Nome
                        for (int i = 0; i < sheet.TotalUnits; i++)
                            columns.ConstantColumn(28);
                        columns.ConstantColumn(28); // MS1
                        columns.ConstantColumn(28); // MS2
                        columns.ConstantColumn(28); // MA
                        columns.ConstantColumn(28); // Rec
                        columns.ConstantColumn(28); // MF
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Border(0.5f).AlignCenter().Text("Nº").Bold();
                        header.Cell().Border(0.5f).PaddingLeft(3).Text("ALUNO").Bold();
                        for (int u = 1; u <= sheet.TotalUnits; u++)
                            header.Cell().Border(0.5f).AlignCenter().Text($"U{u}").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("MS1").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("MS2").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("MA").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("Rec").Bold();
                        header.Cell().Border(0.5f).AlignCenter().Text("MF").Bold();
                    });

                    int rowNum = 1;
                    foreach (var student in sheet.Students)
                    {
                        table.Cell().Border(0.5f).AlignCenter().Text(rowNum.ToString());
                        table.Cell().Border(0.5f).PaddingLeft(3).Text(student.StudentName);

                        for (int u = 1; u <= sheet.TotalUnits; u++)
                        {
                            var cell = table.Cell().Border(0.5f).AlignCenter();
                            if (student.UnitGrades.TryGetValue(u.ToString(), out var grade))
                                cell.Text(grade.ToString("0.0"));
                        }

                        table.Cell().Border(0.5f).AlignCenter()
                            .Text(student.Semester1Average?.ToString("0.0") ?? "");
                        table.Cell().Border(0.5f).AlignCenter()
                            .Text(student.Semester2Average?.ToString("0.0") ?? "");
                        table.Cell().Border(0.5f).AlignCenter()
                            .Text(student.AnnualAverage?.ToString("0.0") ?? "");
                        table.Cell().Border(0.5f).AlignCenter()
                            .Text(student.RecoveryGrade?.ToString("0.0") ?? "");
                        table.Cell().Border(0.5f).AlignCenter()
                            .Text(student.FinalGrade?.ToString("0.0") ?? "");
                        rowNum++;
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateDevelopmentReport(List<DevelopmentReportResponse> reports, string className)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Text(text =>
                {
                    text.AlignCenter();
                    text.Line($"PARECER DESCRITIVO - {className}").Bold().FontSize(14);
                });

                page.Content().PaddingVertical(10).Column(column =>
                {
                    foreach (var report in reports)
                    {
                        column.Item().PaddingBottom(15).Border(1).Padding(10).Column(inner =>
                        {
                            inner.Item().Text($"Aluno: {report.StudentName}").Bold().FontSize(11);
                            inner.Item().Text($"Bimestre: {report.Bimester}").FontSize(10);
                            inner.Item().PaddingTop(8).Text(report.ReportText);

                            if (report.Signatures.Any())
                            {
                                inner.Item().PaddingTop(10).Text("Assinaturas:").Bold().FontSize(9);
                                foreach (var sig in report.Signatures)
                                {
                                    inner.Item().Text($"  {sig.Role}: {sig.SignedBy} - {sig.SignedAt:dd/MM/yyyy}").FontSize(9);
                                }
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }

    public byte[] GenerateFullDiary(
        AttendanceGridResponse attendance,
        GradeSheetResponse? grades,
        List<DevelopmentReportResponse>? reports,
        string className)
    {
        var document = Document.Create(container =>
        {
            // Attendance page
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(20);
                page.DefaultTextStyle(x => x.FontSize(8));

                page.Header().Text(text =>
                {
                    text.AlignCenter();
                    text.Line($"DIÁRIO DE CLASSE - {className}").Bold().FontSize(14);
                    text.Line("FREQUÊNCIA").FontSize(10);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Item().Text($"Mês: {attendance.Month:00}/{attendance.Year}").FontSize(9);
                    col.Item().PaddingTop(5).Text($"Total de alunos: {attendance.Students.Count}").FontSize(9);
                });
            });

            // Grades page (if Fundamental)
            if (grades != null)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(8));

                    page.Header().Text(text =>
                    {
                        text.AlignCenter();
                        text.Line($"DIÁRIO DE CLASSE - {className}").Bold().FontSize(14);
                        text.Line($"NOTAS - {grades.SubjectName}").FontSize(10);
                    });

                    page.Content().PaddingVertical(10).Text("Ver mapa de notas detalhado.");
                });
            }

            // Reports page (if Infantil)
            if (reports != null && reports.Any())
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Text(text =>
                    {
                        text.AlignCenter();
                        text.Line($"DIÁRIO DE CLASSE - {className}").Bold().FontSize(14);
                        text.Line("PARECERES DESCRITIVOS").FontSize(10);
                    });

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        foreach (var report in reports)
                        {
                            column.Item().PaddingBottom(10).Border(0.5f).Padding(8).Column(inner =>
                            {
                                inner.Item().Text($"Aluno: {report.StudentName}").Bold();
                                inner.Item().Text($"Bimestre: {report.Bimester}");
                                inner.Item().PaddingTop(5).Text(report.ReportText);
                            });
                        }
                    });
                });
            }
        });

        return document.GeneratePdf();
    }
}
