

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

using TallerReparacionesWeb.Datos;
using TallerReparacionesWeb.Logica;

namespace TallerReparacionesWeb.Pages
{
    public class UsuariosModel : PageModel
    {
        [BindProperty]
        public int UsuarioId { get; set; }

        [BindProperty]
        public string Nombre { get; set; } = "";

        [BindProperty]
        public string Correo { get; set; } = "";

        public List<Usuario> ListaUsuarios { get; set; } = new();

        public void OnGet()
        {
            CargarUsuarios();
        }

        public void OnPostGuardar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"INSERT INTO Usuarios
                (
                    Nombre,
                    Correo
                )
                VALUES
                (
                    @Nombre,
                    @Correo
                )";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@Nombre",
                Nombre);

            comando.Parameters.AddWithValue(
                "@Correo",
                Correo);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarUsuarios();
        }

        public void OnPostActualizar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"UPDATE Usuarios
                  SET Nombre = @Nombre,
                      Correo = @Correo
                  WHERE UsuarioId = @UsuarioId";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@UsuarioId",
                UsuarioId);

            comando.Parameters.AddWithValue(
                "@Nombre",
                Nombre);

            comando.Parameters.AddWithValue(
                "@Correo",
                Correo);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarUsuarios();
        }

        public void OnPostEliminar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"DELETE FROM Usuarios
                  WHERE UsuarioId = @UsuarioId";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@UsuarioId",
                UsuarioId);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            ListaUsuarios.Clear();

            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                "SELECT * FROM Usuarios";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            SqlDataReader lector =
                comando.ExecuteReader();

            while (lector.Read())
            {
                Usuario usuario = new();

                usuario.UsuarioId =
                    Convert.ToInt32(
                        lector["UsuarioId"]);

                usuario.Nombre =
                    lector["Nombre"].ToString()!;

                usuario.Correo =
                    lector["Correo"].ToString()!;

                ListaUsuarios.Add(usuario);
            }

            conexion.Close();
        }
    }
}
