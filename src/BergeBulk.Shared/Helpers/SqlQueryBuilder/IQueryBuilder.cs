using System;

namespace BergeBulk.Shared.Helpers.SqlQueryBuilder;

public interface IQueryBuilder
{
    IQueryBuilder Select(string columns);
    IQueryBuilder From(string tableName);
    IQueryBuilder Where(string condition);
    IQueryBuilder OrderBy(string column, string direction = "ASC");
    IQueryBuilder GroupBy(string column);
    IQueryBuilder InnerJoin(string tableName);
    IQueryBuilder LeftJoin(string tableName);
    IQueryBuilder WithCte(string cteName, string cteQuery);
    string Build();
}
