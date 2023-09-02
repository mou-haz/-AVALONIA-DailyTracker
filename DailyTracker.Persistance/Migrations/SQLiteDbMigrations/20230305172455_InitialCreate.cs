#nullable disable
namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "history",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                table_affected = table.Column<string>(type: "TEXT", nullable: true),
                operation = table.Column<string>(type: "TEXT", nullable: true),
                add_info = table.Column<string>(type: "TEXT", nullable: true),
                date = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_history", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "notes",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                title = table.Column<string>(type: "TEXT", nullable: true),
                note = table.Column<byte[]>(type: "BLOB", nullable: true),
                lstupdt = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notes", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                title = table.Column<string>(type: "TEXT", nullable: true),
                description = table.Column<string>(type: "TEXT", nullable: false,defaultValue:string.Empty),
                category = table.Column<string>(type: "TEXT", nullable: true),
                notifDate = table.Column<string>(type: "TEXT", nullable: true),
                frequency = table.Column<int>(type: "INTEGER", nullable: true),
                freqDInt = table.Column<decimal>(type: "TEXT", nullable: false),
                repeat = table.Column<int>(type: "INTEGER", nullable: true),
                repeatInt = table.Column<int>(type: "INTEGER", nullable: false),
                donedate = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "processes",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", nullable: true),
                processname = table.Column<string>(type: "TEXT", nullable: true),
                nooutput = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_processes", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "settings",
            columns: table => new
            {
                serialnumber = table.Column<string>(type: "TEXT", nullable: false),
                mainpassword = table.Column<byte[]>(type: "BLOB", nullable: false),
                webpage = table.Column<string>(type: "TEXT", nullable: true),
                phone = table.Column<string>(type: "TEXT", nullable: true),
                email = table.Column<string>(type: "TEXT", nullable: true),
                address = table.Column<string>(type: "TEXT", nullable: true),
                name = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_settings", x => x.serialnumber);
            });

        migrationBuilder.CreateTable(
            name: "todos",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                duefrom = table.Column<string>(type: "TEXT", nullable: true),
                dueto = table.Column<string>(type: "TEXT", nullable: true),
                category = table.Column<string>(type: "TEXT", nullable: true),
                todo = table.Column<string>(type: "TEXT", nullable: true),
                addeddate = table.Column<string>(type: "TEXT", nullable: true),
                duedate = table.Column<string>(type: "TEXT", nullable: true),
                startdate = table.Column<string>(type: "TEXT", nullable: true),
                donedate = table.Column<string>(type: "TEXT", nullable: true),
                lstupdt = table.Column<string>(type: "TEXT", nullable: true),
                duration = table.Column<double>(type: "REAL", nullable: false),
                notes = table.Column<string>(type: "TEXT", nullable: true),
                chklist = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_todos", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "wallets",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                name = table.Column<string>(type: "TEXT", nullable: true),
                credit = table.Column<double>(type: "REAL", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wallets", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "shortcuts",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                parent_id = table.Column<int>(type: "INTEGER", nullable: false,defaultValue:0),
                name = table.Column<string>(type: "TEXT", nullable: true),
                shortcut = table.Column<string>(type: "TEXT", nullable: true),
                process = table.Column<int>(type: "INTEGER", nullable: false)
            },

            constraints: table =>
            {
                table.PrimaryKey("PK_shortcuts", x => x.id);
            });

        migrationBuilder.DropIndex(
            name: "IX_shortcuts_ParentId",
            table: "shortcuts");

        migrationBuilder.DropIndex(
            name: "IX_shortcuts_ProcessId",
            table: "shortcuts");

        migrationBuilder.UpdateColumn<int>(
            name: "parent_id",
            table: "shortcuts",
            type: "INTEGER",
            nullable: true,
            defaultValue: null);

        migrationBuilder.Sql(
            @$"Update shortcuts Set parent_id = null Where parent_id in 
                    (SELECT parent_id from shortcuts WHERE parent_id not in (SELECT id from shortcuts));");

        migrationBuilder.UpdateColumn<int>(
            name: "process",
            table: "shortcuts",
            type: "INTEGER",
            nullable: true,
            defaultValue: null);

        migrationBuilder.Sql(
            $@"Update shortcuts Set process = null Where process in 
                    (SELECT process from shortcuts WHERE process not in (SELECT id from processes));");

        migrationBuilder.CreateTable(
            name: "finances",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                wallet = table.Column<int>(type: "INTEGER", nullable: false),
                relatedentity = table.Column<string>(type: "TEXT", nullable: true),
                type = table.Column<int>(type: "INTEGER", nullable: true),
                category = table.Column<string>(type: "TEXT", nullable: true),
                due = table.Column<double>(type: "REAL", nullable: false),
                paid = table.Column<double>(type: "REAL", nullable: false),
                duedate = table.Column<string>(type: "TEXT", nullable: true),
                donedate = table.Column<string>(type: "TEXT", nullable: true),
                lstupdt = table.Column<string>(type: "TEXT", nullable: true),
                notes = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_finances", x => x.id);
                table.ForeignKey(
                    name: "FK_finances_wallets_wallet",
                    column: x => x.wallet,
                    principalTable: "wallets",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_finances_wallet",
            table: "finances",
            column: "wallet");

        migrationBuilder.CreateIndex(
            name: "IX_shortcuts_ParentId",
            table: "shortcuts",
            column: "parent_id");

        migrationBuilder.CreateIndex(
            name: "IX_shortcuts_ProcessId",
            table: "shortcuts",
            column: "process");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "finances");

        migrationBuilder.DropTable(
            name: "history");

        migrationBuilder.DropTable(
            name: "notes");

        migrationBuilder.DropTable(
            name: "notifications");

        migrationBuilder.DropTable(
            name: "settings");

        migrationBuilder.DropTable(
            name: "shortcuts");

        migrationBuilder.DropTable(
            name: "todos");

        migrationBuilder.DropTable(
            name: "wallets");

        migrationBuilder.DropTable(
            name: "processes");
    }
}
