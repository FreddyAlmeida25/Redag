using Microsoft.Data.SqlClient;
using System.Data;

public class PropiedadService
{
    private readonly string _connectionString;

    public PropiedadService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertPropiedad(int idProyecto, string nombre, string ciudad, string pais, decimal precio)
    {
        string query = @"INSERT INTO Propiedades (IdProyecto, Nombre, Ciudad, Pais, Precio, Estado, FechaModificacion) 
                         VALUES (@IdProyecto, @Nombre, @Ciudad, @Pais, @Precio, 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdProyecto", idProyecto),
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Ciudad", ciudad),
            new SqlParameter("@Pais", pais),
            new SqlParameter("@Precio", precio)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetPropiedades()
    {
        string query = "SELECT * FROM Propiedades WHERE Estado = 1";
        return ExecuteQuery(query, null);
    }

    public void UpdatePropiedad(int id, string nombre, decimal precio, bool estado)
    {
        string query = "UPDATE Propiedades SET Nombre = @Nombre, Precio = @Precio, Estado = @Estado, FechaModificacion = GETDATE() WHERE IdPropiedad = @IdPropiedad";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdPropiedad", id),
            new SqlParameter("@Nombre", nombre),
            new SqlParameter("@Precio", precio),
            new SqlParameter("@Estado", estado)
        };

        ExecuteNonQuery(query, parameters);
    }

    public void DeletePropiedad(int id)
    {
        string query = "UPDATE Propiedades SET Estado = 0, FechaModificacion = GETDATE() WHERE IdPropiedad = @IdPropiedad";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdPropiedad", id)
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
