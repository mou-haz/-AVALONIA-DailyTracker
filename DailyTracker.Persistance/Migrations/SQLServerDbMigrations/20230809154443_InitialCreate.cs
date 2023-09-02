using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DailyTracker.Persistance.Migrations.SQLServerDbMigrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "applogs",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                IsRead = table.Column<int>(type: "int", nullable: false),
                Datetime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                Source = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Operation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_applogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BlobNote = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NotificationFirstDueDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FrequencyByDays = table.Column<double>(type: "float", nullable: false),
                NotificationLastDoneDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Repeat = table.Column<int>(type: "int", nullable: true),
                Frequency = table.Column<int>(type: "int", nullable: true),
                NumberOfRepititions = table.Column<int>(type: "int", nullable: false),
                NotificationLastDueDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NotificationNextDueDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NotificationFinalDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "processes",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Processname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                NoOutput = table.Column<int>(type: "int", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_processes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "settings",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                HashedMainpassword = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                SerialNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                WebPage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_settings", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "todos",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Duefrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Dueto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Todo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                AddedDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StartDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Duration = table.Column<double>(type: "float", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DoneDate = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_todos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "wallets",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Credit = table.Column<double>(type: "float", nullable: false),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_wallets", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notepoints",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                NoteId = table.Column<long>(type: "bigint", nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Value = table.Column<double>(type: "float", nullable: false),
                Datetime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
            });

        migrationBuilder.CreateTable(
            name: "shortcuts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Info = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ProcessId = table.Column<long>(type: "bigint", nullable: true),
                ParentId = table.Column<long>(type: "bigint", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    onDelete: ReferentialAction.NoAction);
            });

        migrationBuilder.CreateTable(
            name: "checkpoints",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                TodoId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CheckpointStartdate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CheckpointDonedate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
            });

        migrationBuilder.CreateTable(
            name: "finances",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                Relatedentity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Type = table.Column<int>(type: "int", nullable: true),
                WalletId = table.Column<long>(type: "bigint", nullable: false),
                TransferWalletId = table.Column<long>(type: "bigint", nullable: true),
                Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Due = table.Column<double>(type: "float", nullable: false),
                Paid = table.Column<double>(type: "float", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                LastModified = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DueDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DoneDate = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
            });

        migrationBuilder.CreateTable(
            name: "shortcutsaccesshistory",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false),
                ShortcutId = table.Column<long>(type: "bigint", nullable: false),
                Datetime = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
            });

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
