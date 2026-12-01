using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DistributionSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GuestQuickRequestItemPricing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "AllIncPrice",
                table: "GuestQuickRequestItems",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxCode",
                table: "GuestQuickRequestItems",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllIncPrice",
                table: "GuestQuickRequestItems");

            migrationBuilder.DropColumn(
                name: "TaxCode",
                table: "GuestQuickRequestItems");
        }
    }
}
