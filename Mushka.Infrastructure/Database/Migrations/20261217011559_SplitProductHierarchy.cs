using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mushka.Infrastructure.Database.Migrations
{
    /// <inheritdoc />
    public partial class SplitProductHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Kind",
                table: "Products",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            // Existing rows: the kind follows from the product type (Type is stored as the enum name).
            migrationBuilder.Sql(
                "UPDATE [Products] SET [Kind] = CASE WHEN [Type] IN ('Socks', 'KneeHighs', 'Stockings') " +
                "THEN 'Hosiery' ELSE 'Accessory' END;");

            // KnitType and Height are not nullable on HosieryProduct: legacy hosiery without them gets "not set".
            migrationBuilder.Sql(
                "UPDATE [Products] SET [KnitType] = 'None' WHERE [Kind] = 'Hosiery' AND [KnitType] IS NULL;");
            migrationBuilder.Sql(
                "UPDATE [Products] SET [HeightCm] = 0 WHERE [Kind] = 'Hosiery' AND [HeightCm] IS NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kind",
                table: "Products");
        }
    }
}
