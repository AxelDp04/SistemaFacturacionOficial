using SistemaFacturacionOficial.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class ConsultarFacturas : Form
    {
        public ConsultarFacturas()
        {
            InitializeComponent();

            // --- INTEGRANDO LA MAGIA DE DISEÑO ---
            HelperUI.FormatearFormulario(this); // Tamaño uniforme y centrado
        }

        private void ConsultarFacturas_Load(object sender, EventArgs e)
        {
            dtpDesde.Value = DateTime.Now.AddDays(-7);
            dtpHasta.Value = DateTime.Now;

            ConfigurarDisenoOscuro();
            btnBuscarHistorial_Click(null, null);
        }

        private void btnBuscarHistorial_Click(object sender, EventArgs e)
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();

                DateTime fechaDesde = dtpDesde.Value.Date;
                DateTime fechaHasta = dtpHasta.Value.Date.AddDays(1).AddSeconds(-1);

                string query = @"SELECT f.FacturaID, c.Nombre as Cliente, f.Fecha, f.Total,
                                 CASE WHEN f.Estado = 1 THEN 'ACTIVA' ELSE 'ANULADA' END as Estatus
                                 FROM Facturas f 
                                 INNER JOIN Clientes c ON f.ClienteID = c.ClienteID 
                                 WHERE c.Nombre LIKE @nombre 
                                 AND f.Fecha >= @desde AND f.Fecha <= @hasta
                                 ORDER BY f.FacturaID DESC";

                SqlCommand cmd = new SqlCommand(query, db.leer);
                cmd.Parameters.AddWithValue("@nombre", "%" + txtBuscarCliente.Text.Trim() + "%");
                cmd.Parameters.AddWithValue("@desde", fechaDesde);
                cmd.Parameters.AddWithValue("@hasta", fechaHasta);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvFacturas.DataSource = dt;

                // Lógica de Cuadre: Solo sumamos las ACTIVAS
                decimal sumaTotal = 0;
                foreach (DataRow fila in dt.Rows)
                {
                    if (fila["Estatus"].ToString() == "ACTIVA")
                    {
                        sumaTotal += Convert.ToDecimal(fila["Total"]);
                    }
                }

                lblTotalCuadre.Text = "TOTAL VENTAS: $" + sumaTotal.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en la búsqueda: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una factura de la lista primero.");
                return;
            }

            int idFactura = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["FacturaID"].Value);
            string estatus = dgvFacturas.CurrentRow.Cells["Estatus"].Value.ToString();

            if (estatus == "ANULADA")
            {
                MessageBox.Show("Esta factura ya ha sido anulada anteriormente.");
                return;
            }

            DialogResult res = MessageBox.Show($"¿Seguro que deseas anular la factura #{idFactura}?\nEl dinero se restará del cuadre y los productos volverán al stock.",
                "Confirmar Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                EjecutarAnulacion(idFactura);
            }
        }

        private void EjecutarAnulacion(int idFactura)
        {
            Conexion db = new Conexion();
            SqlTransaction transaccion = null;

            try
            {
                db.Abrir();
                transaccion = db.leer.BeginTransaction();

                // 1. Cambiar estado a 0
                string queryAnular = "UPDATE Facturas SET Estado = 0 WHERE FacturaID = @id";
                SqlCommand cmdAnular = new SqlCommand(queryAnular, db.leer, transaccion);
                cmdAnular.Parameters.AddWithValue("@id", idFactura);
                cmdAnular.ExecuteNonQuery();

                // 2. Obtener productos para devolver al stock
                string queryDetalle = "SELECT ProductoID, Cantidad FROM DetalleFactura WHERE FacturaID = @id";
                SqlCommand cmdDetalle = new SqlCommand(queryDetalle, db.leer, transaccion);
                cmdDetalle.Parameters.AddWithValue("@id", idFactura);

                DataTable dtProd = new DataTable();
                using (SqlDataReader rdr = cmdDetalle.ExecuteReader()) { dtProd.Load(rdr); }

                // 3. Devolver stock
                foreach (DataRow fila in dtProd.Rows)
                {
                    string upStock = "UPDATE Productos SET Stock = Stock + @cant WHERE ProductoID = @pid";
                    SqlCommand cmdUp = new SqlCommand(upStock, db.leer, transaccion);
                    cmdUp.Parameters.AddWithValue("@cant", fila["Cantidad"]);
                    cmdUp.Parameters.AddWithValue("@pid", fila["ProductoID"]);
                    cmdUp.ExecuteNonQuery();
                }

                transaccion.Commit();
                MessageBox.Show("Factura anulada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnBuscarHistorial_Click(null, null);
            }
            catch (Exception ex)
            {
                if (transaccion != null) transaccion.Rollback();
                MessageBox.Show("Error al anular: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }

        private void txtBuscarCliente_TextChanged(object sender, EventArgs e)
        {
            btnBuscarHistorial_Click(null, null);
        }

        private void ConfigurarDisenoOscuro()
        {
            // Aplicamos colores mate consistentes
            dgvFacturas.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvFacturas.BorderStyle = BorderStyle.None;
            dgvFacturas.EnableHeadersVisualStyles = false;

            dgvFacturas.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvFacturas.DefaultCellStyle.ForeColor = Color.White;
            dgvFacturas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvFacturas.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvFacturas.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvFacturas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFacturas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvFacturas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.ReadOnly = true;
            dgvFacturas.AllowUserToAddRows = false;
        }

        private void dgvFacturas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int idFactura = Convert.ToInt32(dgvFacturas.Rows[e.RowIndex].Cells["FacturaID"].Value);
                DetalleFacturaVenta ventana = new DetalleFacturaVenta(idFactura);
                ventana.ShowDialog();
            }
        }

        private void dgvFacturas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTotalCuadre_Click(object sender, EventArgs e)
        {

        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}