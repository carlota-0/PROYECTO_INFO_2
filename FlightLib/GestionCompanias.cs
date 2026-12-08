using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FlightLib.Compania;

namespace FlightLib
{
    // Gestiona la tabla "companias" (nombre, telefono, email) de la base de datos usuarios.db
    public class GestionCompanias
    {
        private SQLiteConnection cnx;
        private string rutaBaseDatos = "usuarios.db";

        // Abre la conexión con la base de datos y crea la tabla de compañías si todavía no existe.
        // Parámetros: ninguno. Devuelve: true si se abre correctamente, false si no existe el archivo.
        public bool Iniciar()
        {
            if (!File.Exists(rutaBaseDatos))
            {
                return false;
            }
            cnx = new SQLiteConnection("Data Source=" + rutaBaseDatos);
            cnx.Open();

            // NOCASE: "iberia" e "Iberia" se consideran la misma compañía
            string sql = "CREATE TABLE IF NOT EXISTS companias " +
                         "(nombre TEXT PRIMARY KEY COLLATE NOCASE, telefono TEXT, email TEXT)";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            command.ExecuteNonQuery();
            return true;
        }

        // Cierra la conexión con la base de datos si está abierta.
        // Parámetros: ninguno. Devuelve: nada (void).
        public void Cerrar()
        {
            if (cnx != null && cnx.State == ConnectionState.Open)
            {
                cnx.Close();
            }
        }

        // Devuelve todas las compañías de la base de datos ordenadas por nombre.
        // Parámetros: ninguno. Devuelve: lista de compañías (vacía si no hay ninguna).
        public List<Compania> ObtenerTodas()
        {
            List<Compania> resultado = new List<Compania>();
            SQLiteCommand command = new SQLiteCommand("SELECT nombre, telefono, email FROM companias ORDER BY nombre", cnx);
            SQLiteDataReader lector = command.ExecuteReader();
            try
            {
                while (lector.Read())
                {
                    string tel = "";
                    string mail = "";
                    if (!lector.IsDBNull(1))
                    {
                        tel = lector.GetString(1);
                    }
                    if (!lector.IsDBNull(2))
                    {
                        mail = lector.GetString(2);
                    }
                    resultado.Add(new Compania(lector.GetString(0), tel, mail));
                }
            }
            finally
            {
                lector.Close();
            }
            return resultado;
        }

        // Busca una compañía por su nombre (sin distinguir mayúsculas).
        // Parámetros: nombre. Devuelve: la compañía, o null si no está registrada.
        public Compania Buscar(string nombre)
        {
            // Consulta con parámetro (@nombre) para evitar inyección SQL
            SQLiteCommand command = new SQLiteCommand("SELECT nombre, telefono, email FROM companias WHERE nombre = @nombre", cnx);
            command.Parameters.AddWithValue("@nombre", nombre);
            SQLiteDataReader lector = command.ExecuteReader();
            try
            {
                if (lector.Read())
                {
                    string tel = "";
                    string mail = "";
                    if (!lector.IsDBNull(1))
                    {
                        tel = lector.GetString(1);
                    }
                    if (!lector.IsDBNull(2))
                    {
                        mail = lector.GetString(2);
                    }
                    return new Compania(lector.GetString(0), tel, mail);
                }
                return null;
            }
            finally
            {
                lector.Close();
            }
        }

        // Inserta una compañía nueva si no existe ya.
        // Parámetros: nombre, telefono, email. Devuelve: 0 si se inserta, -1 si ya existe, -2 si hay error.
        public int Insertar(string nombre, string telefono, string email)
        {
            if (Buscar(nombre) != null)
            {
                return -1;
            }

            SQLiteCommand command = new SQLiteCommand("INSERT INTO companias (nombre, telefono, email) VALUES (@nombre, @telefono, @email)", cnx);
            command.Parameters.AddWithValue("@nombre", nombre);
            command.Parameters.AddWithValue("@telefono", telefono);
            command.Parameters.AddWithValue("@email", email);
            int filas = command.ExecuteNonQuery();

            if (filas == 1)
            {
                return 0;
            }
            return -2;
        }

        // Elimina una compañía de la base de datos.
        // Parámetros: nombre. Devuelve: true si se ha eliminado, false si no existía.
        public bool Eliminar(string nombre)
        {
            SQLiteCommand command = new SQLiteCommand("DELETE FROM companias WHERE nombre = @nombre", cnx);
            command.Parameters.AddWithValue("@nombre", nombre);
            int filas = command.ExecuteNonQuery();
            return filas == 1;
        }
    }
}