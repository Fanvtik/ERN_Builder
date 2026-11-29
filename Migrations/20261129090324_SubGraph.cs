using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERN_Builder.Migrations
{
    /// <inheritdoc />
    public partial class SubGraph : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubGraphId",
                table: "Nodes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Nodes_SubGraphId",
                table: "Nodes",
                column: "SubGraphId");

            migrationBuilder.AddForeignKey(
                name: "FK_Nodes_Graphes_SubGraphId",
                table: "Nodes",
                column: "SubGraphId",
                principalTable: "Graphes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Nodes_Graphes_SubGraphId",
                table: "Nodes");

            migrationBuilder.DropIndex(
                name: "IX_Nodes_SubGraphId",
                table: "Nodes");

            migrationBuilder.DropColumn(
                name: "SubGraphId",
                table: "Nodes");
        }
    }
}
