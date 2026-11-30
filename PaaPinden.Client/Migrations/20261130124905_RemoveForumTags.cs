using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaaPinden.Migrations
{
    /// <inheritdoc />
    public partial class RemoveForumTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove only the tag column. Keep the forum posts in the table.
            migrationBuilder.DropColumn(
                name: "Tags",
                table: "ForumPosts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "ForumPosts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }
    }
}
