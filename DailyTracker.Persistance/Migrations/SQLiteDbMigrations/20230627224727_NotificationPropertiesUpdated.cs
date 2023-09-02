using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class NotificationPropertiesUpdated : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "NotificationDate",
            table: "notifications",
            newName: "NotificationFirstDueDate");

        migrationBuilder.RenameColumn(
            name: "DoneDate",
            table: "notifications",
            newName: "NotificationLastDoneDate");
        
        migrationBuilder.AddColumn<string>(
            name: "NotificationFinalDate",
            table: "notifications",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "NotificationNextDueDate",
            table: "notifications",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "NotificationLastDueDate",
            table: "notifications",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "NotificationFinalDate",
            table: "notifications");

        migrationBuilder.DropColumn(
            name: "NotificationNextDueDate",
            table: "notifications");

        migrationBuilder.DropColumn(
            name: "NotificationLastDueDate",
            table: "notifications");

        migrationBuilder.RenameColumn(
            name: "NotificationLastDoneDate",
            table: "notifications",
            newName: "DoneDate");

        migrationBuilder.RenameColumn(
            name: "NotificationFirstDueDate",
            table: "notifications",
            newName: "NotificationDate");
    }
}
