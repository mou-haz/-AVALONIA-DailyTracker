using CommunityToolkit.Diagnostics;
using Dapper;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace DailyTracker.Persistance.Helpers;

public static class ExtensionsMethodsHelper
{
    public static void ConfigureDapperTypeHandlers()
    {
        SqlMapper.RemoveTypeMap(typeof(DateTime?));
        SqlMapper.RemoveTypeMap(typeof(DateTime));
        SqlMapper.AddTypeHandler(new NullableDateTimeHandler());
        SqlMapper.AddTypeHandler(new DateTimeHandler());
        SqlMapper.AddTypeHandler(typeof(FinanceType), new Ardalis.SmartEnum.Dapper.SmartEnumByValueTypeHandler<FinanceType>());
        SqlMapper.AddTypeHandler(typeof(NotificationFrequency), new Ardalis.SmartEnum.Dapper.SmartEnumByValueTypeHandler<NotificationFrequency>());
        SqlMapper.AddTypeHandler(typeof(NotificationRepeat), new Ardalis.SmartEnum.Dapper.SmartEnumByValueTypeHandler<NotificationRepeat>());
        SqlMapper.AddTypeHandler(typeof(ProcessOutput), new Ardalis.SmartEnum.Dapper.SmartEnumByValueTypeHandler<ProcessOutput>());
        SqlMapper.AddTypeHandler(typeof(CompletionState), new Ardalis.SmartEnum.Dapper.SmartEnumByValueTypeHandler<CompletionState>());
    }

    public static BaseRequestConfig<IGrouping<TGroup, TModel>> GetGroupingBaseRequest<TGroup, TModel, TResult>(this GroupingRequestConfig<TModel, TGroup, TResult> advancedRequest) 
        => new(advancedRequest.GroupResultWhere,
            advancedRequest.GroupResultOrderBy,
            advancedRequest.GroupResultOrderByDesc,
            advancedRequest.Skip,
            advancedRequest.Take);

    public static Request CopyBase<Request,TModel>(this Request request, BaseRequestConfig<TModel> other) where Request : BaseRequestConfig<TModel>
    {
        return request with
        {
            Where = other.Where,
            OrderBy = other.OrderBy,
            OrderByDesc = other.OrderByDesc,

            Skip = other.Skip,
            Take = other.Take,

            AdditionalConfig = other.AdditionalConfig
        };
    }

