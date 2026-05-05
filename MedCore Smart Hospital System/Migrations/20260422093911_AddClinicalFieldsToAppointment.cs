using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedCore_Smart_Hospital_System.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicalFieldsToAppointment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiagnosisSummary",
                table: "Appointments",
                type: "nvarchar(1500)",
                maxLength: 1500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiagnosisTitle",
                table: "Appointments",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoctorNotes",
                table: "Appointments",
                type: "nvarchar(3000)",
                maxLength: 3000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FollowUpDate",
                table: "Appointments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TreatmentPlan",
                table: "Appointments",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiagnosisSummary",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "DiagnosisTitle",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "DoctorNotes",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "FollowUpDate",
                table: "Appointments");

            migrationBuilder.DropColumn(
                name: "TreatmentPlan",
                table: "Appointments");
        }
    }
}
