using SistemaFacturacionOficial.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; // Necesario para la magia de colores
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class BusquedaProductos : Form
    {
        public string IdProducto { get; set; }
        public string NombreProducto { get; set; }
        public double PrecioProducto { get; set; }
        public int StockProducto { get; set; }

        public BusquedaProductos()
        {
            InitializeComponent();

            // --- APLICANDO LA MAGIA DE DISEÑO ---
            HelperUI.FormatearFormulario(this); // Tamaño y posición centralizada
            ConfigurarGridOscuro();             // Estilo mate para la tabla

            LlenarTablaProductos();
        }

        private void ConfigurarGridOscuro()
        {
            dgvProductos.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.EnableHeadersVisualStyles = false;

            // Filas
            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvProductos.DefaultCellStyle.SelectionForeColor = Color.White;

            // Encabezados
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
        }

        public void LlenarTablaProductos()
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                // Traemos el Stock para validar disponibilidad en la factura
                string query = "SELECT ProductoID, Nombre, Precio, Stock FROM Productos";
                SqlDataAdapter adapter = new SqlDataAdapter(query, db.leer);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProductos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }

        private void AplicarFiltro()
        {
            DataTable dt = (DataTable)dgvProductos.DataSource;
            if (dt != null)
            {
                string filtro = txtNombreProducto.Text.Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format("Nombre LIKE '%{0}%'", filtro);
            }
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Asignamos datos a las propiedades públicas
                    IdProducto = dgvProductos.Rows[e.RowIndex].Cells["ProductoID"].Value.ToString();
                    NombreProducto = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                    PrecioProducto = Convert.ToDouble(dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value);
                    StockProducto = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar producto: " + ex.Message);
                }
            }
        }

        private void txtNombreProducto_TextChanged(object sender, EventArgs e) => AplicarFiltro();

        private void btnBuscarProd_Click(object sender, EventArgs e) => AplicarFiltro();
    }
}