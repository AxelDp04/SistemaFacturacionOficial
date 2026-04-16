using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();

            // --- ESTÉTICA UNIFICADA ---
            HelperUI.FormatearFormulario(this);
            this.Text = "Sistema de Facturación Oficial - Panel Principal";
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {
            // Espacio para lógica de carga si es necesario
        }

        private void MenuPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Salida limpia del sistema
            Application.Exit();
        }

        // --- NAVEGACIÓN DEL SISTEMA (NOMBRES RESTAURADOS) ---

        // Error CS1061: button1_Click era Facturación
        private void button1_Click(object sender, EventArgs e)
        {
            Facturacion ventanaFactura = new Facturacion();
            ventanaFactura.ShowDialog();
        }

        // Error CS1061: button2_Click era Productos
        private void button2_Click(object sender, EventArgs e)
        {
            Productos ventanaProductos = new Productos();
            ventanaProductos.ShowDialog();
        }

        // Error CS1061: button3_Click era Clientes
        private void button3_Click(object sender, EventArgs e)
        {
            Clientes frm = new Clientes();
            frm.ShowDialog();
        }

        // Mantenemos estos por si acaso, si dan error, cámbialos a buttonX_Click según tu lista
        private void btnHistorial_Click(object sender, EventArgs e)
        {
            ConsultarFacturas ventana = new ConsultarFacturas();
            ventana.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}