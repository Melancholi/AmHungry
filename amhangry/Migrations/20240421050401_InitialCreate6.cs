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
                name: "FK_Recipes_User_MemberUserid1",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid2",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid5",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_OwnerUserid",
                table: "Recipes");

            migrationBuilder.DropIndex(
                name: "IX_Recipes_MemberUserid5",
                table: "Recipes");

            migrationBuilder.DropColumn(
                name: "MemberUserid5",
                table: "Recipes");

            migrationBuilder.RenameColumn(
                name: "OwnerUserid",
                table: "Recipes",
                newName: "OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_Recipes_OwnerUserid",
                table: "Recipes",
                newName: "IX_Recipes_OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid1",
                table: "Recipes",
                column: "MemberUserid1",
                principalTable: "User",
                principalColumn: "Userid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid2",
                table: "Recipes",
                column: "MemberUserid2",
                principalTable: "User",
                principalColumn: "Userid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_OwnerId",
                table: "Recipes",
                column: "OwnerId",
                principalTable: "User",
                principalColumn: "Userid",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid1",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_MemberUserid2",
                table: "Recipes");

            migrationBuilder.DropForeignKey(
                name: "FK_Recipes_User_OwnerId",
                table: "Recipes");

            migrationBuilder.RenameColumn(
                name: "OwnerId",
                table: "Recipes",
                newName: "OwnerUserid");

            migrationBuilder.RenameIndex(
                name: "IX_Recipes_OwnerId",
                table: "Recipes",
                newName: "IX_Recipes_OwnerUserid");

            migrationBuilder.AddColumn<int>(
                name: "MemberUserid5",
                table: "Recipes",
                type: "NUMBER(10)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_MemberUserid5",
                table: "Recipes",
                column: "MemberUserid5");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid1",
                table: "Recipes",
                column: "MemberUserid1",
                principalTable: "User",
                principalColumn: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid2",
                table: "Recipes",
                column: "MemberUserid2",
                principalTable: "User",
                principalColumn: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_MemberUserid5",
                table: "Recipes",
                column: "MemberUserid5",
                principalTable: "User",
                principalColumn: "Userid");

            migrationBuilder.AddForeignKey(
                name: "FK_Recipes_User_OwnerUserid",
                table: "Recipes",
                column: "OwnerUserid",
                principalTable: "User",
                principalColumn: "Userid",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
