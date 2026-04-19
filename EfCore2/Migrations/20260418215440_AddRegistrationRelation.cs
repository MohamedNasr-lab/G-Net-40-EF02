using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EfCore2.Migrations
{
    /// <inheritdoc />
    public partial class AddRegistrationRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttendeeId",
                table: "Registrations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_AttendeeId",
                table: "Registrations",
                column: "AttendeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registrations_Attendees_AttendeeId",
                table: "Registrations",
                column: "AttendeeId",
                principalTable: "Attendees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registrations_Attendees_AttendeeId",
                table: "Registrations");

            migrationBuilder.DropIndex(
                name: "IX_Registrations_AttendeeId",
                table: "Registrations");

            migrationBuilder.DropColumn(
                name: "AttendeeId",
                table: "Registrations");
        }
    }
}
