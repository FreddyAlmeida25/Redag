using Microsoft.Data.SqlClient;
using System.Data;

public class ContactanosService
{
    private readonly string _connectionString;

    public ContactanosService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertContactanos(string telefonoPrincipal, string telefonoSecundario, string emailPrincipal, string emailSecundario, string direccion, string ciudad, string pais, string horarioAtencion, string googleMapUrl, string emailRecepcion)
    {
        string query = @"INSERT INTO Contactanos (TelefonoPrincipal, TelefonoSecundario, EmailPrincipal, EmailSecundario, Direccion, Ciudad, Pais, HorarioAtencion, GoogleMapUrl, EmailRecepcion, Estado, FechaModificacion) 
                         VALUES (@TelefonoPrincipal, @TelefonoSecundario, @EmailPrincipal, @EmailSecundario, @Direccion, @Ciudad, @Pais, @HorarioAtencion, @GoogleMapUrl, @EmailRecepcion, 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@TelefonoPrincipal", telefonoPrincipal),
            new SqlParameter("@TelefonoSecundario", telefonoSecundario),
            new SqlParameter("@EmailPrincipal", emailPrincipal),
            new SqlParameter("@EmailSecundario", emailSecundario),
            new SqlParameter("@Direccion", direccion),
            new SqlParameter("@Ciudad", ciudad),
            new SqlParameter("@Pais", pais),
            new SqlParameter("@HorarioAtencion", horarioAtencion),
            new SqlParameter("@GoogleMapUrl", googleMapUrl),
            new SqlParameter("@EmailRecepcion", emailRecepcion)
        };

        ExecuteNonQuery(query, parameters);
    }

    public DataTable GetContactanos()
    {
        string query = "SELECT * FROM Contactanos WHERE Estado = 1";
        return ExecuteQuery(query, null);
    }

    public void UpdateContactanos(int id, string telefonoPrincipal, string emailPrincipal, string direccion)
    {
        string query = @"UPDATE Contactanos 
                         SET TelefonoPrincipal = @TelefonoPrincipal, EmailPrincipal = @EmailPrincipal, Direccion = @Direccion, FechaModificacion = GETDATE() 
                         WHERE IdContactanos = @IdContactanos";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdContactanos", id),
            new SqlParameter("@TelefonoPrincipal", telefonoPrincipal),
            new SqlParameter("@EmailPrincipal", emailPrincipal),
            new SqlParameter("@Direccion", direccion)
        };

        ExecuteNonQuery(query, parameters);
    }

    public void DeleteContactanos(int id)
    {
        string query = "UPDATE Contactanos SET Estado = 0, FechaModificacion = GETDATE() WHERE IdContactanos = @IdContactanos";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdContactanos", id)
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
