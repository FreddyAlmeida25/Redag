using Microsoft.Data.SqlClient;
using System.Data;

public class ProyectoService
{
    private readonly string _connectionString;

    public ProyectoService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertProyecto(string nombre, DateTime fecha, bool estado)
    {
        string query = "INSERT INTO Proyectos (Nombre, Fecha, Estado) VALUES (@Nombre, @Fecha, @Estado)";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Fecha", fecha),
            new SqlParameter("@Estado", estado)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetProyectos()
    {
        string query = "SELECT * FROM Proyectos WHERE Estado = 1";
        return ExecuteQuery(query, null);
    }

    public void UpdateProyecto(int id, string nombre, bool estado)
    {
        string query = "UPDATE Proyectos SET Nombre = @Nombre, Estado = @Estado, FechaModificacion = GETDATE() WHERE IdProyecto = @IdProyecto";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdProyecto", id),
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Estado", estado)
        };

        ExecuteNonQuery(query, parameters);
    }

    public void DeleteProyecto(int id)
    {
        string query = "UPDATE Proyectos SET Estado = 0, FechaModificacion = GETDATE() WHERE IdProyecto = @IdProyecto";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdProyecto", id)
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
