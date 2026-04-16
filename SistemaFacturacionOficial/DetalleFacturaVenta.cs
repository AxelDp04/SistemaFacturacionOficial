using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using SistemaFacturacionOficial.Datos;

namespace SistemaFacturacionOficial
{
    public partial class DetalleFacturaVenta : Form
    {
        // Esta variable guardará el ID que le mandamos desde el Historial
        private int _facturaID;

        // Modificamos el constructor para que reciba el ID
        public DetalleFacturaVenta(int facturaID)
        {
            InitializeComponent();
            _facturaID = facturaID;

            // --- LA MAGIA DE DISEÑO ---
            HelperUI.FormatearFormulario(this); // Centraliza y unifica el tamaño
        }

        private void DetalleFacturaVenta_Load(object sender, EventArgs e)
        {
            ConfigurarGridOscuro();
            CargarProductos();

            // Opcional: Cambiar el título de la ventana para mostrar el ID de factura
            this.Text = "Detalle de Factura #" + _facturaID;
        }

        private void ConfigurarGridOscuro()
        {
            dgvDetalle.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvDetalle.BorderStyle = BorderStyle.None;
            dgvDetalle.EnableHeadersVisualStyles = false;

            // Filas
            dgvDetalle.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvDetalle.DefaultCellStyle.ForeColor = Color.White;
            dgvDetalle.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvDetalle.DefaultCellStyle.SelectionForeColor = Color.White;

            // Encabezados
            dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetalle.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.ReadOnly = true;
            dgvDetalle.AllowUserToAddRows = false;
        }

        private void CargarProductos()
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                // Traemos el nombre del producto, cantidad y precio de esa factura específica
                string query = @"SELECT p.Nombre, d.Cantidad, d.PrecioVenta, (d.Cantidad * d.PrecioVenta) as Subtotal
                                 FROM DetalleFactura d
                                 INNER JOIN Productos p ON d.ProductoID = p.ProductoID
                                 WHERE d.FacturaID = @fid";

                SqlDataAdapter adapter = new SqlDataAdapter(query, db.leer);
                adapter.SelectCommand.Parameters.AddWithValue("@fid", _facturaID);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvDetalle.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }
    }
}