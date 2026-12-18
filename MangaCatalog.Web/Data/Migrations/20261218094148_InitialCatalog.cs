using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MangaCatalog.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mangakas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Surname = table.Column<string>(type: "text", nullable: false),
                    BirthYear = table.Column<int>(type: "integer", nullable: false),
                    DebutYear = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mangakas", x => x.Id);
                    table.CheckConstraint("ck_debut", "\"BirthYear\" >= 1700 AND \"DebutYear\" >= \"BirthYear\" + 10");
                });

            migrationBuilder.CreateTable(
                name: "mangas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MangakaId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Genre = table.Column<string>(type: "text", nullable: false),
                    VolumesCount = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    ReleaseYear = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mangas", x => x.Id);
                    table.CheckConstraint("ck_release_year", "\"ReleaseYear\" >= 1700");
                    table.CheckConstraint("ck_status", "\"Status\" IN ('ongoing','completed','hiatus','cancelled')");
                    table.CheckConstraint("ck_volumes", "\"VolumesCount\" BETWEEN 1 AND 250");
                    table.ForeignKey(
                        name: "FK_mangas_mangakas_MangakaId",
                        column: x => x.MangakaId,
                        principalTable: "mangakas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_mangas_MangakaId",
                table: "mangas",
                column: "MangakaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "mangas");

            migrationBuilder.DropTable(
                name: "mangakas");
        }
    }
}
