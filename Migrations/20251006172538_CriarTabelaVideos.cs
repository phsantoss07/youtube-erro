using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Youtube_API.Migrations
{
    /// <inheritdoc />
    public partial class CriarTabelaVideos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Videos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Canal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaminhoCapa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaminhoVideo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DuracaoSegundos = table.Column<int>(type: "int", nullable: false),
                    DataUpload = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Videos", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Videos");
        }
    }
}
