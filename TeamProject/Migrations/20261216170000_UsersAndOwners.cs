using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TeamProject.Migrations
{
    public partial class UsersAndOwners : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "owner_user_id",
                table: "topics",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "user_id",
                table: "students",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_topics_owner_user_id",
                table: "topics",
                column: "owner_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_students_user_id",
                table: "students",
                column: "user_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_students_asp_net_users_user_id",
                table: "students",
                column: "user_id",
                principalTable: "asp_net_users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_topics_asp_net_users_owner_user_id",
                table: "topics",
                column: "owner_user_id",
                principalTable: "asp_net_users",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_students_asp_net_users_user_id",
                table: "students");

            migrationBuilder.DropForeignKey(
                name: "fk_topics_asp_net_users_owner_user_id",
                table: "topics");

            migrationBuilder.DropIndex(
                name: "ix_topics_owner_user_id",
                table: "topics");

            migrationBuilder.DropIndex(
                name: "ix_students_user_id",
                table: "students");

            migrationBuilder.DropColumn(
                name: "owner_user_id",
                table: "topics");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "students");
        }
    }
}
