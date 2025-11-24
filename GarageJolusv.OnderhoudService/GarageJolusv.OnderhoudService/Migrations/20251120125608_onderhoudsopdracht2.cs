using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GarageJolusv.OnderhoudService.Migrations
{
    /// <inheritdoc />
    public partial class onderhoudsopdracht2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Onderhoudsopdrachten",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AutoId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kenteken = table.Column<string>(type: "text", nullable: false),
                    NaamEigenaar = table.Column<string>(type: "text", nullable: false),
                    Kilometerstand = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Onderhoudsopdrachten", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Onderhoudsopdrachten");
        }
    }
}
