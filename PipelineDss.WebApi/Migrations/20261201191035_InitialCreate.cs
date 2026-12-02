using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PipelineDss.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Inspections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    InspectionDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    SourceFileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    IsSynthetic = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PipeSections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StartDistanceM = table.Column<double>(type: "REAL", nullable: false),
                    EndDistanceM = table.Column<double>(type: "REAL", nullable: false),
                    OuterDiameterMm = table.Column<double>(type: "REAL", nullable: true),
                    NominalThicknessMm = table.Column<double>(type: "REAL", nullable: true),
                    CommissioningDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    IsSynthetic = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PipeSections", x => x.Id);
                    table.CheckConstraint("CK_PipeSection_Diameter", "OuterDiameterMm IS NULL OR OuterDiameterMm > 0");
                    table.CheckConstraint("CK_PipeSection_Distances", "StartDistanceM >= 0 AND EndDistanceM > StartDistanceM");
                    table.CheckConstraint("CK_PipeSection_Thickness", "NominalThicknessMm IS NULL OR NominalThicknessMm > 0");
                });

            migrationBuilder.CreateTable(
                name: "ThicknessMeasurements",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InspectionId = table.Column<int>(type: "INTEGER", nullable: false),
                    PipeSectionId = table.Column<int>(type: "INTEGER", nullable: true),
                    SensorNumber = table.Column<int>(type: "INTEGER", nullable: false),
                    DistanceM = table.Column<double>(type: "REAL", nullable: false),
                    ThicknessMm = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThicknessMeasurements", x => x.Id);
                    table.CheckConstraint("CK_Measurement_Values", "SensorNumber >= 0 AND DistanceM >= 0 AND ThicknessMm >= 0");
                    table.ForeignKey(
                        name: "FK_ThicknessMeasurements_Inspections_InspectionId",
                        column: x => x.InspectionId,
                        principalTable: "Inspections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThicknessMeasurements_PipeSections_PipeSectionId",
                        column: x => x.PipeSectionId,
                        principalTable: "PipeSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PipeSections_Code",
                table: "PipeSections",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThicknessMeasurements_InspectionId_DistanceM_SensorNumber",
                table: "ThicknessMeasurements",
                columns: new[] { "InspectionId", "DistanceM", "SensorNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThicknessMeasurements_InspectionId_PipeSectionId",
                table: "ThicknessMeasurements",
                columns: new[] { "InspectionId", "PipeSectionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ThicknessMeasurements_PipeSectionId",
                table: "ThicknessMeasurements",
                column: "PipeSectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThicknessMeasurements");

            migrationBuilder.DropTable(
                name: "Inspections");

            migrationBuilder.DropTable(
                name: "PipeSections");
        }
    }
}
