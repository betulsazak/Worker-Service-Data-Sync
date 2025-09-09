using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KomutIsleme.Migrations
{
    /// <inheritdoc />
    public partial class AddReportSqlColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReportSql",
                table: "query_table",
                type: "NVARCHAR(MAX)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReportSql",
                table: "query_table");
        }
    }
}
