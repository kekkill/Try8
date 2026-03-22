using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class RefactorRolesAndTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Processes_OwnerUserId_Name",
                table: "Processes");

            migrationBuilder.RenameColumn(
                name: "OwnerUserId",
                table: "Tasks",
                newName: "CreatedByUserId");

            migrationBuilder.AddColumn<int>(
                name: "AssignedToUserId",
                table: "Tasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "Tasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Tasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "Tasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE [Tasks]
SET [AssignedToUserId] = [CreatedByUserId]
WHERE [AssignedToUserId] IS NULL;
");

            migrationBuilder.Sql(@"
UPDATE [Tasks]
SET [CreatedAt] = SYSUTCDATETIME()
WHERE [CreatedAt] IS NULL;
");

            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1
    FROM [Processes] p
    LEFT JOIN [Users] u ON u.[Id] = p.[OwnerUserId]
    WHERE u.[Id] IS NULL
)
BEGIN
    THROW 51000, 'Processes contain invalid OwnerUserId values. Clean the data before applying migration.', 1;
END
");

            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT 1
    FROM [Tasks] t
    LEFT JOIN [Users] u1 ON u1.[Id] = t.[CreatedByUserId]
    LEFT JOIN [Users] u2 ON u2.[Id] = t.[AssignedToUserId]
    WHERE u1.[Id] IS NULL OR u2.[Id] IS NULL
)
BEGIN
    THROW 51000, 'Tasks contain invalid user references. Clean the data before applying migration.', 1;
END
");

            migrationBuilder.Sql(@"
IF EXISTS (
    SELECT [Name]
    FROM [Processes]
    GROUP BY [Name]
    HAVING COUNT(*) > 1
)
BEGIN
    THROW 51000, 'Processes contain duplicate names. The new unique index IX_Processes_Name cannot be created until duplicates are removed.', 1;
END
");

            migrationBuilder.AlterColumn<int>(
                name: "AssignedToUserId",
                table: "Tasks",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Tasks",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_AssignedToUserId",
                table: "Tasks",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_CreatedByUserId",
                table: "Tasks",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Processes_Name",
                table: "Processes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Processes_OwnerUserId",
                table: "Processes",
                column: "OwnerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Processes_Users_OwnerUserId",
                table: "Processes",
                column: "OwnerUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Users_AssignedToUserId",
                table: "Tasks",
                column: "AssignedToUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Users_CreatedByUserId",
                table: "Tasks",
                column: "CreatedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Processes_Users_OwnerUserId",
                table: "Processes");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Users_AssignedToUserId",
                table: "Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Users_CreatedByUserId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_AssignedToUserId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_CreatedByUserId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Processes_Name",
                table: "Processes");

            migrationBuilder.DropIndex(
                name: "IX_Processes_OwnerUserId",
                table: "Processes");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "CompletedAt",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "Tasks");

            migrationBuilder.RenameColumn(
                name: "CreatedByUserId",
                table: "Tasks",
                newName: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Processes_OwnerUserId_Name",
                table: "Processes",
                columns: new[] { "OwnerUserId", "Name" },
                unique: true);
        }
    }
}