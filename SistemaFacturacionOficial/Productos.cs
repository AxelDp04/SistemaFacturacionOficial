using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using SistemaFacturacionOficial.Datos;

namespace SistemaFacturacionOficial
{
    public partial class Productos : Form
    {
        // --- PROPIEDADES PÚBLICAS PARA FACTURACIÓN ---
        public string IdSeleccionado { get; set; }
        public string NombreSeleccionado { get; set; }
        public string PrecioSeleccionado { get; set; }
        public string StockSeleccionado { get; set; }

        public Productos()
        {
            InitializeComponent();

            // --- ESTÉTICA DARKNESS MATE ---
            HelperUI.FormatearFormulario(this);
            ConfigurarGridOscuro();

            LlenarTabla();

            // Suscribir evento de doble clic para selección rápida
            dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick;
        }

        private void ConfigurarGridOscuro()
        {
            dgvProductos.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.EnableHeadersVisualStyles = false;

            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvProductos.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.ReadOnly = true;
            dgvProductos.AllowUserToAddRows = false;
        }

        public void LlenarTabla()
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "SELECT * FROM Productos ORDER BY ProductoID DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, db.leer);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProductos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { db.Cerrar(); }
        }

        // --- CAPTURA DE DATOS AL HACER CLIC ---
        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CapturarDatosFila(e.RowIndex);
            }
        }

        // --- SELECCIÓN RÁPIDA PARA FACTURACIÓN (DOBLE CLIC) ---
        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CapturarDatosFila(e.RowIndex);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void CapturarDatosFila(int index)
        {
            // Llenar propiedades públicas (para Facturacion.cs)
            IdSeleccionado = dgvProductos.Rows[index].Cells["ProductoID"].Value.ToString();
            NombreSeleccionado = dgvProductos.Rows[index].Cells["Nombre"].Value.ToString();
            PrecioSeleccionado = dgvProductos.Rows[index].Cells["Precio"].Value.ToString();
            StockSeleccionado = dgvProductos.Rows[index].Cells["Stock"].Value.ToString();

            // Llenar cajas de texto de este formulario
            txtNombre.Text = NombreSeleccionado;
            txtPrecio.Text = PrecioSeleccionado;
            txtStock.Text = StockSeleccionado;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text) || string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "INSERT INTO Productos (Nombre, Precio, Stock) VALUES (@nombre, @precio, @stock)";
                SqlCommand comando = new SqlCommand(query, db.leer);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text.Replace(",", ".")));
                comando.Parameters.AddWithValue("@stock", int.Parse(txtStock.Text));

                comando.ExecuteNonQuery();
                MessageBox.Show("¡Producto agregado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                LlenarTabla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { db.Cerrar(); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(IdSeleccionado))
            {
                MessageBox.Show("Selecciona un producto de la tabla.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("¿Seguro que quieres eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Conexion db = new Conexion();
                try
                {
                    db.Abrir();
                    string query = "DELETE FROM Productos WHERE ProductoID = @id";
                    SqlCommand comando = new SqlCommand(query, db.leer);
                    comando.Parameters.AddWithValue("@id", IdSeleccionado);
                    comando.ExecuteNonQuery();

                    MessageBox.Show("Producto eliminado correctamente.");
                    LimpiarCampos();
                    LlenarTabla();
                }
                catch { MessageBox.Show("No se puede eliminar: El producto tiene facturas asociadas."); }
                finally { db.Cerrar(); }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(IdSeleccionado))
            {
                MessageBox.Show("Primero selecciona un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "UPDATE Productos SET Nombre=@nombre, Precio=@precio, Stock=@stock WHERE ProductoID=@id";
                SqlCommand comando = new SqlCommand(query, db.leer);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@precio", decimal.Parse(txtPrecio.Text.Replace(",", ".")));
                comando.Parameters.AddWithValue("@stock", int.Parse(txtStock.Text));
                comando.Parameters.AddWithValue("@id", IdSeleccionado);

                comando.ExecuteNonQuery();
                MessageBox.Show("¡Producto actualizado!");
                LlenarTabla();
            }
            catch (Exception ex) { MessageBox.Show("Error al modificar: " + ex.Message); }
            finally { db.Cerrar(); }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            IdSeleccionado = "";
            dgvProductos.ClearSelection();
        }

        // Métodos vacíos para evitar errores de diseñador
        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvProductos_AutoSizeColumnModeChanged(object sender, DataGridViewAutoSizeColumnModeEventArgs e) { }
    }
}