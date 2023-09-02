using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyTracker.Persistance.Migrations.MySQlDbMigrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "applogs",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                IsRead = table.Column<int>(type: "int", nullable: false),
                Datetime = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Type = table.Column<int>(type: "int", nullable: false),
                Source = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Operation = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Message = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_applogs", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "notes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                BlobNote = table.Column<byte[]>(type: "longblob", nullable: true),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notes", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "notifications",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Category = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NotificationFirstDueDate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FrequencyByDays = table.Column<double>(type: "double", nullable: false),
                NotificationLastDoneDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Repeat = table.Column<int>(name:"RepeatProperty",type: "int", nullable: true),
                Frequency = table.Column<int>(type: "int", nullable: true),
                NumberOfRepititions = table.Column<int>(type: "int", nullable: false),
                NotificationLastDueDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NotificationNextDueDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NotificationFinalDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "processes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Processname = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NoOutput = table.Column<int>(type: "int", nullable: true),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_processes", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "settings",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                HashedMainpassword = table.Column<byte[]>(type: "longblob", nullable: true),
                SerialNumber = table.Column<string>(type: "varchar(255)", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                WebPage = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Phone = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Address = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Email = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                UserName = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_settings", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "todos",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Duefrom = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Dueto = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Category = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Todo = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                AddedDate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                StartDate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Duration = table.Column<double>(type: "double", nullable: false),
                Notes = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DueDate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DoneDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_todos", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "wallets",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Credit = table.Column<double>(type: "double", nullable: false),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wallets", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "notepoints",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                NoteId = table.Column<long>(type: "bigint", nullable: false),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Value = table.Column<double>(type: "double", nullable: false),
                Datetime = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notepoints", x => x.Id);
                table.ForeignKey(
                    name: "FK_notepoints_notes_NoteId",
                    column: x => x.NoteId,
                    principalTable: "notes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "shortcuts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Info = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ProcessId = table.Column<long>(type: "bigint", nullable: true),
                ParentId = table.Column<long>(type: "bigint", nullable: true),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_shortcuts", x => x.Id);
                table.ForeignKey(
                    name: "FK_shortcuts_processes_ProcessId",
                    column: x => x.ProcessId,
                    principalTable: "processes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_shortcuts_shortcuts_ParentId",
                    column: x => x.ParentId,
                    principalTable: "shortcuts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "checkpoints",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                TodoId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CheckpointStartdate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CheckpointDonedate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_checkpoints", x => x.Id);
                table.ForeignKey(
                    name: "FK_checkpoints_todos_TodoId",
                    column: x => x.TodoId,
                    principalTable: "todos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "finances",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Relatedentity = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Type = table.Column<int>(type: "int", nullable: true),
                WalletId = table.Column<long>(type: "bigint", nullable: false),
                TransferWalletId = table.Column<long>(type: "bigint", nullable: true),
                Category = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Due = table.Column<double>(type: "double", nullable: false),
                Paid = table.Column<double>(type: "double", nullable: false),
                Notes = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastModified = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DueDate = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DoneDate = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_finances", x => x.Id);
                table.ForeignKey(
                    name: "FK_finances_wallets_TransferWalletId",
                    column: x => x.TransferWalletId,
                    principalTable: "wallets",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_finances_wallets_WalletId",
                    column: x => x.WalletId,
                    principalTable: "wallets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "shortcutsaccesshistory",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                ShortcutId = table.Column<long>(type: "bigint", nullable: false),
                Datetime = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_shortcutsaccesshistory", x => x.Id);
                table.ForeignKey(
                    name: "FK_shortcutsaccesshistory_shortcuts_ShortcutId",
                    column: x => x.ShortcutId,
                    principalTable: "shortcuts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_applogs_Id",
            table: "applogs",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_checkpoints_Id",
            table: "checkpoints",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_checkpoints_TodoId",
            table: "checkpoints",
            column: "TodoId");

        migrationBuilder.CreateIndex(
            name: "IX_finances_Id",
            table: "finances",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_finances_TransferWalletId",
            table: "finances",
            column: "TransferWalletId");

        migrationBuilder.CreateIndex(
            name: "IX_finances_WalletId",
            table: "finances",
            column: "WalletId");

        migrationBuilder.CreateIndex(
            name: "IX_notepoints_Id",
            table: "notepoints",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_notepoints_NoteId",
            table: "notepoints",
            column: "NoteId");

        migrationBuilder.CreateIndex(
            name: "IX_notes_Id",
            table: "notes",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_notifications_Id",
            table: "notifications",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_processes_Id",
            table: "processes",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_settings_Id",
            table: "settings",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_settings_SerialNumber",
            table: "settings",
            column: "SerialNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_shortcuts_Id",
            table: "shortcuts",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_shortcuts_ParentId",
            table: "shortcuts",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_shortcuts_ProcessId",
            table: "shortcuts",
            column: "ProcessId");

        migrationBuilder.CreateIndex(
            name: "IX_shortcutsaccesshistory_Id",
            table: "shortcutsaccesshistory",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_shortcutsaccesshistory_ShortcutId",
            table: "shortcutsaccesshistory",
            column: "ShortcutId");

        migrationBuilder.CreateIndex(
            name: "IX_todos_Id",
            table: "todos",
            column: "Id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_wallets_Id",
            table: "wallets",
            column: "Id",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "applogs");

        migrationBuilder.DropTable(
            name: "checkpoints");

        migrationBuilder.DropTable(
            name: "finances");

        migrationBuilder.DropTable(
            name: "notepoints");

        migrationBuilder.DropTable(
            name: "notifications");

        migrationBuilder.DropTable(
            name: "settings");

        migrationBuilder.DropTable(
            name: "shortcutsaccesshistory");

        migrationBuilder.DropTable(
            name: "todos");

        migrationBuilder.DropTable(
            name: "wallets");

        migrationBuilder.DropTable(
            name: "notes");

        migrationBuilder.DropTable(
            name: "shortcuts");

        migrationBuilder.DropTable(
            name: "processes");
    }
}
