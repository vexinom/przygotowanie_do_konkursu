using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class RenameContestToProblemSet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Groups_AspNetUsers_OwnerId",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_Problems_Contests_ContestId",
                table: "Problems");

            migrationBuilder.RenameTable(
                name: "Contests",
                newName: "ProblemSets");

            migrationBuilder.Sql(
                """ALTER TABLE "ProblemSets" RENAME CONSTRAINT "PK_Contests" TO "PK_ProblemSets";""");

            migrationBuilder.RenameColumn(
                name: "ContestId",
                table: "Problems",
                newName: "ProblemSetId");

            migrationBuilder.RenameIndex(
                name: "IX_Problems_ContestId",
                table: "Problems",
                newName: "IX_Problems_ProblemSetId");

            migrationBuilder.CreateTable(
                name: "BugReports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BugReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BugReports_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BugReports_UserId",
                table: "BugReports",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_AspNetUsers_OwnerId",
                table: "Groups",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Problems_ProblemSets_ProblemSetId",
                table: "Problems",
                column: "ProblemSetId",
                principalTable: "ProblemSets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Groups_AspNetUsers_OwnerId",
                table: "Groups");

            migrationBuilder.DropForeignKey(
                name: "FK_Problems_ProblemSets_ProblemSetId",
                table: "Problems");

            migrationBuilder.DropTable(
                name: "BugReports");

            migrationBuilder.RenameTable(
                name: "ProblemSets",
                newName: "Contests");

            migrationBuilder.Sql(
                """ALTER TABLE "Contests" RENAME CONSTRAINT "PK_ProblemSets" TO "PK_Contests";""");

            migrationBuilder.RenameColumn(
                name: "ProblemSetId",
                table: "Problems",
                newName: "ContestId");

            migrationBuilder.RenameIndex(
                name: "IX_Problems_ProblemSetId",
                table: "Problems",
                newName: "IX_Problems_ContestId");

            migrationBuilder.AddForeignKey(
                name: "FK_Groups_AspNetUsers_OwnerId",
                table: "Groups",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Problems_Contests_ContestId",
                table: "Problems",
                column: "ContestId",
                principalTable: "Contests",
                principalColumn: "Id");
        }
    }
}
