using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kafeeli.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmailConfirmationResendRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmailConfirmationResendRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailConfirmationResendRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmailConfirmationResendRequests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfirmationResendRequests_Email",
                table: "EmailConfirmationResendRequests",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfirmationResendRequests_Email_CreatedAt",
                table: "EmailConfirmationResendRequests",
                columns: new[] { "Email", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_EmailConfirmationResendRequests_UserId",
                table: "EmailConfirmationResendRequests",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmailConfirmationResendRequests");
        }
    }
}
