using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERN_Builder.Migrations
{
    /// <inheritdoc />
    public partial class NodePosition : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Nodes",
                newName: "Name");

            migrationBuilder.AddColumn<double>(
                name: "PosX",
                table: "Nodes",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PosY",
                table: "Nodes",
                type: "REAL",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PosX",
                table: "Nodes");

            migrationBuilder.DropColumn(
                name: "PosY",
                table: "Nodes");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Nodes",
                newName: "Address");
        }
    }
}
