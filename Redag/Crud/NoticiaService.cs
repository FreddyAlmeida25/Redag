using Microsoft.Data.SqlClient;
using System.Data;

public class NoticiaService
{
    private readonly string _connectionString;

    public NoticiaService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertNoticia(string titulo, string detalle, string imagen, DateTime fecha, string autor)
    {
        string query = @"INSERT INTO Noticias (Titulo, Detalle, Imagen, Fecha, Autor, Estado, FechaModificacion) 
                         VALUES (@Titulo, @Detalle, @Imagen, @Fecha, @Autor, 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Titulo", titulo),
            new SqlParameter("@Detalle", detalle),
            new SqlParameter("@Imagen", imagen),
            new SqlParameter("@Fecha", fecha),
            new SqlParameter("@Autor", autor)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetUltimasNoticias()
    {
        string query = "SELECT TOP 2 * FROM Noticias WHERE Estado = 1 ORDER BY Fecha DESC";
        return ExecuteQuery(query, null);
    }

    private void ExecuteNonQuery(string query, SqlParameter[] parameters)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                command.ExecuteNonQuery();
            }
        }
    }

    private DataTable ExecuteQuery(string query, SqlParameter[] parameters)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            using (var command = new SqlCommand(query, connection))
            {
                if (parameters != null)
                    command.Parameters.AddRange(parameters);
                using (var adapter = new SqlDataAdapter(command))
                {
                    var table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}
