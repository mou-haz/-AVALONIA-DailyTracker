using DailyTracker.Base.Domain.Helpers;
using Dapper;
using Dapper.Contrib.Extensions;

namespace DailyTracker.Persistance.DapperHelpers;

public static class ConnectionExtensions
{
    // dapper calls done here so that type handler added first
    #region public Methods
    public static async Task<IEnumerable<P>> LoadOneToManyData<P, C>(
        this IDbConnection conn,
        string Sql,
        string splitOn = "id",
        object param = null,
        IDbTransaction dbTransaction = null)
       where P : class, IHaveMany<C>
       where C : class, IHaveOne<P>
    {
        var lookUps = new Dictionary<long, P>();
        await conn.QueryAsync<P, C, P>(Sql, (parent, child) =>
        {
            if (child != null)
            {
                if (!lookUps.TryGetValue(parent.Id, out var found))
                {
                    lookUps.Add(parent.Id, found = parent);
                    found.UpdateChildren(new List<C>());
                }

                found.Children.Add(child);
            }
            else
            {
                lookUps.Add(parent.Id, parent);
            }
            return null;
        },
        param: param,
        transaction: dbTransaction,
        buffered: true,
        splitOn: splitOn);

        return lookUps.Values;
    }

    public static async Task Update_Database(this IDbConnection conn, string Sql, object Model, IDbTransaction dbTransaction = null)
    { // update for specific column
        var sqlRequest = new SQLRequest(Sql);

        var columns_Arr = sqlRequest._columns.Select(column => $"{column} = @{column}").ToArray();
        var columns = string.Join(",", columns_Arr);

        var cmd = $"UPDATE {sqlRequest._table} SET {columns} {sqlRequest._where}";
        await conn.ExecuteAsync(cmd, Model,dbTransaction);
    }

    // for selected columns
    public static async Task Update_Database(this IDbConnection conn, string table_name, IEnumerable<string> columns_name, object Model, string whereClause = null, string KEY = "id", string OLDVALUE = "id", IDbTransaction dbTransaction = null)
    { // update for specific column
        var columns_Arr = columns_name.Select(column => $"{column} = @{column}").ToArray();
        var columns = string.Join(",", columns_Arr);

        var where = !string.IsNullOrEmpty(whereClause) ? whereClause : $"where {KEY} = @{OLDVALUE}";

        var cmd = $"UPDATE {table_name} SET {columns} {where}";
        await conn.ExecuteAsync(cmd, Model, dbTransaction);
    }

    // faster
    public static async Task UpdateEntitiesAsync<T>(this IDbConnection conn, T Model, IDbTransaction dbTransaction = null) where T : class
    {
        await conn.UpdateAsync(Model,dbTransaction);
    }
    public static void UpdateEntities<T>(this IDbConnection conn, T Model, IDbTransaction dbTransaction = null) where T : class
    {
        conn.Update(Model, dbTransaction);
    }

    public static async Task InsertEntitiesAsync<T>(this IDbConnection conn, IEnumerable<T> Model, IDbTransaction dbTransaction = null) where T : class
    {
        await conn.InsertAsync(Model,dbTransaction);
    }
    public static void InsertEntities<T>(this IDbConnection conn, IEnumerable<T> Model, IDbTransaction dbTransaction = null) where T : class
    {
        conn.Insert(Model,dbTransaction);
    }

    public static async Task<int> InsertEntityAsync(this IDbConnection conn, string Sql, object Model, string IDCommand = "SELECT last_insert_rowid();", IDbTransaction dbTransaction = null)
    { //single insert (slightly faster than conn insert !)
        var request = new SQLRequest(Sql);

        var columns = string.Join(",", request._columns);
        var values = "@" + string.Join(", @", request._columns);
        var cmd = $"INSERT INTO {request._table} ({columns}) VALUES ({values}); {IDCommand}";

        return await conn.ExecuteScalarAsync<int>(cmd, Model,dbTransaction);
    }

    public static int InsertEntity(this IDbConnection conn, string Sql, object Model, string IDCommand = "SELECT last_insert_rowid();", IDbTransaction dbTransaction = null)
    { //single insert (slightly faster than conn insert !)
        var request = new SQLRequest(Sql);

        var columns = string.Join(",", request._columns);
        var values = "@" + string.Join(", @", request._columns);
        var cmd = $"INSERT INTO {request._table} ({columns}) VALUES ({values}); {IDCommand}";

        return conn.ExecuteScalar<int>(cmd, Model, dbTransaction);
    }

    public static async Task DeleteEntitiesByKeyAsync(this IDbConnection conn, string table_name, object Model, string KEY = "id")
    {
        var cmd = $"DELETE FROM {table_name} WHERE {KEY} = @{KEY}";
        await conn.ExecuteAsync(cmd, Model);
    }
    public static void DeleteEntitiesByKey(this IDbConnection conn, string table_name, object Model, string KEY = "id")
    {
        var cmd = $"DELETE FROM {table_name} WHERE {KEY} = @{KEY}";
        conn.Execute(cmd, Model);
    }

    public static async Task DeleteEntitiesAsync(this IDbConnection conn, string Sql, object Model)
    {
        var sqlRequest = new SQLRequest(Sql);
        var cmd = $"DELETE FROM {sqlRequest._table} {sqlRequest._where}";
        await conn.ExecuteAsync(cmd, Model);
    }
    public static void DeleteEntities(this IDbConnection conn, string Sql, object Model)
    {
        var sqlRequest = new SQLRequest(Sql);
        var cmd = $"DELETE FROM {sqlRequest._table} {sqlRequest._where}";
        conn.Execute(cmd, Model);
    }
    #endregion

}