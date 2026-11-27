using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampBooking.Data.Migrations
{
    /// <inheritdoc />
    public partial class versiyon2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kamp",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kamp_adi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Kisi_Sayisi = table.Column<int>(type: "int", nullable: false),
                    Ucret = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kamp", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kamp");
        }
    }
}
