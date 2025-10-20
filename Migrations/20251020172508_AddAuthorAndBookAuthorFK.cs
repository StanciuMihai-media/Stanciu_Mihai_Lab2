using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Stanciu_Mihai_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthorAndBookAuthorFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('Book', 'Author') IS NOT NULL
BEGIN
    DECLARE @dc sysname;
    SELECT @dc = d.name
    FROM sys.default_constraints d
    JOIN sys.columns c ON d.parent_object_id = c.object_id AND d.parent_column_id = c.column_id
    WHERE d.parent_object_id = OBJECT_ID('Book') AND c.name = 'Author';
    IF @dc IS NOT NULL EXEC('ALTER TABLE [Book] DROP CONSTRAINT [' + @dc + ']');
    ALTER TABLE [Book] DROP COLUMN [Author];
END
");

            migrationBuilder.CreateTable(
                name: "Author",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: ""),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.ID);
                });

            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "Book",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM Author WHERE FirstName='Unknown' AND LastName='Unknown')
    INSERT INTO Author (FirstName, LastName) VALUES ('Unknown','Unknown');
UPDATE b
SET b.AuthorID = a.ID
FROM Book b
CROSS APPLY (SELECT TOP 1 ID FROM Author WHERE FirstName='Unknown' AND LastName='Unknown') a
WHERE b.AuthorID IS NULL;
");

            migrationBuilder.Sql("ALTER TABLE [Book] ALTER COLUMN [AuthorID] int NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Book_AuthorID",
                table: "Book",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Book_Author_AuthorID",
                table: "Book",
                column: "AuthorID",
                principalTable: "Author",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Book_Author_AuthorID",
                table: "Book");

            migrationBuilder.DropIndex(
                name: "IX_Book_AuthorID",
                table: "Book");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "Book");

            migrationBuilder.DropTable(
                name: "Author");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
