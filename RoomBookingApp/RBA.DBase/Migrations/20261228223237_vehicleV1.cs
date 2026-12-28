using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RBA.DBase.Migrations;

/// <inheritdoc />
public partial class _20261228223237_vehicleV1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "VehicleInsuranceModel",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InsuranceProvider = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsurancePolicyNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                InsuranceCoverageDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceCity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                InsuranceStatus = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VehicleInsuranceModel", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Vehicles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Year = table.Column<int>(type: "int", nullable: false),
                Color = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LicensePlate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                VIN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                EngineType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                TransmissionType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FuelType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Mileage = table.Column<int>(type: "int", nullable: false),
                RegistrationState = table.Column<string>(type: "nvarchar(max)", nullable: true),
                RegistrationExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                InsuranceId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehicles", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vehicles_VehicleInsuranceModel_InsuranceId",
                    column: x => x.InsuranceId,
                    principalTable: "VehicleInsuranceModel",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateIndex(
            name: "IX_Vehicles_InsuranceId",
            table: "Vehicles",
            column: "InsuranceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Vehicles");

        migrationBuilder.DropTable(
            name: "VehicleInsuranceModel");
    }
}
