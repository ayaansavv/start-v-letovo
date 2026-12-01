using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TeamProject.Migrations
{
    /// <inheritdoc />
    public partial class AddMyTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nickname = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    grade = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_students", x => x.id);
                    table.CheckConstraint("ck_students_grade", "grade BETWEEN 7 AND 11");
                });

            migrationBuilder.CreateTable(
                name: "topics",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    subject = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    grade = table.Column<short>(type: "smallint", nullable: false),
                    semester = table.Column<short>(type: "smallint", nullable: false),
                    title = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    summary = table.Column<string>(type: "text", nullable: true),
                    read_more_url = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    sort_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_topics", x => x.id);
                    table.CheckConstraint("ck_topics_grade", "grade BETWEEN 7 AND 11");
                    table.CheckConstraint("ck_topics_semester", "semester IN (1, 2)");
                    table.CheckConstraint("ck_topics_sort_order", "sort_order > 0");
                    table.CheckConstraint("ck_topics_subject", "subject IN ('Математика', 'Геометрия')");
                });

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    topic_id = table.Column<int>(type: "integer", nullable: false),
                    question_text = table.Column<string>(type: "text", nullable: false),
                    correct_answer = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sort_order = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.CheckConstraint("ck_questions_sort_order", "sort_order > 0");
                    table.ForeignKey(
                        name: "fk_questions_topics_topic_id",
                        column: x => x.topic_id,
                        principalTable: "topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "topic_progress",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    student_id = table.Column<int>(type: "integer", nullable: false),
                    topic_id = table.Column<int>(type: "integer", nullable: false),
                    correct_count = table.Column<short>(type: "smallint", nullable: false),
                    total_count = table.Column<short>(type: "smallint", nullable: false),
                    checked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_topic_progress", x => x.id);
                    table.CheckConstraint("ck_topic_progress_correct", "correct_count >= 0");
                    table.CheckConstraint("ck_topic_progress_correct_le_total", "correct_count <= total_count");
                    table.CheckConstraint("ck_topic_progress_total", "total_count > 0");
                    table.ForeignKey(
                        name: "fk_topic_progress_students_student_id",
                        column: x => x.student_id,
                        principalTable: "students",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_topic_progress_topics_topic_id",
                        column: x => x.topic_id,
                        principalTable: "topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_questions_topic_id_sort_order",
                table: "questions",
                columns: new[] { "topic_id", "sort_order" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_students_nickname",
                table: "students",
                column: "nickname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_topic_progress_student_id_topic_id",
                table: "topic_progress",
                columns: new[] { "student_id", "topic_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_topic_progress_topic_id",
                table: "topic_progress",
                column: "topic_id");

            migrationBuilder.CreateIndex(
                name: "ix_topics_subject_grade_title",
                table: "topics",
                columns: new[] { "subject", "grade", "title" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "topic_progress");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "topics");
        }
    }
}
