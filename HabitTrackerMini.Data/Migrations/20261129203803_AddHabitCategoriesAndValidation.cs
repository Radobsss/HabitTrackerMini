using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HabitTrackerMini.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddHabitCategoriesAndValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                EXEC(N'
                    IF EXISTS (
                        SELECT 1 FROM [Habits]
                        WHERE DATALENGTH([Name]) > 200 OR DATALENGTH([Category]) > 120
                            OR DATALENGTH([Description]) > 1000 OR [WeeklyGoal] NOT BETWEEN 1 AND 7
                    )
                        THROW 50001, ''Correct existing habits that exceed the text limits or have an invalid weekly goal before migrating.'', 1;
                ');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Habits",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Habits",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Habits",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HabitCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false, collation: "Latin1_General_100_BIN2")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitCategories", x => x.Id);
                });

            // Move existing category names into the new table before dropping the text column.
            migrationBuilder.Sql("""
                EXEC(N'
                    INSERT INTO [HabitCategories] ([Name])
                    SELECT DISTINCT [Category] COLLATE Latin1_General_100_BIN2 FROM [Habits];

                    UPDATE habit
                    SET [CategoryId] = category.[Id]
                    FROM [Habits] AS habit
                    INNER JOIN [HabitCategories] AS category
                        ON habit.[Category] COLLATE Latin1_General_100_BIN2 = category.[Name];
                ');
                """);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Habits",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Habits");

            migrationBuilder.CreateIndex(
                name: "IX_Habits_CategoryId",
                table: "Habits",
                column: "CategoryId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Habits_WeeklyGoal",
                table: "Habits",
                sql: "[WeeklyGoal] BETWEEN 1 AND 7");

            migrationBuilder.CreateIndex(
                name: "IX_HabitCategories_Name",
                table: "HabitCategories",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Habits_HabitCategories_CategoryId",
                table: "Habits",
                column: "CategoryId",
                principalTable: "HabitCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Habits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.Sql("""
                EXEC(N'
                    UPDATE habit
                    SET [Category] = category.[Name]
                    FROM [Habits] AS habit
                    INNER JOIN [HabitCategories] AS category ON habit.[CategoryId] = category.[Id];
                ');
                """);

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Habits",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.DropForeignKey(
                name: "FK_Habits_HabitCategories_CategoryId",
                table: "Habits");

            migrationBuilder.DropTable(
                name: "HabitCategories");

            migrationBuilder.DropIndex(
                name: "IX_Habits_CategoryId",
                table: "Habits");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Habits_WeeklyGoal",
                table: "Habits");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Habits");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Habits",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Habits",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
