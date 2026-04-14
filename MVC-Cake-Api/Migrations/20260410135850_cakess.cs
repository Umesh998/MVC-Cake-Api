using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Cake_Api.Migrations
{
    /// <inheritdoc />
    public partial class cakess : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "All_Cakes",
                columns: table => new
                {
                    Cake_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cake_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cake_Flavor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cake_Quantity = table.Column<int>(type: "int", nullable: false),
                    Cake_Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_All_Cakes", x => x.Cake_Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "All_Cakes");
        }
    }
}
