using CommunityToolkit.Mvvm.DependencyInjection;
using DailyTracker.Persistance.Migrations;
using Dapper;
using System.Text.RegularExpressions;

namespace DailyTracker.Persistance.Helpers;

#pragma warning disable CS8632
public class CustomMigrationGenerator : SqliteMigrationsSqlGenerator
{
    private static readonly
    IReadOnlyDictionary<Type, Action<CustomMigrationGenerator, MigrationOperation, IModel, MigrationCommandListBuilder>>
    AdditionalGenerateActions =
        new Dictionary<Type, Action<CustomMigrationGenerator, MigrationOperation, IModel, MigrationCommandListBuilder>>
        {
            { typeof(UpdateColumnOperation), (g, o, m, b) => g.UpdateColumn((UpdateColumnOperation)o, m, b) },
            { typeof(UpdateCheckpointsOperation), (g, o, m, b) => g.UpdateCheckpoints() },
            { typeof(CheckpointsRestoreOperation), (g, o, m, b) => g.RestoreCheckpoints() },
            { typeof(UpdateTransferWalletsOperation), (g, o, m, b) => g.UpdateTransferOperations() },
            { typeof(RestoreTransferWalletsOperation), (g, o, m, b) => g.RestoreTransferOperations() },
            { typeof(UpdateNotificationsToStoreDatesOperation), (g, o, m, b) => g.UpdateNotificationsToStoreDates(m,b) },
            { typeof(MigrateApplogsRecordsOperation), (g, o, m, b) => g.MigrateApplogsRecordsFromPersistanceContext() },
            { typeof(ReverseMigrateApplogsRecordsOperation), (g, o, m, b) => g.ReverseMigrateApplogsRecordsFromPersistanceContext() },
        };

    private readonly DbContext CurrentContext;
    public CustomMigrationGenerator(
      MigrationsSqlGeneratorDependencies dependencies,
      IRelationalAnnotationProvider annotationProvider)
      : base(dependencies, annotationProvider)
    {
        CurrentContext = dependencies.CurrentContext.Context;
    }

    protected override void Generate(
        MigrationOperation operation,
        IModel model,
        MigrationCommandListBuilder builder)
    {
        var operationType = operation.GetType();

        if (!AdditionalGenerateActions.TryGetValue(operationType, out var generateAction))
        {
            base.Generate(operation, model, builder);
            return;
        }

        generateAction(this, operation, model, builder);
    }

    protected async override void Generate(RenameIndexOperation operation, IModel model, MigrationCommandListBuilder builder)
    {
        var OldIndexCreateStatement =
            await CurrentContext.Database.GetDbConnection().QueryFirstOrDefaultAsync<string>(
                $"SELECT sql FROM sqlite_master WHERE type = 'index' AND name = '{operation.Name}';");

        var NewIndexCreateStatement =
            Regex.Replace(OldIndexCreateStatement, "CREATE INDEX \"(?<IndexName>\\w+)\" ON", $"CREATE INDEX \"{operation.NewName}\" ON");

        await CurrentContext.Database.GetDbConnection().ExecuteAsync(NewIndexCreateStatement);

        DropIndexOperation dropIndexOperation = new()
        {
            Table = operation.Table,
            Name = operation.Name,
            Schema = operation.Schema,
            IsDestructiveChange = operation.IsDestructiveChange
        };

        base.Generate(dropIndexOperation, model, builder);
    }

    protected override void Generate(
     DropIndexOperation operation,
     IModel model,
     MigrationCommandListBuilder builder,
     bool terminate = true)
    {
        builder
       .Append("DROP INDEX IF EXISTS ")
       .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(operation.Name, operation.Schema));

