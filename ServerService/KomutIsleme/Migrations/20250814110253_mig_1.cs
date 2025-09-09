using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KomutIsleme.Migrations
{
    /// <inheritdoc />
    public partial class mig_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Logo_Info",
                columns: table => new
                {
                    cus_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cus_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TCVKN = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logo_Info", x => x.cus_ID);
                });

            migrationBuilder.CreateTable(
                name: "query_table",
                columns: table => new
                {
                    query_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RaporName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_query_table", x => x.query_ID);
                });

            migrationBuilder.CreateTable(
                name: "LogoInfoquery_table",
                columns: table => new
                {
                    Customerscus_ID = table.Column<int>(type: "int", nullable: false),
                    Reportsquery_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogoInfoquery_table", x => new { x.Customerscus_ID, x.Reportsquery_ID });
                    table.ForeignKey(
                        name: "FK_LogoInfoquery_table_Logo_Info_Customerscus_ID",
                        column: x => x.Customerscus_ID,
                        principalTable: "Logo_Info",
                        principalColumn: "cus_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LogoInfoquery_table_query_table_Reportsquery_ID",
                        column: x => x.Reportsquery_ID,
                        principalTable: "query_table",
                        principalColumn: "query_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LogoInfoquery_table_Reportsquery_ID",
                table: "LogoInfoquery_table",
                column: "Reportsquery_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LogoInfoquery_table");

            migrationBuilder.DropTable(
                name: "Logo_Info");

            migrationBuilder.DropTable(
                name: "query_table");
        }
    }
}
