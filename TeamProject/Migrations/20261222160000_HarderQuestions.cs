using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamProject.Migrations
{
    public partial class HarderQuestions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM questions");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
