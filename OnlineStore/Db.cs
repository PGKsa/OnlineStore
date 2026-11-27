using Microsoft.Data.SqlClient;

namespace OnlineStore
{
    public static class Db
{
    public const string ConnectionString =
  @"Server=(localdb)\projectModels;Database=BookStoreDB;Integrated Security=true;TrustServerCertificate=true;";
    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}
}
