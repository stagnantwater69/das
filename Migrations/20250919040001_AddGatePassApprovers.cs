using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class AddGatePassApprovers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Purpose",
                table: "GatePass",
                newName: "VehicleType");

            migrationBuilder.RenameColumn(
                name: "DateRequested",
                table: "GatePass",
                newName: "RegistrationExpiryDate");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "AdminApproved",
                table: "GatePass",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "GatePass",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedBy",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CourseYear",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Maker",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RegistrationFile",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StaffType",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StudyLoadFile",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VehiclePlateNo",
                table: "GatePass",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "GatePassApprovers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DecisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GatePassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GatePassApprovers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GatePassApprovers_GatePass_GatePassId",
                        column: x => x.GatePassId,
                        principalTable: "GatePass",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GatePassApprovers_GatePassId",
                table: "GatePassApprovers",
                column: "GatePassId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GatePassApprovers");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "AdminApproved",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "CourseYear",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "Maker",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "RegistrationFile",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "StaffType",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "StudyLoadFile",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "GatePass");

            migrationBuilder.DropColumn(
                name: "VehiclePlateNo",
                table: "GatePass");

            migrationBuilder.RenameColumn(
                name: "VehicleType",
                table: "GatePass",
                newName: "Purpose");

            migrationBuilder.RenameColumn(
                name: "RegistrationExpiryDate",
                table: "GatePass",
                newName: "DateRequested");
        }
    }
}
