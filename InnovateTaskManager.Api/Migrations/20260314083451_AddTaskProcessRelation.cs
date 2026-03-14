using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTaskProcessRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProcessId",
                table: "Tasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tasks_ProcessId",
                table: "Tasks",
                column: "ProcessId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tasks_Processes_ProcessId",
                table: "Tasks",
                column: "ProcessId",
                principalTable: "Processes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tasks_Processes_ProcessId",
                table: "Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Tasks_ProcessId",
                table: "Tasks");

            migrationBuilder.DropColumn(
                name: "ProcessId",
                table: "Tasks");
        }
    }
}
