using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PipelineDss.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class RemoveInspectionSourceFileName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SourceFileName",
                table: "Inspections");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SourceFileName",
                table: "Inspections",
                type: "TEXT",
                maxLength: 255,
                nullable: true);
        }
    }
}
