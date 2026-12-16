using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddProblemSetOwner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "ProblemSets",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProblemSets_OwnerId",
                table: "ProblemSets",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProblemSets_AspNetUsers_OwnerId",
                table: "ProblemSets",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProblemSets_AspNetUsers_OwnerId",
                table: "ProblemSets");

            migrationBuilder.DropIndex(
                name: "IX_ProblemSets_OwnerId",
                table: "ProblemSets");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "ProblemSets");
        }
    }
}
