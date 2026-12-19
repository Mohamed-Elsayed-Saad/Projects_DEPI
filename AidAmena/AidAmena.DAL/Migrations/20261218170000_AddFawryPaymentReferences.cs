using AidAmena.DAL.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AidAmena.DAL.Migrations
{
    [DbContext(typeof(AidAmenaDbContext))]
    [Migration("20261218170000_AddFawryPaymentReferences")]
    public partial class AddFawryPaymentReferences : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(name: "MerchantReference", table: "Payments", type: "nvarchar(80)", maxLength: 80, nullable: true);
            migrationBuilder.AddColumn<string>(name: "ProviderReference", table: "Payments", type: "nvarchar(80)", maxLength: 80, nullable: true);
            migrationBuilder.CreateIndex(name: "IX_Payments_MerchantReference", table: "Payments", column: "MerchantReference", unique: true, filter: "[MerchantReference] IS NOT NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(name: "IX_Payments_MerchantReference", table: "Payments");
            migrationBuilder.DropColumn(name: "MerchantReference", table: "Payments");
            migrationBuilder.DropColumn(name: "ProviderReference", table: "Payments");
        }
    }
}
