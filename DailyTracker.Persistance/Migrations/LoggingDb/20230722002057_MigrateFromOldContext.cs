#nullable disable

namespace DailyTracker.Persistance.Migrations.LoggingDb;

/// <inheritdoc />
public partial class MigrateFromOldContext : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        var _applogsMaxCount = 20000;

        migrationBuilder.MigrateApplogsRecords();

        migrationBuilder.Sql($"CREATE TRIGGER if not EXISTS checks_applogs_count_after_insert AFTER INSERT ON applogs BEGIN DELETE FROM applogs WHERE datetime < (SELECT datetime FROM applogs ORDER BY datetime DESC LIMIT {_applogsMaxCount - 1}, 1); END");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.ReverseMigrateApplogsRecords();
        
        migrationBuilder.Sql("DROP TRIGGER if EXISTS checks_applogs_count_after_insert");
    }
}
