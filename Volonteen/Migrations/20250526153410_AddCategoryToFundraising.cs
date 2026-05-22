using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Volonteen.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToFundraising : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Fundraisings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "Fundraisings");
        }
    }
}
