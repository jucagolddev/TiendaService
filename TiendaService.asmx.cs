using System;
using System.Collections.Generic;
using System.Web.Services;
using MySql.Data.MySqlClient; // Usamos la librería instalada [cite: 133]
using System.Configuration;   // Para leer Web.config
using System.Data;

namespace TiendaService
{
    // Definición de la clase del servicio
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class TiendaService : System.Web.Services.WebService
    {
        // --- CONEXIÓN A BASE DE DATOS ---
        private MySqlConnection ObtenerConexion()
        {
            // Leemos la conexión configurada en Web.config [cite: 131]
            string connString = ConfigurationManager.ConnectionStrings["TiendaDBConexion"].ConnectionString;
            return new MySqlConnection(connString);
        }

        // --- MÉTODO 1: Validar Usuario (Login) [cite: 86] ---
        [WebMethod]
        public string ValidarUsuario(string usuario, string clave)
        {
            try
            {
                using (MySqlConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    string sql = "SELECT UsuarioID FROM Usuarios WHERE NombreUsuario = @user AND Contrasena = @pass";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", usuario);
                        cmd.Parameters.AddWithValue("@pass", clave);

                        object result = cmd.ExecuteScalar();
                        if (result != null) return "Login Exitoso. ID: " + result.ToString();
                        return "Error: Credenciales inválidas.";
                    }
                }
            }
            catch (Exception ex) { return "Error: " + ex.Message; }
        }

        // --- MÉTODO 2: Registrar Usuario [cite: 89] ---
        [WebMethod]
        public string RegistrarUsuario(string usuario, string clave, string email)
        {
            try
            {
                using (MySqlConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    string sql = "INSERT INTO Usuarios (NombreUsuario, Contrasena, Email) VALUES (@user, @pass, @mail)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", usuario);
                        cmd.Parameters.AddWithValue("@pass", clave);
                        cmd.Parameters.AddWithValue("@mail", email);
                        cmd.ExecuteNonQuery();
                        return "Usuario registrado correctamente.";
                    }
                }
            }
            catch (Exception ex) { return "Error al registrar: " + ex.Message; }
        }

        // --- MÉTODO 3: Obtener Productos [cite: 108] ---
        [WebMethod]
        public List<string> ObtenerProductos()
        {
            List<string> lista = new List<string>();
            try
            {
                using (MySqlConnection conn = ObtenerConexion())
                {
                    conn.Open();
                    string sql = "SELECT Nombre, Precio FROM Productos";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(reader["Nombre"].ToString() + " - $" + reader["Precio"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex) { lista.Add("Error: " + ex.Message); }
            return lista;
        }
    }
}