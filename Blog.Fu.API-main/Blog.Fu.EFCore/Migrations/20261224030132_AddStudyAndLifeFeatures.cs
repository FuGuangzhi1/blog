using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Blog.Fu.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddStudyAndLifeFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Analysis",
                table: "ExamQuestion",
                type: "TEXT",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Difficulty",
                table: "ExamQuestion",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "Sort",
                table: "Answer",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Habit",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Color = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Sort = table.Column<int>(type: "INTEGER", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habit", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "HabitCheckin",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    HabitID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    CheckinDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitCheckin", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "StudyPracticeLog",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    QuestionID = table.Column<Guid>(type: "TEXT", nullable: false),
                    LibraryID = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    Mode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyPracticeLog", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "StudyRecord",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    QuestionID = table.Column<Guid>(type: "TEXT", nullable: false),
                    AttemptCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CorrectCount = table.Column<int>(type: "INTEGER", nullable: false),
                    LastCorrect = table.Column<bool>(type: "INTEGER", nullable: false),
                    MasteryLevel = table.Column<int>(type: "INTEGER", nullable: false),
                    IsMastered = table.Column<bool>(type: "INTEGER", nullable: false),
                    LastAnswerTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    NextReviewTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudyRecord", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TodoItem",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserID = table.Column<Guid>(type: "TEXT", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Note = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CompletedTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatorID = table.Column<Guid>(type: "TEXT", nullable: true),
                    Creator = table.Column<string>(type: "TEXT", nullable: true),
                    LastModifiedID = table.Column<Guid>(type: "TEXT", nullable: true),
                    LastModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoItem", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Habit_UserID",
                table: "Habit",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_HabitCheckin_HabitID_CheckinDate",
                table: "HabitCheckin",
                columns: new[] { "HabitID", "CheckinDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HabitCheckin_UserID_CheckinDate",
                table: "HabitCheckin",
                columns: new[] { "UserID", "CheckinDate" });

            migrationBuilder.CreateIndex(
                name: "IX_StudyPracticeLog_UserID_CreateTime",
                table: "StudyPracticeLog",
                columns: new[] { "UserID", "CreateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_StudyPracticeLog_UserID_LibraryID",
                table: "StudyPracticeLog",
                columns: new[] { "UserID", "LibraryID" });

            migrationBuilder.CreateIndex(
                name: "IX_StudyRecord_UserID_NextReviewTime",
                table: "StudyRecord",
                columns: new[] { "UserID", "NextReviewTime" });

            migrationBuilder.CreateIndex(
                name: "IX_StudyRecord_UserID_QuestionID",
                table: "StudyRecord",
                columns: new[] { "UserID", "QuestionID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TodoItem_UserID_IsCompleted_DueDate",
                table: "TodoItem",
                columns: new[] { "UserID", "IsCompleted", "DueDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Habit");

            migrationBuilder.DropTable(
                name: "HabitCheckin");

            migrationBuilder.DropTable(
                name: "StudyPracticeLog");

            migrationBuilder.DropTable(
                name: "StudyRecord");

            migrationBuilder.DropTable(
                name: "TodoItem");

            migrationBuilder.DropColumn(
                name: "Analysis",
                table: "ExamQuestion");

            migrationBuilder.DropColumn(
                name: "Difficulty",
                table: "ExamQuestion");

            migrationBuilder.DropColumn(
                name: "Sort",
                table: "Answer");
        }
    }
}
