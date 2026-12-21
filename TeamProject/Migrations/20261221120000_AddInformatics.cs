using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamProject.Migrations
{
    public partial class AddInformatics : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_topics_subject",
                table: "topics");

            migrationBuilder.AddCheckConstraint(
                name: "ck_topics_subject",
                table: "topics",
                sql: "subject IN ('Математика', 'Геометрия', 'Информатика')");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM topics WHERE subject = 'Информатика'");

            migrationBuilder.DropCheckConstraint(
                name: "ck_topics_subject",
                table: "topics");

            migrationBuilder.AddCheckConstraint(
                name: "ck_topics_subject",
                table: "topics",
                sql: "subject IN ('Математика', 'Геометрия')");
        }
    }
}
