using System.Data.SqlClient;
namespace BergeBulk.Shared.Database
{
    public interface IFabricTokenConnection
    {
        Task<SqlConnection> CreateOpenConnectionAsync();
    }

}
