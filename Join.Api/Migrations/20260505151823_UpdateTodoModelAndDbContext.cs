using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Join.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTodoModelAndDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Todos_AuthorId",
                table: "Todos",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todos_Avatar_AuthorId",
                table: "Todos",
                column: "AuthorId",
                principalTable: "Avatar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todos_Avatar_AuthorId",
                table: "Todos");

            migrationBuilder.DropIndex(
                name: "IX_Todos_AuthorId",
                table: "Todos");
        }
    }
}
