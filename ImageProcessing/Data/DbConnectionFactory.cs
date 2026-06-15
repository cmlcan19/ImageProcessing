using Microsoft.Data.SqlClient;
using System.Data;

namespace ImageProcessing.Data;

public class DbConnectionFactory
{
    private readonly string _connectionString =
        "Server=.\\SQLEXPRESS;Database=ImageProcessingDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;";

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}