using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using aitools.Models;
using System.Collections.Generic;

namespace aitools.Services
{
    public class PdfService
    {
        public PdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public byte[] GenerateAppointmentPdf(Patient appointment, string hospitalName, string hospitalAddress, string hospitalContact)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Header
                    page.Header().Column(column =>
                    {
                        column.Item().AlignCenter().Text(hospitalName)
                            .Bold().FontSize(20).FontColor(Colors.Blue.Darken3);

                        column.Item().AlignCenter().Text(hospitalAddress)
                            .FontSize(11).FontColor(Colors.Grey.Darken1);

                        column.Item().AlignCenter().Text($"Tel: {hospitalContact}")
                            .FontSize(11).FontColor(Colors.Grey.Darken1);

                        column.Item().PaddingBottom(10).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                    });

                    // Content
                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        // Appointment Details
                        column.Item().Text("MEDICAL APPOINTMENT REPORT").Bold().FontSize(16);
                        column.Item().PaddingBottom(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        // Patient Information
                        column.Item().Text("Patient Information:").Bold().FontSize(14);
                        column.Item().PaddingBottom(5);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Appointment ID:");
                            row.RelativeItem(2).Text($"{appointment.PatientId}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Patient Name:");
                            row.RelativeItem(2).Text($"{appointment.PatientName}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Age:");
                            row.RelativeItem(2).Text($"{appointment.PatientAge} years");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Mobile:");
                            row.RelativeItem(2).Text($"{appointment.MobileNumber}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Email:");
                            row.RelativeItem(2).Text($"{appointment.Email}");
                        });

                        column.Item().PaddingBottom(10);

