using Microsoft.Data.SqlClient;
using System;
using System.Data;
public class LoginService
{
    private readonly string _connectionString;

    public LoginService(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Insertar un nuevo usuario
    public void InsertUsuario(string nombreUsuario, string correo, string contrasena)
    {
        string hashedPassword = HashPassword(contrasena); // Hashear la contraseña
        string query = @"INSERT INTO Usuarios (NombreUsuario, Correo, Contrasena, Estado, FechaModificacion) 
                         VALUES (@NombreUsuario, @Correo, @Contrasena, 1, GETDATE())";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@NombreUsuario", nombreUsuario),
            new SqlParameter("@Correo", correo),
            new SqlParameter("@Contrasena", hashedPassword)
        };

        ExecuteNonQuery(query, parameters);
    }

    // Validar login
    public bool ValidateLogin(string correo, string contrasena)
    {
        string query = "SELECT Contrasena FROM Usuarios WHERE Correo = @Correo AND Estado = 1";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@Correo", correo)
        };

        var db = new DatabaseHelper(_connectionString);
        DataTable result = db.ExecuteQuery(query, parameters);

        if (result.Rows.Count == 1)
        {
            string hashedPassword = result.Rows[0]["Contrasena"].ToString();
            return VerifyPassword(contrasena, hashedPassword);
        }

        return false;
    }

    // Cambiar contraseña
    public void ChangePassword(int idUsuario, string nuevaContrasena)
    {
        string hashedPassword = HashPassword(nuevaContrasena);
        string query = @"UPDATE Usuarios 
                         SET Contrasena = @Contrasena, FechaModificacion = GETDATE() 
                         WHERE IdUsuario = @IdUsuario";
        var parameters = new SqlParameter[]
        {
            new SqlParameter("@IdUsuario", idUsuario),
            new SqlParameter("@Contrasena", hashedPassword)
        };

        ExecuteNonQuery(query, parameters);
    }

    // Métodos auxiliares para ejecutar comandos y manejar contraseñas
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

    private string HashPassword(string password)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }

    private bool VerifyPassword(string password, string hashedPassword)
    {
        string hashedInput = HashPassword(password);
        return hashedInput == hashedPassword;
    }
}
