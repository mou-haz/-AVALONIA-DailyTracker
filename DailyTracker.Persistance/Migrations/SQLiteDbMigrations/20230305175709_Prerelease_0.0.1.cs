#nullable disable
namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class Prerelease_001 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        #region Todos

        migrationBuilder.RenameColumn(
            name: "todo",
            table: "todos",
            newName: "Todo");

        migrationBuilder.RenameColumn(
            name: "duration",
            table: "todos",
            newName: "Duration");

        migrationBuilder.RenameColumn(
            name: "dueto",
            table: "todos",
            newName: "Dueto");

        migrationBuilder.RenameColumn(
            name: "duefrom",
            table: "todos",
            newName: "Duefrom");

        migrationBuilder.RenameColumn(
            name: "category",
            table: "todos",
            newName: "Category");

        migrationBuilder.RenameColumn(
            name: "notes",
            table: "todos",
            newName: "Notes");

        migrationBuilder.RenameColumn(
            name: "addeddate",
            table: "todos",
            newName: "AddedDate");

        migrationBuilder.AddColumn<string>(
            name: "temp_AddedDate",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("todos", "AddedDate", "temp_AddedDate")}
                    
                    Update todos 
                    SET AddedDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("AddedDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "duedate",
            table: "todos",
            newName: "DueDate");

        migrationBuilder.AddColumn<string>(
            name: "temp_DueDate",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("todos", "DueDate", "temp_DueDate")}
                    Update todos 
                    SET DueDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("DueDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "lstupdt",
            table: "todos",
            newName: "LastModified");

        migrationBuilder.AddColumn<string>(
            name: "temp_LastModified",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("todos", "LastModified", "temp_LastModified")}
                    Update todos 
                    SET LastModified = {ExtensionsMethodsHelper.GetAdjustedDatetime("LastModified")}"
           );

        migrationBuilder.RenameColumn(
            name: "startdate",
            table: "todos",
            newName: "StartDate");

        migrationBuilder.AddColumn<string>(
            name: "temp_StartDate",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("todos", "StartDate", "temp_StartDate")}
                    Update todos 
                    SET StartDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("StartDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "donedate",
            table: "todos",
            newName: "DoneDate");

        migrationBuilder.Sql(
           $@"
                    Update todos 
                    SET DoneDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("DoneDate")}"
           );

        #endregion

        #region Checkpoints
        migrationBuilder.CreateTable(
            name: "checkpoints",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Todo_id = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: true),
                Check_Startdate = table.Column<string>(type: "TEXT", nullable: false),
                Check_Donedate = table.Column<string>(type: "TEXT", nullable: true),
                Last_update = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_checkpoints", x => x.id);
                table.ForeignKey(
                    name: "FK_checkpoints_todos_Todo_id",
                    column: x => x.Todo_id,
                    principalTable: "todos",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_checkpoints_Todo_id",
            table: "checkpoints",
            column: "Todo_id");

        #endregion

        #region Wallets

        migrationBuilder.RenameColumn(
            name: "name",
            table: "wallets",
            newName: "Name");

        migrationBuilder.RenameColumn(
            name: "credit",
            table: "wallets",
            newName: "Credit");

        migrationBuilder.RenameColumn(
            name: "credit",
            table: "wallets",
            newName: "Credit");

        migrationBuilder.AddColumn<string>(
            name: "LastModified",
            table: "wallets",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        #endregion

        #region Finances

        migrationBuilder.RenameColumn(
            name: "type",
            table: "finances",
            newName: "Type");

        migrationBuilder.RenameColumn(
            name: "relatedentity",
            table: "finances",
            newName: "Relatedentity");

        migrationBuilder.RenameColumn(
            name: "paid",
            table: "finances",
            newName: "Paid");

        migrationBuilder.RenameColumn(
            name: "notes",
            table: "finances",
            newName: "Notes");

        migrationBuilder.RenameColumn(
            name: "due",
            table: "finances",
            newName: "Due");

        migrationBuilder.RenameColumn(
            name: "category",
            table: "finances",
            newName: "Category");

        migrationBuilder.RenameColumn(
            name: "wallet",
            table: "finances",
            newName: "WalletId");

        //migrationBuilder.RenameIndex(
        //    name: "IX_finances_wallet",
        //    table: "finances",
        //    newName: "IX_finances_WalletId");

        migrationBuilder.DropForeignKey(
            name: "FK_finances_wallets_wallet",
            table: "finances");

        migrationBuilder.RenameColumn(
           name: "donedate",
           table: "finances",
           newName: "DoneDate");

        migrationBuilder.Sql(
           $@"
                    Update finances 
                    SET DoneDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("DoneDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "duedate",
            table: "finances",
            newName: "DueDate");

        migrationBuilder.AddColumn<string>(
            name: "temp_DueDate",
            table: "finances",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("finances", "DueDate", "temp_DueDate")}
                    Update finances 
                    SET DueDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("DueDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "lstupdt",
            table: "finances",
            newName: "LastModified");

        migrationBuilder.AddColumn<string>(
            name: "temp_LastModified",
            table: "finances",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("finances", "LastModified", "temp_LastModified")}
                    Update finances 
                    SET LastModified = {ExtensionsMethodsHelper.GetAdjustedDatetime("LastModified")}"
           );

        migrationBuilder.AddForeignKey(
            name: "FK_finances_wallets_WalletId",
            table: "finances",
            column: "WalletId",
            principalTable: "wallets",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        #endregion

        #region Shortcuts

        migrationBuilder.DropForeignKey(
            name: "FK_shortcuts_processes_process",
            table: "shortcuts");

        migrationBuilder.DropForeignKey(
            name: "FK_shortcuts_shortcuts_parent_id",
            table: "shortcuts");

        migrationBuilder.RenameColumn(
            name: "parent_id",
            table: "shortcuts",
            newName: "ParentId");

        migrationBuilder.RenameColumn(
            name: "name",
            table: "shortcuts",
            newName: "Name");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "shortcuts",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "shortcut",
            table: "shortcuts",
            newName: "Info");

        migrationBuilder.RenameColumn(
            name: "process",
            table: "shortcuts",
            newName: "ProcessId");

        //migrationBuilder.RenameIndex(
        //    name: "IX_shortcuts_parent_id",
        //    table: "shortcuts",
        //    newName: "IX_shortcuts_ParentId");

        //migrationBuilder.RenameIndex(
        //    name: "IX_shortcuts_process",
        //    table: "shortcuts",
        //    newName: "IX_shortcuts_ProcessId");

        migrationBuilder.AddColumn<string>(
            name: "LastModified",
            table: "shortcuts",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddForeignKey(
            name: "FK_shortcuts_process_ProcessId",
            table: "shortcuts",
            column: "ProcessId",
            principalTable: "processes",
            principalColumn: "id",
            onDelete: ReferentialAction.SetNull);

        migrationBuilder.AddForeignKey(
           name: "FK_shortcuts_shortcuts_ParentId",
           table: "shortcuts",
           column: "ParentId",
           principalTable: "shortcuts",
           principalColumn: "id",
           onDelete: ReferentialAction.SetNull);

        #endregion

        #region AppLog

        migrationBuilder.RenameTable(
            name: "history",
            newName: "applogs");

        migrationBuilder.DropPrimaryKey("PK_history", "applogs");
        migrationBuilder.AddPrimaryKey("PK_applogs", "applogs", "id");

        migrationBuilder.RenameColumn(
            name: "table_affected",
            table: "applogs",
            newName: "Source");

        migrationBuilder.RenameColumn(
            name: "operation",
            table: "applogs",
            newName: "Operation");

        migrationBuilder.AddColumn<string>(
            name: "temp_Operation",
            table: "applogs",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("applogs", "Operation", "temp_Operation"));

        migrationBuilder.RenameColumn(
            name: "add_info",
            table: "applogs",
            newName: "Description");

        migrationBuilder.AddColumn<string>(
           name: "temp_Description",
           table: "applogs",
           nullable: false,
           defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("applogs", "Description", "temp_Description"));

        migrationBuilder.RenameColumn(
            name: "date",
            table: "applogs",
            newName: "Datetime");

        migrationBuilder.AddColumn<string>(
           name: "temp_Datetime",
           table: "applogs",
           nullable: false,
           defaultValue: "");

        migrationBuilder.Sql(
           $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("applogs", "Datetime", "temp_Datetime")}
                    Update applogs 
                    SET Datetime = {ExtensionsMethodsHelper.GetAdjustedDatetime("Datetime")}"
           );

        migrationBuilder.AddColumn<int>(name: "IsRead", table: "applogs", type: "INTEGER", nullable: false, defaultValue: 0);

        migrationBuilder.AddColumn<int>(name: "Type", table: "applogs", type: "INTEGER", nullable: false, defaultValue: 0);

        migrationBuilder.AddColumn<string>(name: "User", table: "applogs", type: "INTEGER", nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<string>(name: "Message", table: "applogs", type: "INTEGER", nullable: false, defaultValue: "");
        migrationBuilder.AddColumn<string>(name: "LastModified", table: "applogs", type: "INTEGER", nullable: false, defaultValue: "");

        #endregion

        #region Process

        migrationBuilder.RenameColumn(
            name: "processname",
            table: "processes",
            newName: "Processname");

        migrationBuilder.RenameColumn(
            name: "nooutput",
            table: "processes",
            newName: "NoOutput");

        migrationBuilder.RenameColumn(
            name: "name",
            table: "processes",
            newName: "Name");

        migrationBuilder.AddColumn<int>(
           name: "tmep_NoOutput",
           table: "processes",
           type: "INTEGER",
           nullable: true);

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("processes", "NoOutput", "tmep_NoOutput"));

        migrationBuilder.AddColumn<string>(
            name: "LastModified",
            table: "processes",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        #endregion

        #region Notifications

        migrationBuilder.RenameColumn(
            name: "donedate",
            table: "notifications",
            newName: "DoneDate");

        migrationBuilder.Sql(
           $@"
                    Update notifications 
                    SET DoneDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("DoneDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "title",
            table: "notifications",
            newName: "Title");

        migrationBuilder.RenameColumn(
            name: "repeat",
            table: "notifications",
            newName: "Repeat");

        migrationBuilder.RenameColumn(
            name: "frequency",
            table: "notifications",
            newName: "Frequency");

        migrationBuilder.RenameColumn(
            name: "description",
            table: "notifications",
            newName: "Description");

        migrationBuilder.RenameColumn(
            name: "category",
            table: "notifications",
            newName: "Category");

        migrationBuilder.RenameColumn(
            name: "repeatInt",
            table: "notifications",
            newName: "NumberOfRepititions");

        migrationBuilder.RenameColumn(
            name: "notifDate",
            table: "notifications",
            newName: "NotificationDate");

        migrationBuilder.Sql(
           $@"
                    Update notifications 
                    SET NotificationDate = {ExtensionsMethodsHelper.GetAdjustedDatetime("NotificationDate")}"
           );

        migrationBuilder.RenameColumn(
            name: "freqDInt",
            table: "notifications",
            newName: "FrequencyByDays");

        migrationBuilder.AddColumn<string>(
            name: "LastModified",
            table: "notifications",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        #endregion

        #region Notes

        migrationBuilder.RenameColumn(
            name: "lstupdt",
            table: "notes",
            newName: "LastModified");

        migrationBuilder.AddColumn<string>(
            name: "temp_LastModified",
            table: "notes",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(
            $@"
                    {ExtensionsMethodsHelper.GetAlterColumnSql("notes", "LastModified", "temp_LastModified")}
                    Update notes 
                    SET LastModified = {ExtensionsMethodsHelper.GetAdjustedDatetime("LastModified")}"
            );

        migrationBuilder.RenameColumn(
            name: "title",
            table: "notes",
            newName: "Title");

        migrationBuilder.RenameColumn(
            name: "note",
            table: "notes",
            newName: "BlobNote");

        #endregion

        #region Notepoints
        migrationBuilder.CreateTable(
            name: "notepoints",
            columns: table => new
            {
                id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                NoteId = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Value = table.Column<double>(type: "REAL", nullable: false),
                Datetime = table.Column<string>(type: "TEXT", nullable: false),
                LastModified = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notepoints", x => x.id);
                table.ForeignKey(
                    name: "FK_notepoints_notes_NoteId",
                    column: x => x.NoteId,
                    principalTable: "notes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_notepoints_NoteId",
            table: "notepoints",
            column: "NoteId");

        migrationBuilder.Sql("CREATE TRIGGER if not EXISTS update_notepoints_lastupdate AFTER UPDATE ON notepoints BEGIN UPDATE notepoints Set LastModified = datetime('now') WHERE id = old.id; END");
        #endregion

        #region ShortcutAccess
        migrationBuilder.CreateTable(
            name: "shortcutsaccesshistory",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ShortcutId = table.Column<int>(type: "INTEGER", nullable: false),
                Datetime = table.Column<string>(type: "TEXT", nullable: false)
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
            name: "IX_shortcutsaccesshistory_ShortcutId",
            table: "shortcutsaccesshistory",
            column: "ShortcutId");

        #endregion

        #region Setting

        migrationBuilder.AddColumn<string>(
            name: "LastModified",
            table: "settings",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.RenameColumn(
            name: "mainpassword",
            table: "settings",
            newName: "HashedMainpassword");

        migrationBuilder.RenameColumn(
            name: "address",
            table: "settings",
            newName: "Address");

        migrationBuilder.RenameColumn(
            name: "email",
            table: "settings",
            newName: "Email");

        migrationBuilder.RenameColumn(
            name: "phone",
            table: "settings",
            newName: "Phone");

        migrationBuilder.RenameColumn(
            name: "name",
            table: "settings",
            newName: "UserName");

        migrationBuilder.RenameColumn(
            name: "webpage",
            table: "settings",
            newName: "Webpage");

        migrationBuilder.RenameColumn(
                name: "serialnumber",
                table: "settings",
                newName: "SerialNumber");

        migrationBuilder.AddColumn<long>(
            name: "Id",
            table: "settings",
            type: "INTEGER",
            nullable: false,
            defaultValue:0);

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

        #endregion
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        #region Todos

        migrationBuilder.RenameColumn(
            name: "Todo",
            table: "todos",
            newName: "todo");

        migrationBuilder.RenameColumn(
            name: "Duration",
            table: "todos",
            newName: "duration");

        migrationBuilder.RenameColumn(
            name: "Dueto",
            table: "todos",
            newName: "dueto");

        migrationBuilder.RenameColumn(
            name: "Duefrom",
            table: "todos",
            newName: "duefrom");

        migrationBuilder.RenameColumn(
            name: "Category",
            table: "todos",
            newName: "category");

        migrationBuilder.RenameColumn(
            name: "Notes",
            table: "todos",
            newName: "notes");

        migrationBuilder.RenameColumn(
            name: "AddedDate",
            table: "todos",
            newName: "addeddate");

        migrationBuilder.AddColumn<string>(
            name: "temp_addeddate",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("todos", "addeddate", "temp_addeddate"));

        migrationBuilder.RenameColumn(
            name: "DueDate",
            table: "todos",
            newName: "duedate");

        migrationBuilder.AddColumn<string>(
            name: "temp_duedate",
            table: "todos",
            type: "TEXT",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("todos", "duedate", "temp_duedate"));

        migrationBuilder.RenameColumn(
            name: "LastModified",
            table: "todos",
            newName: "lstupdt");

        migrationBuilder.AddColumn<string>(
            name: "temp_lstupdt",
            table: "todos",
            type: "TEXT",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("todos", "lstupdt", "temp_lstupdt"));

        migrationBuilder.RenameColumn(
            name: "StartDate",
            table: "todos",
            newName: "startdate");

        migrationBuilder.AddColumn<string>(
            name: "temp_startdate",
            table: "todos",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("todos", "startdate", "temp_startdate"));

        migrationBuilder.RenameColumn(
            name: "DoneDate",
            table: "todos",
            newName: "donedate");

        #endregion

        #region Checkpoints
        migrationBuilder.DropIndex(
            name: "IX_checkpoints_Todo_id",
            table: "checkpoints");

        migrationBuilder.DropTable(name: "checkpoints");

        #endregion

        #region Wallets

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "wallets",
            newName: "name");

        migrationBuilder.RenameColumn(
            name: "Credit",
            table: "wallets",
            newName: "credit");

        migrationBuilder.DropColumn(
            name: "LastModified",
            table: "wallets");

        #endregion

        #region Finances

        migrationBuilder.RenameColumn(
            name: "Type",
            table: "finances",
            newName: "type");

        migrationBuilder.RenameColumn(
            name: "Relatedentity",
            table: "finances",
            newName: "relatedentity");

        migrationBuilder.RenameColumn(
            name: "Paid",
            table: "finances",
            newName: "paid");

        migrationBuilder.RenameColumn(
            name: "Notes",
            table: "finances",
            newName: "notes");

        migrationBuilder.RenameColumn(
            name: "Due",
            table: "finances",
            newName: "due");

        migrationBuilder.RenameColumn(
            name: "Category",
            table: "finances",
            newName: "category");

        migrationBuilder.RenameColumn(
            name: "WalletId",
            table: "finances",
            newName: "wallet");

        //migrationBuilder.RenameIndex(
        //    name: "IX_finances_WalletId",
        //    table: "finances",
        //    newName: "IX_finances_wallet");

        migrationBuilder.DropForeignKey(
            name: "FK_finances_wallets_WalletId",
            table: "finances");

        migrationBuilder.RenameColumn(
           name: "DoneDate",
           table: "finances",
           newName: "donedate");

        migrationBuilder.RenameColumn(
            name: "DueDate",
            table: "finances",
            newName: "duedate");

        migrationBuilder.AddColumn<string>(
            name: "temp_duedate",
            table: "finances",
            type: "TEXT",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("finances", "duedate", "temp_duedate"));

        migrationBuilder.RenameColumn(
            name: "LastModified",
            table: "finances",
            newName: "lstupdt");

        migrationBuilder.AddColumn<string>(
            name: "temp_lstupdt",
            table: "finances",
            type: "TEXT",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("finances", "lstupdt", "temp_lstupdt"));

        migrationBuilder.AddForeignKey(
            name: "FK_finances_wallets_wallet",
            table: "finances",
            column: "wallet",
            principalTable: "wallets",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
        #endregion

        #region Shortcuts

        migrationBuilder.DropForeignKey(
            name: "FK_shortcuts_process_ProcessId",
            table: "shortcuts");

        migrationBuilder.DropForeignKey(
            name: "FK_shortcuts_shortcuts_ParentId",
            table: "shortcuts");

        migrationBuilder.RenameColumn(
            name: "ParentId",
            table: "shortcuts",
            newName: "parent_id");

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "shortcuts",
            newName: "name");

        migrationBuilder.RenameColumn(
            name: "Info",
            table: "shortcuts",
            newName: "shortcut");

        migrationBuilder.RenameColumn(
            name: "ProcessId",
            table: "shortcuts",
            newName: "process");


        migrationBuilder.RenameColumn(
            name: "Id",
            table: "shortcuts",
            newName: "id");

        //migrationBuilder.RenameIndex(
        //    name: "IX_shortcuts_ParentId",
        //    table: "shortcuts",
        //    newName: "IX_shortcuts_parent_id");

        //migrationBuilder.RenameIndex(
        //    name: "IX_shortcuts_ProcessId",
        //    table: "shortcuts",
        //    newName: "IX_shortcuts_process");

        migrationBuilder.DropColumn(
            name: "LastModified",
            table: "shortcuts");

        migrationBuilder.AddForeignKey(
            name: "FK_shortcuts_processes_process",
            table: "shortcuts",
            column: "process",
            principalTable: "processes",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
           name: "FK_shortcuts_shortcuts_parent_id",
           table: "shortcuts",
           column: "parent_id",
           principalTable: "shortcuts",
           principalColumn: "id",
           onDelete: ReferentialAction.Cascade);
        #endregion

        #region AppLog

        migrationBuilder.RenameTable(
            name: "applog",
            newName: "history");

        migrationBuilder.DropPrimaryKey("PK_applog", "history");
        migrationBuilder.AddPrimaryKey("PK_history", "history", "id");

        migrationBuilder.RenameColumn(
            name: "Source",
            table: "history",
            newName: "table_affected");

        migrationBuilder.RenameColumn(
            name: "Operation",
            table: "history",
            newName: "operation");

        migrationBuilder.AddColumn<string>(
            name: "temp_operation",
            table: "history",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("history", "operation", "temp_operation"));

        migrationBuilder.RenameColumn(
            name: "Description",
            table: "history",
            newName: "add_info");

        migrationBuilder.AddColumn<string>(
           name: "temp_add_info",
           table: "history",
           nullable: true,
           defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("history", "add_info", "temp_add_info"));

        migrationBuilder.RenameColumn(
            name: "Datetime",
            table: "history",
            newName: "date");

        migrationBuilder.AddColumn<string>(
           name: "temp_date",
           table: "history",
           nullable: true,
           defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("history", "date", "temp_date"));

        migrationBuilder.DropColumn(name: "IsRead", table: "history");

        migrationBuilder.DropColumn(name: "Type", table: "history");

        migrationBuilder.DropColumn(name: "User", table: "history");
        migrationBuilder.DropColumn(name: "Message", table: "history");
        migrationBuilder.DropColumn(name: "LastModified", table: "history");

        #endregion

        #region Process

        migrationBuilder.RenameColumn(
            name: "Processname",
            table: "processes",
            newName: "processname");

        migrationBuilder.RenameColumn(
            name: "NoOutput",
            table: "processes",
            newName: "nooutput");

        migrationBuilder.RenameColumn(
            name: "Name",
            table: "processes",
            newName: "name");

        migrationBuilder.AddColumn<int>(
            name: "temp_nooutput",
            table: "processes",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("processes", "nooutput", "temp_nooutput"));

        migrationBuilder.DropColumn(
            name: "LastModified",
            table: "processes");
        #endregion

        #region Notifications

        migrationBuilder.RenameColumn(
            name: "DoneDate",
            table: "notifications",
            newName: "donedate");

        migrationBuilder.RenameColumn(
            name: "Title",
            table: "notifications",
            newName: "title");

        migrationBuilder.RenameColumn(
            name: "Repeat",
            table: "notifications",
            newName: "repeat");

        migrationBuilder.RenameColumn(
            name: "Frequency",
            table: "notifications",
            newName: "frequency");

        migrationBuilder.RenameColumn(
            name: "Description",
            table: "notifications",
            newName: "description");

        migrationBuilder.RenameColumn(
            name: "Category",
            table: "notifications",
            newName: "category");

        migrationBuilder.RenameColumn(
            name: "NumberOfRepititions",
            table: "notifications",
            newName: "repeatInt");

        migrationBuilder.RenameColumn(
            name: "NotificationDate",
            table: "notifications",
            newName: "notifDate");

        migrationBuilder.RenameColumn(
            name: "FrequencyByDays",
            table: "notifications",
            newName: "freqDInt");

        migrationBuilder.DropColumn(
            name: "LastModified",
            table: "notifications");
        #endregion

        #region Notes

        migrationBuilder.RenameColumn(
           name: "LastModified",
           table: "notes",
           newName: "lstupdt");

        migrationBuilder.AddColumn<string>(
            name: "temp_lstupdt",
            table: "notes",
            nullable: true,
            defaultValue: "");

        migrationBuilder.Sql(ExtensionsMethodsHelper.GetAlterColumnSql("notes", "lstupdt", "temp_lstupdt"));

        migrationBuilder.RenameColumn(
            name: "Title",
            table: "notes",
            newName: "title");

        migrationBuilder.RenameColumn(
            name: "BlobNote",
            table: "notes",
            newName: "note");

        #endregion

        #region Notepoints

        migrationBuilder.DropIndex(
            name: "IX_notepoints_NoteId",
            table: "notepoints");

        migrationBuilder.DropTable(name: "notepoints");
        #endregion

        #region ShortcutAccess

        migrationBuilder.DropIndex(
            name: "IX_shortcutsaccesshistory_ShortcutId",
            table: "shortcutsaccesshistory");

        migrationBuilder.DropTable(name: "shortcutsaccesshistory");

        #endregion

        #region Setting

        migrationBuilder.DropColumn(
            name: "LastModified",
            table: "settings");

        migrationBuilder.RenameColumn(
            name: "HashedMainpassword",
            table: "settings",
            newName: "mainpassword");

        migrationBuilder.RenameColumn(
            name: "UserName",
            table: "settings",
            newName: "name");

        migrationBuilder.RenameColumn(
            name: "Webpage",
            table: "settings",
            newName: "webpage");

        migrationBuilder.RenameColumn(
            name: "Address", 
            table: "settings",
            newName: "address");

        migrationBuilder.RenameColumn(
            name: "Email",
            table: "settings",
            newName: "email");

        migrationBuilder.RenameColumn(
            name: "Phone",
            table: "settings",
            newName: "phone");

        migrationBuilder.DropIndex(
               name: "IX_settings_Id",
               table: "settings");

        migrationBuilder.DropIndex(
            name: "IX_settings_SerialNumber",
            table: "settings");

        migrationBuilder.RenameColumn(
            name: "SerialNumber",
            table: "settings",
            newName:"serialnumber");

        migrationBuilder.DropColumn(
            name: "Id",
            table: "settings");

        #endregion
    }
}
