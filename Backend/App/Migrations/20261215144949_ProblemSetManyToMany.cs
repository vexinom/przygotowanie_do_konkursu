using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class ProblemSetManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Problems_ProblemSets_ProblemSetId",
                table: "Problems");

            migrationBuilder.DropIndex(
                name: "IX_Problems_ProblemSetId",
                table: "Problems");

            migrationBuilder.CreateTable(
                name: "GroupProblemSet",
                columns: table => new
                {
                    GroupId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemSetsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupProblemSet", x => new { x.GroupId, x.ProblemSetsId });
                    table.ForeignKey(
                        name: "FK_GroupProblemSet_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupProblemSet_ProblemSets_ProblemSetsId",
                        column: x => x.ProblemSetsId,
                        principalTable: "ProblemSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProblemProblemSet",
                columns: table => new
                {
                    ProblemSetsId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemsId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProblemProblemSet", x => new { x.ProblemSetsId, x.ProblemsId });
                    table.ForeignKey(
                        name: "FK_ProblemProblemSet_ProblemSets_ProblemSetsId",
                        column: x => x.ProblemSetsId,
                        principalTable: "ProblemSets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProblemProblemSet_Problems_ProblemsId",
                        column: x => x.ProblemsId,
                        principalTable: "Problems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupProblemSet_ProblemSetsId",
                table: "GroupProblemSet",
                column: "ProblemSetsId");

            migrationBuilder.CreateIndex(
                name: "IX_ProblemProblemSet_ProblemsId",
                table: "ProblemProblemSet",
                column: "ProblemsId");

            migrationBuilder.Sql(
                """INSERT INTO "ProblemProblemSet" ("ProblemSetsId", "ProblemsId") SELECT "ProblemSetId", "Id" FROM "Problems" WHERE "ProblemSetId" IS NOT NULL;""");

            migrationBuilder.DropColumn(
                name: "ProblemSetId",
                table: "Problems");

            migrationBuilder.AddColumn<Guid>(
                name: "OwnerId",
                table: "Problems",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Problems_OwnerId",
                table: "Problems",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Problems_AspNetUsers_OwnerId",
                table: "Problems",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Problems_AspNetUsers_OwnerId",
                table: "Problems");

            migrationBuilder.DropIndex(
                name: "IX_Problems_OwnerId",
                table: "Problems");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Problems");

            migrationBuilder.AddColumn<Guid>(
                name: "ProblemSetId",
                table: "Problems",
                type: "uuid",
                nullable: true);

            migrationBuilder.Sql(
                """UPDATE "Problems" AS p SET "ProblemSetId" = (SELECT j."ProblemSetsId" FROM "ProblemProblemSet" AS j WHERE j."ProblemsId" = p."Id" ORDER BY j."ProblemSetsId" LIMIT 1);""");

            migrationBuilder.DropTable(
                name: "GroupProblemSet");

            migrationBuilder.DropTable(
                name: "ProblemProblemSet");

            migrationBuilder.CreateIndex(
                name: "IX_Problems_ProblemSetId",
                table: "Problems",
                column: "ProblemSetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Problems_ProblemSets_ProblemSetId",
                table: "Problems",
                column: "ProblemSetId",
                principalTable: "ProblemSets",
                principalColumn: "Id");
        }
    }
}
