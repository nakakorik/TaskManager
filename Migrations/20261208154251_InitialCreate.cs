using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManager_new.Migrations;

/// <inheritdoc />
public partial class _20261208154251_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Tasks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Priority = table.Column<int>(type: "int", nullable: false),
                IsDone = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                //Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                //Note = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                TaskType = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                RepeatInterval = table.Column<int>(type: "int", nullable: true),
                isUrgent = table.Column<bool>(type: "bit", nullable: false)

            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tasks", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tasks");
    }
}