    public static IQueryable<T> HandleGroupingQuery<TEntity, G, T>(this IQueryable<TEntity> source, GroupingRequestConfig<TEntity, G, T> queryRequest, bool needsBaseHandler = false)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.GroupBy);
        Guard.IsNotNull(queryRequest.GroupResultSelect);

        if (needsBaseHandler)
        {
            source = source.HandleQuery(queryRequest);
        }

        var _groupedSource = source
            .GroupBy(queryRequest.GroupBy)
            .HandleQuery(queryRequest.GetGroupingBaseRequest());

        return _groupedSource.Select(queryRequest.GroupResultSelect);
    }

    public static IQueryable<T> HandleQuery<T>(this IQueryable<T> source, BaseRequestConfig<T> queryRequest)
    {
        if (queryRequest == null)
        {
            return source;
        }

        source = HandleBaseQuery(source, queryRequest);

        source = HandleSkipTake(source, queryRequest);

        return source;
    }

    private static IQueryable<T> HandleBaseQuery<T>(IQueryable<T> source, BaseRequestConfig<T> queryRequest)
    {
        var ordered = false;
        // Where
        if (queryRequest.Where != null)
        {
            source = source.Where(queryRequest.Where);
        }

        // Order By
        if (queryRequest.OrderBy.SafeCount() > 0)
        {
            var tempSource = source.OrderBy(queryRequest.OrderBy[0]);
            foreach (var orderByExpression in queryRequest.OrderBy.Skip(1))
            {
                tempSource = tempSource.ThenBy(orderByExpression);
            }
            source = tempSource;
            ordered = true;
        }

        if (queryRequest.OrderByDesc.SafeCount() > 0)
        {
            var tempSource = ordered
                ? ((IOrderedQueryable<T>)source).ThenByDescending(queryRequest.OrderByDesc[0])
                : source.OrderByDescending(queryRequest.OrderByDesc[0]);

            foreach (var orderByDescExpression in queryRequest.OrderByDesc.Skip(1))
            {
                tempSource = tempSource.ThenByDescending(orderByDescExpression);
            }

            source = tempSource;
        }

        return source;
    }

    private static IQueryable<T> HandleSkipTake<T>(IQueryable<T> source, BaseRequestConfig<T> queryRequest)
    {
        // Skip
        if (queryRequest.Skip != null)
        {
            source = source.Skip(queryRequest.Skip.Value);
        }
        // Take
        if (queryRequest.Take != null)
        {
            source = source.Take(queryRequest.Take.Value);
        }

        return source;
    }

    public static string GetAlterColumnSql(string tableName,string columnName,string tempColumnName = null)
    {
        tempColumnName ??= $"EF_TEMP_{columnName}";

        return @$"Update {tableName} Set {tempColumnName} = {columnName};
                    ALTER TABLE {tableName} drop COLUMN {columnName};
                    ALTER TABLE {tableName} RENAME COLUMN {tempColumnName} To {columnName}; ";
    }

    public static string GetAdjustedDatetime(string columnName)
    {
        return $@"Case when length({columnName}) > 1 
                                THEN printf('%04d',substr({columnName},instr({columnName},replace({columnName}, rtrim({columnName}, replace({columnName}, '/', '')), '')),instr({columnName},' ')))|| '-' ||
                                     printf('%02d',substr({columnName},0,instr({columnName},'/')))|| '-' ||
                                     printf('%02d',substr({columnName},instr({columnName},'/') + 1,instr({columnName},replace({columnName}, rtrim({columnName}, replace({columnName}, '/', '')), '')) - instr({columnName},'/') - 1))|| ' ' ||
                                     printf('%02d',
                                                   Case 
                                                        when {columnName} like '%12:% PM' 
                                                        THEN substr({columnName},instr({columnName},' '),instr({columnName},':'))
                                                        
                                                        when {columnName} like '%12:% AM' 
                                                        THEN 0
                                                        
                                                        when {columnName} like '%PM' 
                                                        THEN substr({columnName},instr({columnName},' '),instr({columnName},':')) + 12
                        
                                                        when {columnName} like '%AM' 
                                                        THEN substr({columnName},instr({columnName},' '),instr({columnName},':'))
                                                   ELSE substr({columnName},instr({columnName},' '),instr({columnName},':'))
                                                   END)|| ':' ||
                                     printf('%02d',substr({columnName},instr({columnName},':')+ 1,2))|| ':00'
                                Else '' End";
    }

    public static OperationBuilder<UpdateNotificationsToStoreDatesOperation> UpdateNotificationsToStoreDates(this MigrationBuilder migrationBuilder)
    {
        var operation = new UpdateNotificationsToStoreDatesOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<UpdateNotificationsToStoreDatesOperation>(operation);
    }

    public static OperationBuilder<UpdateCheckpointsOperation> UpdateCheckpoints( this MigrationBuilder migrationBuilder)
    {
        var operation = new UpdateCheckpointsOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<UpdateCheckpointsOperation>(operation);
    }

    public static OperationBuilder<CheckpointsRestoreOperation> RestoreCheckpoints(this MigrationBuilder migrationBuilder)
    {
        var operation = new CheckpointsRestoreOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<CheckpointsRestoreOperation>(operation);
    }

    public static OperationBuilder<UpdateTransferWalletsOperation> UpdateTransferWallets(this MigrationBuilder migrationBuilder)
    {
        var operation = new UpdateTransferWalletsOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<UpdateTransferWalletsOperation>(operation);
    }

    public static OperationBuilder<RestoreTransferWalletsOperation> RestoreTransferWallets(this MigrationBuilder migrationBuilder)
    {
        var operation = new RestoreTransferWalletsOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<RestoreTransferWalletsOperation>(operation);
    }

    public static OperationBuilder<MigrateApplogsRecordsOperation> MigrateApplogsRecords(this MigrationBuilder migrationBuilder)
    {
        var operation = new MigrateApplogsRecordsOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<MigrateApplogsRecordsOperation>(operation);
    }
    public static OperationBuilder<ReverseMigrateApplogsRecordsOperation> ReverseMigrateApplogsRecords(this MigrationBuilder migrationBuilder)
    {
        var operation = new ReverseMigrateApplogsRecordsOperation();
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<ReverseMigrateApplogsRecordsOperation>(operation);
    }

#pragma warning disable CS8632
    public static OperationBuilder<UpdateColumnOperation> UpdateColumn<T>(
        this MigrationBuilder migrationBuilder,
    string name,
    string table,
    string? type = null,
    bool? unicode = null,
    int? maxLength = null,
    bool rowVersion = false,
    string? schema = null,
    bool nullable = false,
    object? defaultValue = null,
    string? defaultValueSql = null,
    string? computedColumnSql = null,
    bool? fixedLength = null,
    string? comment = null,
    string? collation = null,
    int? precision = null,
    int? scale = null,
    bool? stored = null)
    {
        //Check.NotEmpty(name, nameof(name));
        //Check.NotEmpty(table, nameof(table));

        var operation = new UpdateColumnOperation
        {
            Schema = schema,
            Table = table,
            Name = name,
            ClrType = typeof(T),
            ColumnType = type,
            IsUnicode = unicode,
            MaxLength = maxLength,
            IsRowVersion = rowVersion,
            IsNullable = nullable,
            DefaultValue = defaultValue,
            DefaultValueSql = defaultValueSql,
            ComputedColumnSql = computedColumnSql,
            IsFixedLength = fixedLength,
            Comment = comment,
            Collation = collation,
            Precision = precision,
            Scale = scale,
            IsStored = stored
        };
        
        migrationBuilder.Operations.Add(operation);

        return new OperationBuilder<UpdateColumnOperation>(operation);
    }
}

public class UpdateColumnOperation : ColumnOperation
{
}

public class UpdateNotificationsToStoreDatesOperation : MigrationOperation
{
}

public class UpdateCheckpointsOperation : MigrationOperation
{
}
public class CheckpointsRestoreOperation : MigrationOperation
{
}
public class UpdateTransferWalletsOperation : MigrationOperation
{
}
public class RestoreTransferWalletsOperation : MigrationOperation
{
}
public class MigrateApplogsRecordsOperation : MigrationOperation
{
}
public class ReverseMigrateApplogsRecordsOperation : MigrationOperation
{
}
