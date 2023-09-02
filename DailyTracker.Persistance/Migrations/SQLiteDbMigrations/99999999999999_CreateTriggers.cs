#nullable disable

namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class CreateTriggers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_todos_lastupdate AFTER UPDATE ON todos BEGIN UPDATE todos Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_checkpoints_lastupdate AFTER UPDATE ON checkpoints BEGIN UPDATE checkpoints Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_wallets_lastupdate AFTER UPDATE ON wallets BEGIN UPDATE wallets Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_finances_lastupdate AFTER UPDATE ON finances BEGIN UPDATE finances Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_shortcuts_lastupdate AFTER UPDATE ON shortcuts BEGIN UPDATE shortcuts Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_applogs_lastupdate AFTER UPDATE ON applogs BEGIN UPDATE applogs Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_process_lastupdate AFTER UPDATE ON processes BEGIN UPDATE processes Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_notifications_lastupdate AFTER UPDATE ON notifications BEGIN UPDATE notifications Set LastModified = datetime('now') WHERE id = old.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_notes_lastupdate AFTER UPDATE ON notes BEGIN UPDATE notes Set LastModified = datetime('now') WHERE id = old.id; END");

        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_todos_update_lastupdate AFTER INSERT ON todos BEGIN UPDATE todos Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_checkpoints_update_lastupdate AFTER INSERT ON checkpoints BEGIN UPDATE checkpoints Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_wallets_update_lastupdate AFTER INSERT ON wallets BEGIN UPDATE wallets Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_finances_update_lastupdate AFTER INSERT ON finances BEGIN UPDATE finances Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_shortcuts_update_lastupdate AFTER INSERT ON shortcuts BEGIN UPDATE shortcuts Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_applogs_update_lastupdate AFTER INSERT ON applogs BEGIN UPDATE applogs Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_process_update_lastupdate AFTER INSERT ON processes BEGIN UPDATE processes Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_notifications_update_lastupdate AFTER INSERT ON notifications BEGIN UPDATE notifications Set LastModified = datetime('now') WHERE id = new.id; END");
        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS insert_notes_update_lastupdate AFTER INSERT ON notes BEGIN UPDATE notes Set LastModified = datetime('now') WHERE id = new.id; END");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_todos_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_checkpoints_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_wallets_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_finances_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_shortcuts_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_applogs_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_process_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_notifications_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS update_notes_lastupdate");

        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_todos_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_checkpoints_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_wallets_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_finances_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_shortcuts_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_applogs_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_process_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_notifications_update_lastupdate");
        migrationBuilder.Sql("DROP TRIGGER if EXISTS insert_notes_update_lastupdate");
    }
}