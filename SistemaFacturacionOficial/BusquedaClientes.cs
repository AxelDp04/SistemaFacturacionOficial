using SistemaFacturacionOficial.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; // Necesario para los colores
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class BusquedaClientes : Form
    {
        // Propiedades para enviar los datos de vuelta
        public string IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string DocumentoCliente { get; set; }
        public string TelefonoCliente { get; set; }

        public BusquedaClientes()
        {
            InitializeComponent();

            // --- LA MAGIA DE DISEÑO ---
            HelperUI.FormatearFormulario(this); // Centraliza y da tamaño uniforme
            ConfigurarTablaOscura();            // Estilo Darkness Mate al Grid

            LlenarTabla();
        }

        private void ConfigurarTablaOscura()
        {
            dgvBusqueda.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvBusqueda.BorderStyle = BorderStyle.None;
            dgvBusqueda.EnableHeadersVisualStyles = false;

            // Estilo de celdas
            dgvBusqueda.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvBusqueda.DefaultCellStyle.ForeColor = Color.White;
            dgvBusqueda.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvBusqueda.DefaultCellStyle.SelectionForeColor = Color.White;

            // Encabezados
            dgvBusqueda.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvBusqueda.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBusqueda.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvBusqueda.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBusqueda.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBusqueda.ReadOnly = true;
            dgvBusqueda.AllowUserToAddRows = false;
        }

        public void LlenarTabla()
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "SELECT ClienteID, Nombre, Documento, Telefono FROM Clientes";
                SqlDataAdapter adapter = new SqlDataAdapter(query, db.leer);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvBusqueda.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }

        private void AplicarFiltro()
        {
            DataTable dt = (DataTable)dgvBusqueda.DataSource;
            if (dt != null)
            {
                // Filtramos de forma segura
                string filtro = string.Format(
                    "Nombre LIKE '%{0}%' AND Documento LIKE '%{1}%' AND Telefono LIKE '%{2}%'",
                    txtNombre.Text.Replace("'", "''"),
                    txtCedula.Text.Replace("'", "''"),
                    txtTelefono.Text.Replace("'", "''"));

                dt.DefaultView.RowFilter = filtro;
            }
        }

        private void dgvBusqueda_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Capturamos los datos
                IdCliente = dgvBusqueda.Rows[e.RowIndex].Cells["ClienteID"].Value.ToString();
                NombreCliente = dgvBusqueda.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                DocumentoCliente = dgvBusqueda.Rows[e.RowIndex].Cells["Documento"].Value.ToString();
                TelefonoCliente = dgvBusqueda.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // Eventos de búsqueda en tiempo real
        private void txtNombre_TextChanged(object sender, EventArgs e) => AplicarFiltro();
        private void txtCedula_TextChanged(object sender, EventArgs e) => AplicarFiltro();
        private void txtTelefono_TextChanged(object sender, EventArgs e) => AplicarFiltro();
    }
}