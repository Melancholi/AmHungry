using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amhangry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    IngredientId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Name = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Category = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Protein = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Fat = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Carbs = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Amount = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    Cost = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    IngredientUnit = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.IngredientId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Userid = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Username = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Password = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Discriminator = table.Column<string>(type: "NVARCHAR2(8)", maxLength: 8, nullable: false),
                    ProfilePicture = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    UserDescription = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Userid);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    RecipeId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Name = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    OwnerUserid = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Description = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    PreparationTime = table.Column<double>(type: "BINARY_DOUBLE", nullable: true),
                    CookingTime = table.Column<double>(type: "BINARY_DOUBLE", nullable: true),
                    Instructions = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Tags = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Servings = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    MemberUserid = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MemberUserid1 = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    MemberUserid2 = table.Column<int>(type: "NUMBER(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.RecipeId);
                    table.ForeignKey(
                        name: "FK_Recipes_User_MemberUserid",
                        column: x => x.MemberUserid,
                        principalTable: "User",
                        principalColumn: "Userid");
                    table.ForeignKey(
                        name: "FK_Recipes_User_MemberUserid1",
                        column: x => x.MemberUserid1,
                        principalTable: "User",
                        principalColumn: "Userid");
                    table.ForeignKey(
                        name: "FK_Recipes_User_MemberUserid2",
                        column: x => x.MemberUserid2,
                        principalTable: "User",
                        principalColumn: "Userid");
                    table.ForeignKey(
                        name: "FK_Recipes_User_OwnerUserid",
                        column: x => x.OwnerUserid,
                        principalTable: "User",
                        principalColumn: "Userid",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "IngredientRecipe",
                columns: table => new
                {
                    IngredientsIngredientId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    RecipesRecipeId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IngredientRecipe", x => new { x.IngredientsIngredientId, x.RecipesRecipeId });
                    table.ForeignKey(
                        name: "FK_IngredientRecipe_Ingredients_IngredientsIngredientId",
                        column: x => x.IngredientsIngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "IngredientId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IngredientRecipe_Recipes_RecipesRecipeId",
                        column: x => x.RecipesRecipeId,
                        principalTable: "Recipes",
                        principalColumn: "RecipeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RecipeIngredients",
                columns: table => new
                {
                    RecipeIngredientId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Quantity = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    IngredientPropertyIngredientId = table.Column<int>(type: "NUMBER(10)", nullable: true),
                    RecipeId = table.Column<int>(type: "NUMBER(10)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeIngredients", x => x.RecipeIngredientId);
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Ingredients_IngredientPropertyIngredientId",
                        column: x => x.IngredientPropertyIngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "IngredientId");
                    table.ForeignKey(
                        name: "FK_RecipeIngredients_Recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "Recipes",
                        principalColumn: "RecipeId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_IngredientRecipe_RecipesRecipeId",
                table: "IngredientRecipe",
                column: "RecipesRecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_IngredientPropertyIngredientId",
                table: "RecipeIngredients",
                column: "IngredientPropertyIngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_RecipeIngredients_RecipeId",
                table: "RecipeIngredients",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid",
                table: "Recipes",
                column: "MemberUserid");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid1",
                table: "Recipes",
                column: "MemberUserid1");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid2",
                table: "Recipes",
                column: "MemberUserid2");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_OwnerUserid",
                table: "Recipes",
                column: "OwnerUserid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IngredientRecipe");

            migrationBuilder.DropTable(
                name: "RecipeIngredients");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
