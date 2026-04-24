using Microsoft.Data.SqlClient;
using System.Data;

public class SobreNosotrosService
{
    private readonly string _connectionString;

    public SobreNosotrosService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertSobreNosotros(string titulo, string detalle, string mision, string vision, string imagen1, string imagen2, string imagen3)
    {
        string query = @"INSERT INTO SobreNosotros (Titulo, Detalle, Mision, Vision, Imagen1, Imagen2, Imagen3, Estado, FechaModificacion) 
                         VALUES (@Titulo, @Detalle, @Mision, @Vision, @Imagen1, @Imagen2, @Imagen3, 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Titulo", titulo),
            new SqlParameter("@Detalle", detalle),
            new SqlParameter("@Mision", mision),
            new SqlParameter("@Vision", vision),
            new SqlParameter("@Imagen1", imagen1),
            new SqlParameter("@Imagen2", imagen2),
            new SqlParameter("@Imagen3", imagen3)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetSobreNosotros()
    {
        string query = "SELECT * FROM SobreNosotros WHERE Estado = 1";
        return ExecuteQuery(query, null);
    }

    public void UpdateSobreNosotros(int id, string titulo, string detalle, string mision, string vision)
    {
        string query = @"UPDATE SobreNosotros 
                         SET Titulo = @Titulo, Detalle = @Detalle, Mision = @Mision, Vision = @Vision, FechaModificacion = GETDATE() 
                         WHERE IdSobreNosotros = @IdSobreNosotros";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdSobreNosotros", id),
            new SqlParameter("@Titulo", titulo),
            new SqlParameter("@Detalle", detalle),
            new SqlParameter("@Mision", mision),
            new SqlParameter("@Vision", vision)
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
