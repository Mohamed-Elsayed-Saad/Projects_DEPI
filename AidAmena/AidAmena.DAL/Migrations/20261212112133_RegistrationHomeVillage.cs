using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AidAmena.DAL.Migrations
{
    /// <inheritdoc />
    public partial class RegistrationHomeVillage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HomeVillageId",
                table: "Customers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HomeVillageId",
                table: "Artisans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_HomeVillageId",
                table: "Customers",
                column: "HomeVillageId");

            migrationBuilder.CreateIndex(
                name: "IX_Artisans_HomeVillageId",
                table: "Artisans",
                column: "HomeVillageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Artisans_Villages_HomeVillageId",
                table: "Artisans",
                column: "HomeVillageId",
                principalTable: "Villages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Villages_HomeVillageId",
                table: "Customers",
                column: "HomeVillageId",
                principalTable: "Villages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artisans_Villages_HomeVillageId",
                table: "Artisans");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Villages_HomeVillageId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Customers_HomeVillageId",
                table: "Customers");

            migrationBuilder.DropIndex(
                name: "IX_Artisans_HomeVillageId",
                table: "Artisans");

            migrationBuilder.DropColumn(
                name: "HomeVillageId",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "HomeVillageId",
                table: "Artisans");
        }
    }
}
