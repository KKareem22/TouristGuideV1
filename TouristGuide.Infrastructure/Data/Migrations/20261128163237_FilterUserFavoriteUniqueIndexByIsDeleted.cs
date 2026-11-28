using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TouristGuide.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class FilterUserFavoriteUniqueIndexByIsDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserFavorites_UserId_EntityType_EntityId",
                table: "UserFavorites");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavorites_UserId_EntityType_EntityId",
                table: "UserFavorites",
                columns: new[] { "UserId", "EntityType", "EntityId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserFavorites_UserId_EntityType_EntityId",
                table: "UserFavorites");

            migrationBuilder.CreateIndex(
                name: "IX_UserFavorites_UserId_EntityType_EntityId",
                table: "UserFavorites",
                columns: new[] { "UserId", "EntityType", "EntityId" },
                unique: true);
        }
    }
}
