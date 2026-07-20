

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

using TallerReparacionesWeb.Datos;
using TallerReparacionesWeb.Logica;

namespace TallerReparacionesWeb.Pages
{
    public class EquiposModel : PageModel
    {
        [BindProperty]
        public int EquipoId { get; set; }

        [BindProperty]
        public string NombreEquipo { get; set; } = "";

        [BindProperty]
        public string Marca { get; set; } = "";

        [BindProperty]
        public int UsuarioId { get; set; }

        public List<Equipo> ListaEquipos { get; set; } =
            new();

        public void OnGet()
        {
            CargarEquipos();
        }

        public void OnPostGuardar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"INSERT INTO Equipos
                (
                    NombreEquipo,
                    Marca,
                    UsuarioId
                )
                VALUES
                (
                    @NombreEquipo,
                    @Marca,
                    @UsuarioId
                )";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@NombreEquipo",
                NombreEquipo);

            comando.Parameters.AddWithValue(
                "@Marca",
                Marca);

            comando.Parameters.AddWithValue(
                "@UsuarioId",
                UsuarioId);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarEquipos();
        }

        public void OnPostActualizar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"UPDATE Equipos
                  SET NombreEquipo = @NombreEquipo,
                      Marca = @Marca,
                      UsuarioId = @UsuarioId
                  WHERE EquipoId = @EquipoId";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@EquipoId",
                EquipoId);

            comando.Parameters.AddWithValue(
                "@NombreEquipo",
                NombreEquipo);

            comando.Parameters.AddWithValue(
                "@Marca",
                Marca);

            comando.Parameters.AddWithValue(
                "@UsuarioId",
                UsuarioId);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarEquipos();
        }

        public void OnPostEliminar()
        {
            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                @"DELETE FROM Equipos
                  WHERE EquipoId = @EquipoId";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            comando.Parameters.AddWithValue(
                "@EquipoId",
                EquipoId);

            comando.ExecuteNonQuery();

            conexion.Close();

            CargarEquipos();
        }

        private void CargarEquipos()
        {
            ListaEquipos.Clear();

            ConexionBD conexionBD = new();

            using SqlConnection conexion =
                conexionBD.ObtenerConexion();

            conexion.Open();

            string sql =
                "SELECT * FROM Equipos";

            SqlCommand comando =
                new SqlCommand(sql, conexion);

            SqlDataReader lector =
                comando.ExecuteReader();

            while (lector.Read())
            {
                Equipo equipo = new();

                equipo.EquipoId =
                    Convert.ToInt32(
                        lector["EquipoId"]);

                equipo.NombreEquipo =
                    lector["NombreEquipo"].ToString()!;

                equipo.Marca =
                    lector["Marca"].ToString()!;

                equipo.UsuarioId =
                    Convert.ToInt32(
                        lector["UsuarioId"]);

                ListaEquipos.Add(equipo);
            }

            conexion.Close();
        }
    }
}

