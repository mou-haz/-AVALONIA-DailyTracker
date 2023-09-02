#nullable disable

namespace DailyTracker.Persistance.Migrations;

/// <inheritdoc />
public partial class ModelsUpdate_TransferWallet_Checkpoints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateCheckpoints();

        migrationBuilder.UpdateTransferWallets();

        migrationBuilder.RenameColumn(
            name: "id",
            table: "wallets",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "todos",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "shortcutsaccesshistory",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "shortcuts",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "processes",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "notifications",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "notes",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "notepoints",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "finances",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "checkpoints",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "Todo_id",
            table: "checkpoints",
            newName: "TodoId");

        migrationBuilder.RenameColumn(
            name: "Check_Startdate",
            table: "checkpoints",
            newName: "CheckpointStartdate");

        migrationBuilder.RenameColumn(
            name: "Check_Donedate",
            table: "checkpoints",
            newName: "CheckpointDonedate");

        migrationBuilder.RenameColumn(
            name: "Last_update",
            table: "checkpoints",
            newName: "LastModified");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "applogs",
            newName: "Id");

        migrationBuilder.CreateIndex(
            name: "IX_finances_TransferWalletId",
            table: "finances",
            column: "TransferWalletId");

        migrationBuilder.AddForeignKey(
            name: "FK_finances_wallets_TransferWalletId",
            table: "finances",
            column: "TransferWalletId",
            principalTable: "wallets",
            principalColumn: "Id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RestoreCheckpoints();

        migrationBuilder.DropForeignKey(
            name: "FK_finances_wallets_TransferWalletId",
            table: "finances");

        migrationBuilder.DropIndex(
            name: "IX_finances_TransferWalletId",
            table: "finances");

        migrationBuilder.RestoreTransferWallets();

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "wallets",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "todos",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "shortcutsaccesshistory",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "shortcuts",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "processes",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "notifications",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "notes",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "notepoints",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "finances",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "checkpoints",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "TodoId",
            table: "checkpoints",
            newName: "Todo_id");

        migrationBuilder.RenameColumn(
            name: "CheckpointStartdate",
            table: "checkpoints",
            newName: "Check_Startdate");
        
        migrationBuilder.RenameColumn(
            name: "CheckpointDonedate",
            table: "checkpoints",
            newName: "Check_Donedate");
        
        migrationBuilder.RenameColumn(
            name: "LastModified",
            table: "checkpoints",
            newName: "Last_update");
        
        migrationBuilder.RenameColumn(
            name: "Id",
            table: "applogs",
            newName: "id");
    }
}