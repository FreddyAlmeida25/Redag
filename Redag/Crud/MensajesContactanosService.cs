using Microsoft.Data.SqlClient;
using System.Data;

public class MensajesContactanosService
{
    private readonly string _connectionString;

    public MensajesContactanosService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertMensaje(string nombre, string email, string telefono, string mensaje)
    {
        string query = @"INSERT INTO MensajesContactanos (Nombre, Email, Telefono, Mensaje, FechaEnvio, Estado, FechaModificacion) 
                         VALUES (@Nombre, @Email, @Telefono, @Mensaje, GETDATE(), 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Email", email),
            new SqlParameter("@Telefono", telefono),
            new SqlParameter("@Mensaje", mensaje)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetMensajes()
    {
        string query = "SELECT * FROM MensajesContactanos WHERE Estado = 1 ORDER BY FechaEnvio DESC";
        return ExecuteQuery(query, null);
    }

    public void DeleteMensaje(int id)
    {
        string query = "UPDATE MensajesContactanos SET Estado = 0, FechaModificacion = GETDATE() WHERE IdMensaje = @IdMensaje";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdMensaje", id)
        };

        ExecuteNonQuery(query, parameters);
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
