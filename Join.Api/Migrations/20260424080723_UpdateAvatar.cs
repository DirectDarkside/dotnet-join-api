using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Join.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAvatar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Avatar",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Password = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Avatar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AvatarKanbanBoard",
                columns: table => new
                {
                    KanbanBoardsId = table.Column<int>(type: "integer", nullable: false),
                    MembersId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvatarKanbanBoard", x => new { x.KanbanBoardsId, x.MembersId });
                    table.ForeignKey(
                        name: "FK_AvatarKanbanBoard_Avatar_MembersId",
                        column: x => x.MembersId,
                        principalTable: "Avatar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AvatarKanbanBoard_KanbanBoards_KanbanBoardsId",
                        column: x => x.KanbanBoardsId,
                        principalTable: "KanbanBoards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvatarKanbanBoard_MembersId",
                table: "AvatarKanbanBoard",
                column: "MembersId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvatarKanbanBoard");

            migrationBuilder.DropTable(
                name: "Avatar");
        }
    }
}
