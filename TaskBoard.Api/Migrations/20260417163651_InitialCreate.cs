using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TaskBoard.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProjectId = table.Column<int>(type: "INTEGER", nullable: false),
                    Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    DueDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tasks_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TaskId = table.Column<int>(type: "INTEGER", nullable: false),
                    Author = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Body = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Tasks_TaskId",
                        column: x => x.TaskId,
                        principalTable: "Tasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 4, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Building a comprehensive task management application", "Task Board Development" },
                    { 2, new DateTime(2024, 4, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Redesigning the mobile application UI/UX", "Mobile App Redesign" }
                });

            migrationBuilder.InsertData(
                table: "Tasks",
                columns: new[] { "Id", "CreatedAt", "Description", "DueDate", "Priority", "ProjectId", "Status", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 4, 11, 0, 0, 0, 0, DateTimeKind.Utc), "Create ASP.NET Core Web API with EF Core", new DateTime(2026, 4, 19, 16, 36, 50, 656, DateTimeKind.Utc).AddTicks(7134), 2, 1, 3, "Set up backend API", new DateTime(2024, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2024, 4, 12, 0, 0, 0, 0, DateTimeKind.Utc), "Add endpoints for creating, reading, updating tasks", new DateTime(2026, 4, 22, 16, 36, 50, 656, DateTimeKind.Utc).AddTicks(7989), 1, 1, 1, "Implement task CRUD operations", new DateTime(2024, 4, 14, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2024, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc), "Implement query parameters for task filtering", new DateTime(2026, 4, 27, 16, 36, 50, 656, DateTimeKind.Utc).AddTicks(7998), 0, 1, 0, "Add filtering and sorting", new DateTime(2024, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), "Design initial wireframes for the new UI", new DateTime(2026, 4, 16, 16, 36, 50, 656, DateTimeKind.Utc).AddTicks(8002), 2, 2, 2, "Create wireframes", new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, new DateTime(2024, 4, 17, 0, 0, 0, 0, DateTimeKind.Utc), "Conduct user testing sessions", new DateTime(2026, 4, 24, 16, 36, 50, 656, DateTimeKind.Utc).AddTicks(8006), 1, 2, 0, "User testing", new DateTime(2024, 4, 17, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "Author", "Body", "CreatedAt", "TaskId" },
                values: new object[,]
                {
                    { 1, "John Doe", "Backend setup completed successfully. All endpoints are working.", new DateTime(2024, 4, 13, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, "Jane Smith", "Started implementing the CRUD operations. Need to add validation.", new DateTime(2024, 4, 14, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 3, "Bob Johnson", "Wireframes look good. Ready for review.", new DateTime(2024, 4, 16, 0, 0, 0, 0, DateTimeKind.Utc), 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TaskId",
                table: "Comments",
                column: "TaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Projects_Name",
                table: "Projects",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_ProjectId",
                table: "Tasks",
                column: "ProjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Tasks");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
