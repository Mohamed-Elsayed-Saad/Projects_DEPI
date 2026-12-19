using AidAmena.DAL.Database;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AidAmena.DAL.Migrations
{
    [DbContext(typeof(AidAmenaDbContext))]
    [Migration("20261218112000_AddCustomerBudgetToServiceRequest")]
    public partial class AddCustomerBudgetToServiceRequest : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CustomerBudget",
                table: "ServiceRequests",
                type: "decimal(18,2)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CustomerBudget",
                table: "ServiceRequests");
        }
    }
}
