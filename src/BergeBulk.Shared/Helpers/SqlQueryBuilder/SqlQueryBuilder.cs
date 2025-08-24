using System;
using System.Text;

namespace BergeBulk.Shared.Helpers.SqlQueryBuilder;

public class SqlQueryBuilder : IQueryBuilder
{
    private StringBuilder stringBuilder = new StringBuilder();
    private StringBuilder cteStringBuilder = new StringBuilder();
    private bool isWhereAdded = false;
    private bool isCTEAdded = false;
    public string Build()
    {
        if (stringBuilder.Length == 0)
        {
            throw new InvalidOperationException("Query cannot be empty. Please build a valid query.");
        }

        if (isCTEAdded)
        {
            cteStringBuilder.Append(" ");
            cteStringBuilder.Append(stringBuilder.ToString());
            return cteStringBuilder.ToString().Trim();
        }
        else
        {
            return stringBuilder.ToString().Trim();
        }

    }

    public IQueryBuilder From(string tableName)
    {
        stringBuilder.Append($"FROM {tableName} ");
        return this;
    }

    public IQueryBuilder GroupBy(string column)
    {
        stringBuilder.Append($"GROUP BY {column} ");
        return this;
    }

    public IQueryBuilder InnerJoin(string tableName)
    {
        stringBuilder.Append($"INNER JOIN {tableName} ");
        return this;
    }

    public IQueryBuilder LeftJoin(string tableName)
    {
        stringBuilder.Append($"LEFT JOIN {tableName} ");
        return this;
    }

    public IQueryBuilder OrderBy(string column, string direction = "ASC")
    {
        stringBuilder.Append($"ORDER BY {column} {direction} ");
        return this;
    }

    public IQueryBuilder Select(string columns)
    {
        stringBuilder.Append($"SELECT {columns} ");
        return this;
    }

    public IQueryBuilder Where(string condition)
    {
        if (!isWhereAdded)
        {
            stringBuilder.Append($"WHERE {condition} ");
            isWhereAdded = true;
        }
        else
        {
            stringBuilder.Append($"AND {condition} ");
        }
        return this;
    }


    public IQueryBuilder WithCte(string cteName, string cteQuery)
    {
        if (!isCTEAdded)
        {
            cteStringBuilder.Append($"WITH {cteName} AS ({cteQuery}) ");
            isCTEAdded = true;
        }
        else
        {
            cteStringBuilder.Append($", {cteName} AS ({cteQuery}) ");
        }
        return this;
    }
}
