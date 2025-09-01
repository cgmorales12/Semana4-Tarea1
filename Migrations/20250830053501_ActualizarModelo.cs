using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gestion_clubs.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Deporte",
                table: "Registros",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Registros_ClubId",
                table: "Registros",
                column: "ClubId");

            migrationBuilder.CreateIndex(
                name: "IX_Registros_MiembroId",
                table: "Registros",
                column: "MiembroId");

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Clubes_ClubId",
                table: "Registros",
                column: "ClubId",
                principalTable: "Clubes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Registros_Miembros_MiembroId",
                table: "Registros",
                column: "MiembroId",
                principalTable: "Miembros",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Clubes_ClubId",
                table: "Registros");

            migrationBuilder.DropForeignKey(
                name: "FK_Registros_Miembros_MiembroId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_ClubId",
                table: "Registros");

            migrationBuilder.DropIndex(
                name: "IX_Registros_MiembroId",
                table: "Registros");

            migrationBuilder.AlterColumn<string>(
                name: "Deporte",
                table: "Registros",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
