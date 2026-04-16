using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaFacturacionOficial.Datos
{
    public class Conexion
    {
        // El punto '.' significa tu PC local. 
        // Usamos TrustServerCertificate=True para evitar errores de certificado en entornos de desarrollo.
        private string cadena = "Server=.\\SQLEXPRESS;Database=SistemaFacturacion;Integrated Security=True;TrustServerCertificate=True";
        public SqlConnection leer = new SqlConnection();

        public Conexion()
        {
            leer.ConnectionString = cadena;
        }

        public void Abrir()
        {
            if (leer.State == ConnectionState.Closed) leer.Open();
        }

        public void Cerrar()
        {
            if (leer.State == ConnectionState.Open) leer.Close();
        }
    }
}