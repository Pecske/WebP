using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebP.Migrations
{
    /// <inheritdoc />
    public partial class AddBookBorrow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookCount",
                table: "User",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BookBorrow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookBorrow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookBorrow_Book_BookId",
                        column: x => x.BookId,
                        principalTable: "Book",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookBorrow_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookBorrow_BookId",
                table: "BookBorrow",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BookBorrow_UserId",
                table: "BookBorrow",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookBorrow");

            migrationBuilder.DropColumn(
                name: "BookCount",
                table: "User");
        }
    }
}
