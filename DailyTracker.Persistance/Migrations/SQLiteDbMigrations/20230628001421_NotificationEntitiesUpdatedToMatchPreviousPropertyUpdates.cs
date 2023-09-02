using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class NotificationEntitiesUpdatedToMatchPreviousPropertyUpdates : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateNotificationsToStoreDates();
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {

    }
}
