using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FILESUPLOADSAMPLE.Data.Migrations
{
    /// <inheritdoc />
    public partial class DocumentsExtension : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Extention",
                table: "Documents",
                newName: "Extension");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Extension",
                table: "Documents",
                newName: "Extention");
        }
    }
}
