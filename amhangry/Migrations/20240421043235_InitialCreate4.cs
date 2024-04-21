using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace amhangry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MemberUserid3",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberUserid4",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MemberUserid5",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid3",
                table: "Recipes",
                column: "MemberUserid3");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid4",
                table: "Recipes",
                column: "MemberUserid4");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid5",
                table: "Recipes",
                column: "MemberUserid5");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid3",
                table: "Recipes",
                column: "MemberUserid3",
                principalTable: "User",
                principalColumn: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid4",
                table: "Recipes",
                column: "MemberUserid4",
                principalTable: "User",
                principalColumn: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid5",
                table: "Recipes",
                column: "MemberUserid5",
                principalTable: "User",
                principalColumn: "Userid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid3",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid4",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid5",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserid3",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserid4",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserid5",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserid3",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserid4",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserid5",
                table: "Recipes");
        }
    }
}