                        // Appointment Information
                        column.Item().Text("Appointment Information:").Bold().FontSize(14);
                        column.Item().PaddingBottom(5);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Doctor:");
                            row.RelativeItem(2).Text($"{appointment.DoctorName}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Date:");
                            row.RelativeItem(2).Text($"{appointment.AppointmentDate:MMMM dd, yyyy}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Time:");
                            row.RelativeItem(2).Text($"{appointment.AppointmentTime:hh\\:mm} hrs");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Booked On:");
                            row.RelativeItem(2).Text($"{appointment.CreatedAt:MMMM dd, yyyy hh:mm tt}");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Status:");
                            row.RelativeItem(2).Text($"{appointment.Status}");
                        });

                        column.Item().PaddingVertical(10);

                        // Medical Measurements Section
                        column.Item().Text("MEDICAL MEASUREMENTS").Bold().FontSize(14);
                        column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Blood Pressure:");
                            row.RelativeItem(2).Text(string.IsNullOrEmpty(appointment.BloodPressure) ? "Not recorded" : appointment.BloodPressure);
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Temperature:");
                            row.RelativeItem(2).Text(appointment.Temperature.HasValue ? $"{appointment.Temperature} °C" : "Not recorded");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Blood Sugar:");
                            row.RelativeItem(2).Text(appointment.BloodSugar.HasValue ? $"{appointment.BloodSugar} mg/dL" : "Not recorded");
                        });

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Weight:");
                            row.RelativeItem(2).Text(appointment.Weight.HasValue ? $"{appointment.Weight} kg" : "Not recorded");
                        });

                        // Medical Notes Section
                        if (!string.IsNullOrEmpty(appointment.MedicalNotes))
                        {
                            column.Item().PaddingVertical(10);
                            column.Item().Text("MEDICAL NOTES & OBSERVATIONS").Bold().FontSize(14);
                            column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                            column.Item().Text(appointment.MedicalNotes);
                        }

                        column.Item().PaddingVertical(15);

                        // Doctor's Notes Section
                        column.Item().Text("DOCTOR'S HANDWRITTEN NOTES").Bold().FontSize(16);
                        column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        // Empty space for doctor's handwritten notes
                        column.Item().MinHeight(250).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10);

                        column.Item().PaddingTop(5).Text("Doctor's Signature: _________________________").Italic();
                        column.Item().Text("Date: ______________").Italic();

                        // Footer section with update information
                        if (!string.IsNullOrEmpty(appointment.LastUpdatedBy))
                        {
                            column.Item().PaddingVertical(10);
                            column.Item().Text("RECORD INFORMATION").Bold().FontSize(12);
                            column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text("Last Updated:");
                                row.RelativeItem(2).Text($"{appointment.LastUpdateTime:MMMM dd, yyyy hh:mm tt}");
                            });

                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text("Updated By:");
                                row.RelativeItem(2).Text(appointment.LastUpdatedBy);
                            });
                        }
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Generated on: ").FontColor(Colors.Grey.Medium);
                        text.Span($"{DateTime.Now:MMMM dd, yyyy hh:mm tt}").FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateAllAppointmentsPdf(List<Patient> appointments, string hospitalName, string hospitalAddress, string hospitalContact)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    // Header
                    page.Header().Column(column =>
                    {
                        column.Item().AlignCenter().Text(hospitalName)
                            .Bold().FontSize(18).FontColor(Colors.Blue.Darken3);

                        column.Item().AlignCenter().Text("ALL APPOINTMENTS MEDICAL REPORT")
                            .Bold().FontSize(14).FontColor(Colors.Blue.Darken2);

                        column.Item().AlignCenter().Text(hospitalAddress)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);

                        column.Item().AlignCenter().Text($"Tel: {hospitalContact}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);

                        column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                    });

                    // Content - Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(20); // ID
                            columns.RelativeColumn(1.5f);  // Name
                            columns.ConstantColumn(30); // Age
                            columns.RelativeColumn(1.5f);  // Doctor
                            columns.RelativeColumn(1.2f); // Date
                            columns.RelativeColumn(0.8f);  // Time
                            columns.RelativeColumn(1.2f); // BP
                            columns.RelativeColumn(1.2f); // Temp
                            columns.RelativeColumn(1.2f); // Sugar
                            columns.RelativeColumn(1.2f); // Weight
                            columns.RelativeColumn(1.2f); // Status
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            header.Cell().Text("ID").Bold().FontSize(8);
                            header.Cell().Text("Name").Bold().FontSize(8);
                            header.Cell().Text("Age").Bold().FontSize(8);
                            header.Cell().Text("Doctor").Bold().FontSize(8);
                            header.Cell().Text("Date").Bold().FontSize(8);
                            header.Cell().Text("Time").Bold().FontSize(8);
                            header.Cell().Text("BP").Bold().FontSize(8);
                            header.Cell().Text("Temp").Bold().FontSize(8);
                            header.Cell().Text("Sugar").Bold().FontSize(8);
                            header.Cell().Text("Weight").Bold().FontSize(8);
                            header.Cell().Text("Status").Bold().FontSize(8);

                            header.Cell().ColumnSpan(11).PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);
                        });

                        // Table Rows
                        foreach (var appointment in appointments)
                        {
                            table.Cell().Text(appointment.PatientId).FontSize(8);
                            table.Cell().Text(appointment.PatientName).FontSize(8);
                            table.Cell().Text(appointment.PatientAge).FontSize(8);
                            table.Cell().Text(appointment.DoctorName).FontSize(8);
                            table.Cell().Text(appointment.AppointmentDate.ToString("MMM dd")).FontSize(8);
                            table.Cell().Text(appointment.AppointmentTime.ToString("hh\\:mm")).FontSize(8);
                            table.Cell().Text(string.IsNullOrEmpty(appointment.BloodPressure) ? "-" : appointment.BloodPressure).FontSize(8);
                            table.Cell().Text(appointment.Temperature.HasValue ? appointment.Temperature.ToString() : "-").FontSize(8);
                            table.Cell().Text(appointment.BloodSugar.HasValue ? appointment.BloodSugar.ToString() : "-").FontSize(8);
                            table.Cell().Text(appointment.Weight.HasValue ? appointment.Weight.ToString() : "-").FontSize(8);

                            // Color code status
                            var statusCell = table.Cell();
                            var statusText = appointment.Status.Length > 10 ? appointment.Status.Substring(0, 10) + "..." : appointment.Status;

                            if (appointment.Status == "Completed")
                                statusCell.Text(statusText).FontColor(Colors.Green.Darken3).FontSize(8);
                            else if (appointment.Status == "Cancelled")
                                statusCell.Text(statusText).FontColor(Colors.Red.Darken3).FontSize(8);
                            else
                                statusCell.Text(statusText).FontSize(8);
                        }
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Total Appointments: ").Bold().FontSize(9);
                        text.Span($"{appointments.Count}").Bold().FontColor(Colors.Blue.Darken2).FontSize(9);
                        text.Span("  |  Generated on: ").FontColor(Colors.Grey.Medium).FontSize(9);
                        text.Span($"{DateTime.Now:MMMM dd, yyyy hh:mm tt}").FontColor(Colors.Grey.Darken1).FontSize(9);
                    });
                });
            });

            return document.GeneratePdf();
        }

        public byte[] GenerateDoctorAppointmentsPdf(List<Patient> appointments, string doctorName, string hospitalName, string hospitalAddress, string hospitalContact)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header().Column(column =>
                    {
                        column.Item().AlignCenter().Text(hospitalName)
                            .Bold().FontSize(18).FontColor(Colors.Blue.Darken3);

                        column.Item().AlignCenter().Text($"Dr. {doctorName} - Patient Appointments")
                            .Bold().FontSize(14).FontColor(Colors.Blue.Darken2);

                        column.Item().AlignCenter().Text(hospitalAddress)
                            .FontSize(9).FontColor(Colors.Grey.Darken1);

                        column.Item().AlignCenter().Text($"Tel: {hospitalContact}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);

                        column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(Colors.Blue.Medium);
                    });

                    // Summary Statistics
                    page.Content().Column(column =>
                    {
                        column.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Total Patients: {appointments.Count}").Bold();
                            row.RelativeItem().AlignRight().Text($"{DateTime.Now:MMMM dd, yyyy}").Italic();
                        });

                        // Medical Summary
                        var bpRecorded = appointments.Count(a => !string.IsNullOrEmpty(a.BloodPressure));
                        var tempRecorded = appointments.Count(a => a.Temperature.HasValue);
                        var sugarRecorded = appointments.Count(a => a.BloodSugar.HasValue);
                        var weightRecorded = appointments.Count(a => a.Weight.HasValue);

                        column.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Text("Medical Data Completion:").Bold();
                            row.RelativeItem().Text($"BP: {bpRecorded}/{appointments.Count}").FontSize(9);
                            row.RelativeItem().Text($"Temp: {tempRecorded}/{appointments.Count}").FontSize(9);
                            row.RelativeItem().Text($"Sugar: {sugarRecorded}/{appointments.Count}").FontSize(9);
                            row.RelativeItem().Text($"Weight: {weightRecorded}/{appointments.Count}").FontSize(9);
                        });
                    });

                    // Table
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25); // ID
                            columns.RelativeColumn(2);  // Name
                            columns.ConstantColumn(35); // Age
                            columns.RelativeColumn(1.5f); // Date
                            columns.RelativeColumn(1);  // Time
                            columns.RelativeColumn(1);  // BP
                            columns.RelativeColumn(1);  // Temp
                            columns.RelativeColumn(1);  // Status
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            header.Cell().Text("ID").Bold();
                            header.Cell().Text("Patient Name").Bold();
                            header.Cell().Text("Age").Bold();
                            header.Cell().Text("Date").Bold();
                            header.Cell().Text("Time").Bold();
                            header.Cell().Text("BP").Bold();
                            header.Cell().Text("Temp").Bold();
                            header.Cell().Text("Status").Bold();
                        });

                        // Table Rows
                        foreach (var appointment in appointments)
                        {
                            table.Cell().Text(appointment.PatientId);
                            table.Cell().Text(appointment.PatientName);
                            table.Cell().Text(appointment.PatientAge);
                            table.Cell().Text(appointment.AppointmentDate.ToString("MMM dd"));
                            table.Cell().Text(appointment.AppointmentTime.ToString("hh\\:mm"));
                            table.Cell().Text(string.IsNullOrEmpty(appointment.BloodPressure) ? "-" : appointment.BloodPressure);
                            table.Cell().Text(appointment.Temperature.HasValue ? appointment.Temperature.ToString() : "-");

                            var statusCell = table.Cell();
                            if (appointment.Status == "Completed")
                                statusCell.Text(appointment.Status).FontColor(Colors.Green.Darken3);
                            else if (appointment.Status == "Cancelled")
                                statusCell.Text(appointment.Status).FontColor(Colors.Red.Darken3);
                            else
                                statusCell.Text(appointment.Status);
                        }
                    });

                    // Footer
                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Report for Dr. ").FontSize(9);
                        text.Span(doctorName).Bold().FontSize(9);
                        text.Span(" | Generated on: ").FontSize(9);
                        text.Span($"{DateTime.Now:MMMM dd, yyyy hh:mm tt}").FontSize(9);
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}