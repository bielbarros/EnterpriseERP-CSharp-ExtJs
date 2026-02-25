using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.src.Backend.Api.src.Backend.Modules.Products.Infra.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProductLogoUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "Products",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LogoUrl",
                table: "Products");
        }
    }
}
