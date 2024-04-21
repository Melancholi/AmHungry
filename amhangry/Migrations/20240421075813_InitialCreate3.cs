using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amhangry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FavoriteRecipe_Recipes_RecipeId",
                table: "FavoriteRecipe");

            migrationBuilder.DropForeignKey(
                name: "FK_FavoriteRecipe_User_UserId",
                table: "FavoriteRecipe");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FavoriteRecipe",
                table: "FavoriteRecipe");

            migrationBuilder.RenameTable(
                name: "FavoriteRecipe",
                newName: "favoriteRecipes");

            migrationBuilder.RenameIndex(
                name: "IX_FavoriteRecipe_UserId",
                table: "favoriteRecipes",
                newName: "IX_favoriteRecipes_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_FavoriteRecipe_RecipeId",
                table: "favoriteRecipes",
                newName: "IX_favoriteRecipes_RecipeId");

            migrationBuilder.AddColumn<int>(
                name: "MemberId",
                table: "User",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberUserId1",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberUserId",
                table: "favoriteRecipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_favoriteRecipes",
                table: "favoriteRecipes",
                column: "FavoriteRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserId1",
                table: "Recipes",
                column: "MemberUserId1");

            migrationBuilder.CreateIndex(
                name: "IX_favoriteRecipes_MemberUserId",
                table: "favoriteRecipes",
                column: "MemberUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_favoriteRecipes_Recipes_RecipeId",
                table: "favoriteRecipes",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "RecipeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_favoriteRecipes_User_MemberUserId",
                table: "favoriteRecipes",
                column: "MemberUserId",
                principalTable: "User",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_favoriteRecipes_User_UserId",
                table: "favoriteRecipes",
                column: "UserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserId1",
                table: "Recipes",
                column: "MemberUserId1",
                principalTable: "User",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_favoriteRecipes_Recipes_RecipeId",
                table: "favoriteRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_favoriteRecipes_User_MemberUserId",
                table: "favoriteRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_favoriteRecipes_User_UserId",
                table: "favoriteRecipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserId1",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserId1",
                table: "Recipes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_favoriteRecipes",
                table: "favoriteRecipes");

            migrationBuilder.DropIndex(
                name: "IX_favoriteRecipes_MemberUserId",
                table: "favoriteRecipes");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "User");

            migrationBuilder.DropColumn(
                name: "MemberUserId1",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserId",
                table: "favoriteRecipes");

            migrationBuilder.RenameTable(
                name: "favoriteRecipes",
                newName: "FavoriteRecipe");

            migrationBuilder.RenameIndex(
                name: "IX_favoriteRecipes_UserId",
                table: "FavoriteRecipe",
                newName: "IX_FavoriteRecipe_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_favoriteRecipes_RecipeId",
                table: "FavoriteRecipe",
                newName: "IX_FavoriteRecipe_RecipeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FavoriteRecipe",
                table: "FavoriteRecipe",
                column: "FavoriteRecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_FavoriteRecipe_Recipes_RecipeId",
                table: "FavoriteRecipe",
                column: "RecipeId",
                principalTable: "Recipes",
                principalColumn: "RecipeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FavoriteRecipe_User_UserId",
                table: "FavoriteRecipe",
                column: "UserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
