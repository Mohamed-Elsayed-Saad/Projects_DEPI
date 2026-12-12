using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AidAmena.DAL.Migrations
{
    /// <inheritdoc />
    public partial class LinkMarketplaceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Preserve legacy relationship values before dropping the old shadow columns and join table.
            migrationBuilder.Sql(@"
UPDATE Certificates SET ArtisanId = Artisans
WHERE ArtisanId IS NULL AND Artisans IS NOT NULL;
INSERT INTO Certificates (CertificateName, FileUrl, ArtisanId)
SELECT CertificateName, FileUrl, Artisans FROM Certificates
WHERE Artisans IS NOT NULL AND ArtisanId IS NOT NULL AND Artisans <> ArtisanId;

UPDATE PortfolioItems SET ArtisanId = Artisans
WHERE ArtisanId IS NULL AND Artisans IS NOT NULL;
INSERT INTO PortfolioItems (Title, Description, ImageUrl, CreatedAt, ArtisanId)
SELECT Title, Description, ImageUrl, CreatedAt, Artisans FROM PortfolioItems
WHERE Artisans IS NOT NULL AND ArtisanId IS NOT NULL AND Artisans <> ArtisanId;

;WITH LinkedHours AS (
    SELECT Artisans, ArtisansId, ROW_NUMBER() OVER (PARTITION BY Artisans ORDER BY ArtisansId) AS RowNum
    FROM ArtisanArtisanWorkingHour
)
UPDATE hours SET ArtisanID = linked.ArtisansId
FROM ArtisanWorkingHours AS hours
JOIN LinkedHours AS linked ON linked.Artisans = hours.Id AND linked.RowNum = 1
WHERE hours.ArtisanID IS NULL;

INSERT INTO ArtisanWorkingHours (Day, FromTime, ToTime, ArtisanID)
SELECT hours.Day, hours.FromTime, hours.ToTime, linked.ArtisansId
FROM ArtisanWorkingHours AS hours
JOIN ArtisanArtisanWorkingHour AS linked ON linked.Artisans = hours.Id
WHERE linked.ArtisansId <> ISNULL(hours.ArtisanID, N'');

UPDATE ArtisanWorkingHours SET ArtisanID = NULL
WHERE ArtisanID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM Artisans WHERE Artisans.Id = ArtisanWorkingHours.ArtisanID);
");

            migrationBuilder.DropForeignKey(
                name: "FK_Artisans_Admin_VerifiedByAdminId",
                table: "Artisans");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_Artisans_Artisans",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Admin_AdminId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Customer_CustomerId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioItems_Artisans_Artisans",
                table: "PortfolioItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Customer_CustomerId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Customer_CustomerId",
                table: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "ArtisanArtisanWorkingHour");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioItems_Artisans",
                table: "PortfolioItems");

            migrationBuilder.DropIndex(
                name: "IX_Certificates_Artisans",
                table: "Certificates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customer",
                table: "Customer");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Admin",
                table: "Admin");

            migrationBuilder.DropColumn(
                name: "Artisans",
                table: "PortfolioItems");

            migrationBuilder.DropColumn(
                name: "Artisans",
                table: "Certificates");

            migrationBuilder.RenameTable(
                name: "Customer",
                newName: "Customers");

            migrationBuilder.RenameTable(
                name: "Admin",
                newName: "Admins");

            migrationBuilder.RenameColumn(
                name: "ArtisanID",
                table: "ArtisanWorkingHours",
                newName: "ArtisanId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanId",
                table: "PortfolioItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanId",
                table: "Certificates",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanId",
                table: "ArtisanWorkingHours",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Artisans",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NationalIdExpiry",
                table: "Artisans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admins",
                table: "Admins",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioItems_ArtisanId",
                table: "PortfolioItems",
                column: "ArtisanId");

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_ArtisanId",
                table: "Certificates",
                column: "ArtisanId");

            migrationBuilder.CreateIndex(
                name: "IX_ArtisanWorkingHours_ArtisanId",
                table: "ArtisanWorkingHours",
                column: "ArtisanId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Artisans_Admins_VerifiedByAdminId",
                table: "Artisans",
                column: "VerifiedByAdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ArtisanWorkingHours_Artisans_ArtisanId",
                table: "ArtisanWorkingHours",
                column: "ArtisanId",
                principalTable: "Artisans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_Artisans_ArtisanId",
                table: "Certificates",
                column: "ArtisanId",
                principalTable: "Artisans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Admins_AdminId",
                table: "Complaints",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Customers_CustomerId",
                table: "Complaints",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_Users_Id",
                table: "Customers",
                column: "Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioItems_Artisans_ArtisanId",
                table: "PortfolioItems",
                column: "ArtisanId",
                principalTable: "Artisans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customers_CustomerId",
                table: "Reviews",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Customers_CustomerId",
                table: "ServiceRequests",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Artisans_Admins_VerifiedByAdminId",
                table: "Artisans");

            migrationBuilder.DropForeignKey(
                name: "FK_ArtisanWorkingHours_Artisans_ArtisanId",
                table: "ArtisanWorkingHours");

            migrationBuilder.DropForeignKey(
                name: "FK_Certificates_Artisans_ArtisanId",
                table: "Certificates");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Admins_AdminId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Customers_CustomerId",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_Users_Id",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_PortfolioItems_Artisans_ArtisanId",
                table: "PortfolioItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Customers_CustomerId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceRequests_Customers_CustomerId",
                table: "ServiceRequests");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_PortfolioItems_ArtisanId",
                table: "PortfolioItems");

            migrationBuilder.DropIndex(
                name: "IX_Certificates_ArtisanId",
                table: "Certificates");

            migrationBuilder.DropIndex(
                name: "IX_ArtisanWorkingHours_ArtisanId",
                table: "ArtisanWorkingHours");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Admins",
                table: "Admins");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Artisans");

            migrationBuilder.DropColumn(
                name: "NationalIdExpiry",
                table: "Artisans");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "Customer");

            migrationBuilder.RenameTable(
                name: "Admins",
                newName: "Admin");

            migrationBuilder.RenameColumn(
                name: "ArtisanId",
                table: "ArtisanWorkingHours",
                newName: "ArtisanID");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanId",
                table: "PortfolioItems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Artisans",
                table: "PortfolioItems",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanId",
                table: "Certificates",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Artisans",
                table: "Certificates",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ArtisanID",
                table: "ArtisanWorkingHours",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customer",
                table: "Customer",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admin",
                table: "Admin",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ArtisanArtisanWorkingHour",
                columns: table => new
                {
                    Artisans = table.Column<int>(type: "int", nullable: false),
                    ArtisansId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArtisanArtisanWorkingHour", x => new { x.Artisans, x.ArtisansId });
                    table.ForeignKey(
                        name: "FK_ArtisanArtisanWorkingHour_ArtisanWorkingHours_Artisans",
                        column: x => x.Artisans,
                        principalTable: "ArtisanWorkingHours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ArtisanArtisanWorkingHour_Artisans_ArtisansId",
                        column: x => x.ArtisansId,
                        principalTable: "Artisans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PortfolioItems_Artisans",
                table: "PortfolioItems",
                column: "Artisans");

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_Artisans",
                table: "Certificates",
                column: "Artisans");

            migrationBuilder.CreateIndex(
                name: "IX_ArtisanArtisanWorkingHour_ArtisansId",
                table: "ArtisanArtisanWorkingHour",
                column: "ArtisansId");

            migrationBuilder.AddForeignKey(
                name: "FK_Artisans_Admin_VerifiedByAdminId",
                table: "Artisans",
                column: "VerifiedByAdminId",
                principalTable: "Admin",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Certificates_Artisans_Artisans",
                table: "Certificates",
                column: "Artisans",
                principalTable: "Artisans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Admin_AdminId",
                table: "Complaints",
                column: "AdminId",
                principalTable: "Admin",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Customer_CustomerId",
                table: "Complaints",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PortfolioItems_Artisans_Artisans",
                table: "PortfolioItems",
                column: "Artisans",
                principalTable: "Artisans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Customer_CustomerId",
                table: "Reviews",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceRequests_Customer_CustomerId",
                table: "ServiceRequests",
                column: "CustomerId",
                principalTable: "Customer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
