using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amhangry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserId",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserId",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserId",
                table: "Recipes");

            migrationBuilder.CreateTable(
                name: "RecentRecipeSearch",
                columns: table => new
                {
                    RecentRecipeSearchId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    UserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RecipeId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MemberUserId = table.Column<int>(type: "NUMBER(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecentRecipeSearch", x => x.RecentRecipeSearchId);
                    table.ForeignKey(
                        name: "FK_RecentRecipeSearch_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "RecipeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RecentRecipeSearch_User_MemberUserId",
                        column: x => x.MemberUserId,
                        principalTable: "User",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_RecentRecipeSearch_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecentRecipeSearch_MemberUserId",
                table: "RecentRecipeSearch",
                column: "MemberUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RecentRecipeSearch_RecipeId",
                table: "RecentRecipeSearch",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecentRecipeSearch_UserId",
                table: "RecentRecipeSearch",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecentRecipeSearch");

            migrationBuilder.AddColumn<int>(
                name: "MemberUserId",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserId",
                table: "Recipes",
                column: "MemberUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserId",
                table: "Recipes",
                column: "MemberUserId",
                principalTable: "User",
                principalColumn: "UserId");
        }
    }
}
