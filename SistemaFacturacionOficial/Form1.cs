using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using SistemaFacturacionOficial.Datos;

namespace SistemaFacturacionOficial
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Llamamos a nuestra clase de conexión
                Conexion db = new Conexion();
                db.Abrir();

                // 2. Preparamos la consulta SQL
                string query = "SELECT NombreUsuario FROM Usuarios WHERE NombreUsuario=@user AND Clave=@pass";
                SqlCommand cmd = new SqlCommand(query, db.leer);

                // 3. Pasamos lo que escribiste en los cuadros de texto a la consulta
                cmd.Parameters.AddWithValue("@user", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                // 4. Ejecutamos la búsqueda
                SqlDataReader lector = cmd.ExecuteReader();

                if (lector.Read())
                {
                    MessageBox.Show("¡Acceso exitoso! Bienvenido al sistema.");
                    // Aquí es donde luego programaremos que se abra la otra ventana
                    // 1. Ocultamos el Login
                    this.Hide();

                    // 2. Creamos y mostramos el Menú Principal
                    MenuPrincipal menu = new MenuPrincipal();
                    menu.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos. Intente de nuevo.");
                }

                db.Cerrar();
            }
            catch (Exception ex)
            {
                // Si algo sale mal (como que el servidor SQL esté apagado), saldrá este mensaje
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        }

        // El siguiente paso será poner el código del botón AQUÍ abajo
    }
