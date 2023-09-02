using System.Text.RegularExpressions;

namespace DailyTracker.Persistance.DapperHelpers;

public sealed class SQLRequest
{
    public SQLRequest() 
    {
    }
    public SQLRequest(string Sql)
    { 
        SetFromString(Sql);
    }

    public string _table { get; private set; }
    public IEnumerable<string> _columns { get; private set; }
    public string _select { get; private set; }
    public string _where  { get; private set; }
    public string _group  { get; private set; }
    public string _join  { get; private set; }
    public string _limit  { get; private set; }
    public string _order  { get; private set; }

    public SQLRequest Select(IEnumerable<string> columns, string table)
    {
        _columns = columns;
        _table = table;

        _select = $"SELECT {string.Join(",", _columns)} from {_table} ";
        return this;
    }

    public SQLRequest WhereClauses(string where)
    {
        if (!string.IsNullOrWhiteSpace(where) && !where.ToLower().Contains("where"))
            _where = $" WHERE {where} ";
        else
            _where = where;
        return this;
    }
    public SQLRequest GroupClauses(string group)
    {
        if (!string.IsNullOrWhiteSpace(group) && !group.ToLower().Contains("group by"))
            _group = $" GROUP BY {group} ";
        else
            _group = group;
        return this;
    }
    public SQLRequest OrderClauses(string order)
    {
        if (!string.IsNullOrWhiteSpace(order) && !order.ToLower().Contains("order by"))
            _order = $" ORDER BY {order} ";
        else
            _order = order;
        return this;
    }
    public SQLRequest JoinClauses(string join)
    {
        if (!string.IsNullOrWhiteSpace(join) && !join.ToLower().Contains("join"))
            _join = $" JOIN {join} ";
        else
            _join = join;
        return this;
    }
    public SQLRequest LimitClauses(string skiplimit)
    {
        if (string.IsNullOrWhiteSpace(skiplimit) || skiplimit == "-1,-1") 
            _limit = "";
        else 
            _limit = $"LIMIT {skiplimit} ";
        return this;
    }
    public string GetSQL
    {
        get
        {
            StringBuilder sqlBuilder = new StringBuilder();
            sqlBuilder.Append(_select);
            sqlBuilder.Append(_join);
            sqlBuilder.Append(_where);
            sqlBuilder.Append(_group);
            sqlBuilder.Append(_order);
            sqlBuilder.Append(_limit);
            return sqlBuilder.ToString();
        }
    }

    public SQLRequest SetFromString(string Sql)
    {
        var format = @"(?<Select>SELECT (?<Columns>.*?) from (?<Table>.*?))?(?<Join>JOIN.*?)?(?<Where>WHERE.*?)?(?<Group>GROUP BY.*?)?(?<Order>ORDER BY.*?)?(?<Limit>LIMIT.*?)?$";
        var result = Regex.Match(Sql, format);
        
        _columns = result.Groups["Columns"].Value.Split(',').Select(str => str.Trim());
        _table = result.Groups["Table"].Value.Trim();
        _join = result.Groups["Join"].Value.Trim();
        _where = result.Groups["Where"].Value.Trim();
        _group = result.Groups["Group"].Value.Trim();
        _order = result.Groups["Order"].Value.Trim();
        _limit = result.Groups["Limit"].Value.Trim();

        return this;
    }
}
