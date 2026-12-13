using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AidAmena.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ExpandEgyptianLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Villages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceId",
                table: "Villages",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Governorates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceId",
                table: "Governorates",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Cities",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceId",
                table: "Cities",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Villages_SourceId",
                table: "Villages",
                column: "SourceId",
                unique: true,
                filter: "[SourceId] IS NOT NULL");

            migrationBuilder.Sql(ReadSeedSql());

            migrationBuilder.CreateIndex(
                name: "IX_Governorates_SourceId",
                table: "Governorates",
                column: "SourceId",
                unique: true,
                filter: "[SourceId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Cities_SourceId",
                table: "Cities",
                column: "SourceId",
                unique: true,
                filter: "[SourceId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Villages_SourceId",
                table: "Villages");

            migrationBuilder.DropIndex(
                name: "IX_Governorates_SourceId",
                table: "Governorates");

            migrationBuilder.DropIndex(
                name: "IX_Cities_SourceId",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Villages");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Villages");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Governorates");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Governorates");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Cities");

            migrationBuilder.DropColumn(
                name: "SourceId",
                table: "Cities");
        }

        private static string ReadSeedSql()
        {
            const string resourceName = "AidAmena.DAL.SeedData.EgyptLocationSeed.sql";
            using var stream = typeof(ExpandEgyptianLocations).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"Embedded location seed SQL '{resourceName}' was not found.");
            using var reader = new System.IO.StreamReader(stream, System.Text.Encoding.UTF8);
            return reader.ReadToEnd();
        }
    }
}
