using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddLockerApprovers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LockerApprover_LockerRequests_LockerRequestId",
                table: "LockerApprover");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LockerApprover",
                table: "LockerApprover");

            migrationBuilder.RenameTable(
                name: "LockerApprover",
                newName: "LockerApprovers");

            migrationBuilder.RenameIndex(
                name: "IX_LockerApprover_LockerRequestId",
                table: "LockerApprovers",
                newName: "IX_LockerApprovers_LockerRequestId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LockerApprovers",
                table: "LockerApprovers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LockerApprovers_LockerRequests_LockerRequestId",
                table: "LockerApprovers",
                column: "LockerRequestId",
                principalTable: "LockerRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LockerApprovers_LockerRequests_LockerRequestId",
                table: "LockerApprovers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LockerApprovers",
                table: "LockerApprovers");

            migrationBuilder.RenameTable(
                name: "LockerApprovers",
                newName: "LockerApprover");

            migrationBuilder.RenameIndex(
                name: "IX_LockerApprovers_LockerRequestId",
                table: "LockerApprover",
                newName: "IX_LockerApprover_LockerRequestId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LockerApprover",
                table: "LockerApprover",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LockerApprover_LockerRequests_LockerRequestId",
                table: "LockerApprover",
                column: "LockerRequestId",
                principalTable: "LockerRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
