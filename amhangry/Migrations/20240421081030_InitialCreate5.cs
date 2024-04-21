using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amhangry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserId1",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserId1",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserId1",
                table: "Recipes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MemberUserId1",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserId1",
                table: "Recipes",
                column: "MemberUserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserId1",
                table: "Recipes",
                column: "MemberUserId1",
                principalTable: "User",
                principalColumn: "UserId");
        }
    }
}
