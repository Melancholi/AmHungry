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
            migrationBuilder.AddColumn<int>(
                name: "UnitEntityId",
                table: "Ingredients",
                type: "NUMBER(10)",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_UnitEntityId",
                table: "Ingredients",
                column: "UnitEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredients_UnitEntities_UnitEntityId",
                table: "Ingredients",
                column: "UnitEntityId",
                principalTable: "UnitEntities",
                principalColumn: "UnitEntityId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredients_UnitEntities_UnitEntityId",
                table: "Ingredients");

            migrationBuilder.DropIndex(
                name: "IX_Ingredients_UnitEntityId",
                table: "Ingredients");

            migrationBuilder.DropColumn(
                name: "UnitEntityId",
                table: "Ingredients");
        }
    }
}
