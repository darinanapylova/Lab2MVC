using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MojePrzepisy.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Ingredients = table.Column<string>(type: "TEXT", nullable: false),
                    Instructions = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    isUserAdded = table.Column<bool>(type: "INTEGER", nullable: false),
                    isFavorite = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "Id", "Category", "Ingredients", "Instructions", "Name", "isFavorite", "isUserAdded" },
                values: new object[,]
                {
                    { 1, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 1", false, false },
                    { 2, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 2", false, false },
                    { 3, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 3", false, false },
                    { 4, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 4", false, false },
                    { 5, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 5", false, false },
                    { 6, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 6", false, false },
                    { 7, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 7", false, false },
                    { 8, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 8", false, false },
                    { 9, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 9", false, false },
                    { 10, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 10", false, false },
                    { 11, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 11", false, false },
                    { 12, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 12", false, false },
                    { 13, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 13", false, false },
                    { 14, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 14", false, false },
                    { 15, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 15", false, false },
                    { 16, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 16", false, false },
                    { 17, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 17", false, false },
                    { 18, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 18", false, false },
                    { 19, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 19", false, false },
                    { 20, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 20", false, false },
                    { 21, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 21", false, false },
                    { 22, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 22", false, false },
                    { 23, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 23", false, false },
                    { 24, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 24", false, false },
                    { 25, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 25", false, false },
                    { 26, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 26", false, false },
                    { 27, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 27", false, false },
                    { 28, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 28", false, false },
                    { 29, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 29", false, false },
                    { 30, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 30", false, false },
                    { 31, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 31", false, false },
                    { 32, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 32", false, false },
                    { 33, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 33", false, false },
                    { 34, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 34", false, false },
                    { 35, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 35", false, false },
                    { 36, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 36", false, false },
                    { 37, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 37", false, false },
                    { 38, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 38", false, false },
                    { 39, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 39", false, false },
                    { 40, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 40", false, false },
                    { 41, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 41", false, false },
                    { 42, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 42", false, false },
                    { 43, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 43", false, false },
                    { 44, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 44", false, false },
                    { 45, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 45", false, false },
                    { 46, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 46", false, false },
                    { 47, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 47", false, false },
                    { 48, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 48", false, false },
                    { 49, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 49", false, false },
                    { 50, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 50", false, false },
                    { 51, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 51", false, false },
                    { 52, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 52", false, false },
                    { 53, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 53", false, false },
                    { 54, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 54", false, false },
                    { 55, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 55", false, false },
                    { 56, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 56", false, false },
                    { 57, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 57", false, false },
                    { 58, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 58", false, false },
                    { 59, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 59", false, false },
                    { 60, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 60", false, false },
                    { 61, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 61", false, false },
                    { 62, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 62", false, false },
                    { 63, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 63", false, false },
                    { 64, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 64", false, false },
                    { 65, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 65", false, false },
                    { 66, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 66", false, false },
                    { 67, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 67", false, false },
                    { 68, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 68", false, false },
                    { 69, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 69", false, false },
                    { 70, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 70", false, false },
                    { 71, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 71", false, false },
                    { 72, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 72", false, false },
                    { 73, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 73", false, false },
                    { 74, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 74", false, false },
                    { 75, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 75", false, false },
                    { 76, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 76", false, false },
                    { 77, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 77", false, false },
                    { 78, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 78", false, false },
                    { 79, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 79", false, false },
                    { 80, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 80", false, false },
                    { 81, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 81", false, false },
                    { 82, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 82", false, false },
                    { 83, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 83", false, false },
                    { 84, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 84", false, false },
                    { 85, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 85", false, false },
                    { 86, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 86", false, false },
                    { 87, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 87", false, false },
                    { 88, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 88", false, false },
                    { 89, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 89", false, false },
                    { 90, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 90", false, false },
                    { 91, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 91", false, false },
                    { 92, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 92", false, false },
                    { 93, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 93", false, false },
                    { 94, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 94", false, false },
                    { 95, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 95", false, false },
                    { 96, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 96", false, false },
                    { 97, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 97", false, false },
                    { 98, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 98", false, false },
                    { 99, "Śniadanie", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 99", false, false },
                    { 100, "Obiad", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 100", false, false },
                    { 101, "Kolacja", "Składnik 1, Składnik 2, Składnik 3", "Krok 1: Przygotuj wszystko. Krok 2: Gotuj. Krok 3: Podawaj.", "Przepis na danie 101", false, false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Recipes");
        }
    }
}