        if (terminate)
        {
            builder.AppendLine(Dependencies.SqlGenerationHelper.StatementTerminator);
            EndStatement(builder);
        }
    }

    protected override void Generate(
    CreateTableOperation operation,
    IModel model,
    MigrationCommandListBuilder builder,
    bool terminate = true)
    {
        builder
            .Append("CREATE TABLE IF NOT EXISTS")
            .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(operation.Name, operation.Schema))
            .AppendLine(" (");

        using (builder.Indent())
        {
            CreateTableColumns(operation, model, builder);
            CreateTableConstraints(operation, model, builder);
            builder.AppendLine();
        }

        builder.Append(")");

        if (terminate)
        {
            builder.AppendLine(Dependencies.SqlGenerationHelper.StatementTerminator);
            EndStatement(builder);
        }
    }

    protected override void Generate(
    CreateIndexOperation operation,
    IModel model,
    MigrationCommandListBuilder builder,
    bool terminate = true)
    {
        builder.Append("CREATE ");

        if (operation.IsUnique)
        {
            builder.Append("UNIQUE ");
        }

        IndexTraits(operation, model, builder);

        builder
            .Append("INDEX IF NOT EXISTS ")
            .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(operation.Name))
            .Append(" ON ")
            .Append(Dependencies.SqlGenerationHelper.DelimitIdentifier(operation.Table, operation.Schema))
            .Append(" (");

        GenerateIndexColumnList(operation, model, builder);

        builder.Append(")");

        IndexOptions(operation, model, builder);

        if (terminate)
        {
            builder.AppendLine(Dependencies.SqlGenerationHelper.StatementTerminator);
            EndStatement(builder);
        }
    }

    private void UpdateColumn(
    UpdateColumnOperation operation,
    IModel model,
    MigrationCommandListBuilder builder)
    {
        var _tempColumnName = $"EF_temp_{operation.Name}";

        var addColumnOperation =
            new AddColumnOperation()
            {
                Name = _tempColumnName,
                ClrType = operation.ClrType,
                Collation = operation.Collation,
                ColumnType = operation.ColumnType,
                Comment = operation.Comment,
                ComputedColumnSql = operation.ComputedColumnSql,
                IsDestructiveChange = operation.IsDestructiveChange,
                DefaultValue = operation.DefaultValue,
                DefaultValueSql = operation.DefaultValueSql,
                IsFixedLength = operation.IsFixedLength,
                IsNullable = operation.IsNullable,
                IsRowVersion = operation.IsRowVersion,
                IsStored = operation.IsStored,
                IsUnicode = operation.IsUnicode,
                MaxLength = operation.MaxLength,
                Precision = operation.Precision,
                Scale = operation.Scale,
                Schema = operation.Schema,
                Table = operation.Table
            };

        Generate(addColumnOperation, model, builder);

        Generate(new SqlOperation()
        {
            Sql = @$"Update {operation.Table} Set {_tempColumnName} = {operation.Name};
                         ALTER TABLE {operation.Table} DROP COLUMN {operation.Name};
                         ALTER TABLE {operation.Table} RENAME COLUMN {_tempColumnName} To {operation.Name}; "
        },
        model,
        builder);
    }

    private async void UpdateCheckpoints()
    {
        var idCheckpointsPairs = await CurrentContext.Database.GetDbConnection().QueryAsync<IdCheckpointsPair>(
            new SQLRequest()
            .Select(new List<string>() { "id", "chklist" }, "todos")
            .WhereClauses("length(chklist) > 0")
            .GetSQL);

        List<AddenumCheckpoint> chkpoint_list = new();

        foreach (var pair in idCheckpointsPairs)
        {
            var chk_points = pair.chklist.Length > 1
                ? pair.chklist.Split(new string[] { "||" }, StringSplitOptions.None)
                : Array.Empty<string>();

            chkpoint_list.AddRange(chk_points.Select(chkPoint => GetCheckpoint(chkPoint, pair.Id)));
        }

        if (chkpoint_list.Count == 0)
        {
            return;
        }

        var _connection = CurrentContext.Database.GetDbConnection();
        _connection.Open();

        var trans = _connection.BeginTransaction();

        await _connection.ExecuteAsync(
            @$"Insert into checkpoints(
                  {nameof(AddenumCheckpoint.Todo_id)},{nameof(AddenumCheckpoint.Name)},
                  {nameof(AddenumCheckpoint.Check_Startdate)},{nameof(AddenumCheckpoint.Check_Donedate)},{nameof(AddenumCheckpoint.Last_update)})
                  Values(@{nameof(AddenumCheckpoint.Todo_id)},@{nameof(AddenumCheckpoint.Name)},
                  @{nameof(AddenumCheckpoint.Check_Startdate)},@{nameof(AddenumCheckpoint.Check_Donedate)},@{nameof(AddenumCheckpoint.Last_update)})",
            chkpoint_list, trans);

        await _connection.ExecuteAsync("Alter TABLE todos Drop chklist;");

        trans.Commit();
        _connection.Close();

        AddenumCheckpoint GetCheckpoint(string chk_string, long todoId)
        {
            var temp = new AddenumCheckpoint();
            var split = chk_string.Split(new string[] { "," }, StringSplitOptions.None);
            if (split.Length != 3) return temp;
            try
            {
                temp.Todo_id = (int)todoId;

                var tempNmArr = new byte[split[1].Length / 2];
                for (var x = 0; x < tempNmArr.Length; x++)
                    tempNmArr[x] = (byte)HelperMethods.FromHex(split[1].Substring(x * 2, 2));

                temp.Name = Encoding.UTF8.GetString(tempNmArr);

                var tempDtArr = new byte[split[2].Length / 2];
                for (var x = 0; x < tempDtArr.Length; x++)
                    tempDtArr[x] = (byte)HelperMethods.FromHex(split[2].Substring(x * 2, 2));

                var success = DateTime.TryParse(Encoding.UTF8.GetString(tempDtArr), out var result);

                if (!success) result = DateTime.Now;

                temp.Check_Startdate = result;
                temp.Check_Donedate = result;

                temp.Last_update = DateTime.Now;

                return temp;
            }
            catch (Exception) { return GetCheckpoint("", todoId); }
        }
    }

    private async void RestoreCheckpoints()
    {
        Dictionary<int, List<AddenumCheckpoint>> _tempDictionary = new();

        var Checkpoints = await CurrentContext.Database.GetDbConnection().QueryAsync<AddenumCheckpoint>(
            new SQLRequest()
            .Select(new List<string>() { nameof(AddenumCheckpoint.id), nameof(AddenumCheckpoint.Todo_id), nameof(AddenumCheckpoint.Name), nameof(AddenumCheckpoint.Check_Startdate) }, "checkpoints")
            .GetSQL);

        foreach (var checkpoint in Checkpoints)
        {
            if (!_tempDictionary.TryGetValue(checkpoint.Todo_id, out var checkpoints_list))
            {
                _tempDictionary.Add(checkpoint.Todo_id, checkpoints_list = new());
            }

            checkpoints_list.Add(checkpoint);
        }
        var _toUpdate = _tempDictionary.Select(_ => new { id = _.Key, chklist = string.Join("||", _.Value.Select(p => p.ToString()).ToList()) });

        if (_toUpdate.Count() == 0)
            return;

        using var _connection = CurrentContext.Database.GetDbConnection();
        _connection.Open();

        using var trans = _connection.BeginTransaction();

        await _connection.ExecuteAsync("ALTER TABLE todos ADD chklist TEXT NOT NULL DEFAULT '';");

        await _connection.ExecuteAsync("Update todos Set chklist = @chklist Where id = @id;", _toUpdate, trans);

        await _connection.ExecuteAsync("Delete from checkpoints;");

        trans.Commit();
        _connection.Close();
    }

    private async void UpdateTransferOperations()
    {
        using var _connection = CurrentContext.Database.GetDbConnection();
        _connection.Open();

        using var trans = _connection.BeginTransaction();

        await _connection.ExecuteAsync(
            @$"ALTER TABLE finances ADD TransferWalletId INTEGER NULL Default NULL;
                   UPDATE finances set TransferWalletId = (SELECT id from Wallets where name = Relatedentity) WHERE Type = 2;",
            null, trans);

        trans.Commit();
        _connection.Close();
    }

    //ALTER TABLE finances ADD TransferWalletId INTEGER;

    private async void RestoreTransferOperations()
    {
        var _connection = CurrentContext.Database.GetDbConnection();
        _connection.Open();

        var trans = _connection.BeginTransaction();

        await _connection.ExecuteAsync(
            @$"UPDATE finances set Relatedentity = (SELECT name from Wallets where id = TransferWalletId) WHERE Type = 2;",
            null, trans);

        trans.Commit();
        _connection.Close();
    }
    //Alter TABLE finances Drop TransferWalletId;

    private async void UpdateNotificationsToStoreDates(
        IModel model,
        MigrationCommandListBuilder builder,
        bool terminate = true)
    {
        var Notifications = await CurrentContext.Database.GetDbConnection().QueryAsync<NotificationEntity>(
            new SQLRequest()
            .Select(new List<string>() { "*" }, "notifications")
            .GetSQL);

        foreach (var notification in Notifications)
        {
            notification.UpdateNotificationFinalDate();
            notification.UpdateNotificationNextDueDate();
            notification.UpdateNotificationLastDueDate();
        }

        using var _connection = CurrentContext.Database.GetDbConnection();
        _connection.Open();

        using var trans = _connection.BeginTransaction();

        await _connection.ExecuteAsync("Update notifications Set NotificationNextDueDate = @NotificationNextDueDate ,NotificationLastDueDate = @NotificationLastDueDate,NotificationFinalDate = @NotificationFinalDate Where Id = @Id;", Notifications, trans);

        trans.Commit();
        _connection.Close();
    }

    private async void MigrateApplogsRecordsFromPersistanceContext()
    {
        var _persistanceContext = Ioc.Default.GetService<PersistanceDbContext>();
        try
        {
            var AppLogs = await _persistanceContext.Database.GetDbConnection().QueryAsync<LegacyApplogEntity>(
                new SQLRequest()
                .Select(new List<string>() { "*" }, "applogs")
                .GetSQL);

            if (CurrentContext is LoggingDbContext loggingContext)
            {
                await loggingContext.Database.GetDbConnection().ExecuteAsync("Delete from applogs; VACUUM;");
                await loggingContext.BulkInsertAsync(AppLogs.Select(_ => _.AsApplogEntity).ToList());
            }
            else
            {
                throw new NotImplementedException("[LoggingDbContext Migration] Migration of Applogs Is only suppoerted for loggingDbContext For the time being.");
            }

            await _persistanceContext.Database.GetDbConnection().ExecuteAsync(
                "Delete from applogs; Drop table If Exists applogs; VACUUM;");
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("no such table: applogs"))
            {
                return;
            }
        }
    }

    private async void ReverseMigrateApplogsRecordsFromPersistanceContext()
    {
        var _persistanceContext = Ioc.Default.GetService<PersistanceDbContext>();

        var AppLogs = await CurrentContext.Database.GetDbConnection().QueryAsync<ApplogEntity>(
            new SQLRequest()
            .Select(new List<string>() { "*" }, "applogs")
            .GetSQL);

        await _persistanceContext.Database.GetDbConnection().ExecuteAsync(
            "CREATE TABLE \"applogs\" (\r\n    \"Id\" INTEGER NOT NULL,\r\n    \"Datetime\" TEXT NOT NULL,\r\n    \"Description\" TEXT NULL,\r\n    \"IsRead\" INTEGER NOT NULL,\r\n    \"LastModified\" TEXT NOT NULL,\r\n    \"Message\" TEXT NULL,\r\n    \"Operation\" TEXT NULL,\r\n    \"Source\" TEXT NULL,\r\n    \"Type\" INTEGER NOT NULL,\r\n    \"User\" TEXT NULL,\r\n    CONSTRAINT \"PK_applogs\" PRIMARY KEY (\"Id\")\r\n)");

        await _persistanceContext.BulkInsertAsync(AppLogs.ToList());

        await CurrentContext.Database.GetDbConnection().ExecuteAsync(
            "Delete from applogs; Drop table If Exists applogs; VACUUM;");
    }
}
