using SistemaFacturacionOficial.Datos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class Clientes : Form
    {
        // --- PROPIEDADES PÚBLICAS PARA CONECTAR CON FACTURACIÓN ---
        public string IdSeleccionado { get; set; }
        public string NombreSeleccionado { get; set; }

        int idSeleccionadoInterno = 0;

        public Clientes()
        {
            InitializeComponent();
            HelperUI.FormatearFormulario(this);
            ConfigurarTablaOscura();
            LlenarTabla();

            // Suscribir el evento de doble clic para que sea más fácil seleccionar
            dgvClientes.CellDoubleClick += dgvClientes_CellDoubleClick;
        }

        private void ConfigurarTablaOscura()
        {
            dgvClientes.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvClientes.BorderStyle = BorderStyle.None;
            dgvClientes.EnableHeadersVisualStyles = false;

            dgvClientes.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvClientes.DefaultCellStyle.ForeColor = Color.White;
            dgvClientes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 63, 70);
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.ReadOnly = true;
            dgvClientes.AllowUserToAddRows = false;
        }

        public void LlenarTabla()
        {
            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "SELECT * FROM Clientes";
                SqlDataAdapter adapter = new SqlDataAdapter(query, db.leer);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvClientes.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error al cargar: " + ex.Message); }
            finally { db.Cerrar(); }
        }

        // --- SELECCIÓN AL HACER CLIC ---
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CapturarDatosFila(e.RowIndex);
            }
        }

        // --- SELECCIÓN RÁPIDA PARA FACTURACIÓN (DOBLE CLIC) ---
        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                CapturarDatosFila(e.RowIndex);
                this.DialogResult = DialogResult.OK; // Cierra y avisa a Facturación que ya elegiste
                this.Close();
            }
        }

        private void CapturarDatosFila(int filaIndex)
        {
            // Llenar variables para uso interno (Modificar/Eliminar)
            idSeleccionadoInterno = int.Parse(dgvClientes.Rows[filaIndex].Cells[0].Value.ToString());

            // LLENAR PROPIEDADES PARA FACTURACIÓN
            IdSeleccionado = dgvClientes.Rows[filaIndex].Cells[0].Value.ToString();
            NombreSeleccionado = dgvClientes.Rows[filaIndex].Cells["Nombre"].Value.ToString();

            // Llenar campos de texto
            txtNombreCliente.Text = NombreSeleccionado;
            txtDocumento.Text = dgvClientes.Rows[filaIndex].Cells["Documento"].Value.ToString();
            txtTelefono.Text = dgvClientes.Rows[filaIndex].Cells["Telefono"].Value.ToString();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombreCliente.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "INSERT INTO Clientes (Nombre, Documento, Telefono) VALUES (@nombre, @doc, @tel)";
                SqlCommand comando = new SqlCommand(query, db.leer);
                comando.Parameters.AddWithValue("@nombre", txtNombreCliente.Text);
                comando.Parameters.AddWithValue("@doc", txtDocumento.Text);
                comando.Parameters.AddWithValue("@tel", txtTelefono.Text);
                comando.ExecuteNonQuery();

                MessageBox.Show("Guardado con éxito");
                LlenarTabla();
                LimpiarCampos();
            }
            catch (Exception ex) { MessageBox.Show("Error al agregar: " + ex.Message); }
            finally { db.Cerrar(); }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionadoInterno == 0) { MessageBox.Show("Selecciona un cliente"); return; }

            Conexion db = new Conexion();
            try
            {
                db.Abrir();
                string query = "UPDATE Clientes SET Nombre=@nombre, Documento=@doc, Telefono=@tel WHERE ClienteID=@id";
                SqlCommand comando = new SqlCommand(query, db.leer);
                comando.Parameters.AddWithValue("@nombre", txtNombreCliente.Text);
                comando.Parameters.AddWithValue("@doc", txtDocumento.Text);
                comando.Parameters.AddWithValue("@tel", txtTelefono.Text);
                comando.Parameters.AddWithValue("@id", idSeleccionadoInterno);

                comando.ExecuteNonQuery();
                MessageBox.Show("¡Modificado correctamente!");
                LlenarTabla();
                LimpiarCampos();
            }
            catch (Exception ex) { MessageBox.Show("Error al modificar: " + ex.Message); }
            finally { db.Cerrar(); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionadoInterno == 0) return;

            if (MessageBox.Show("¿Eliminar cliente?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Conexion db = new Conexion();
                try
                {
                    db.Abrir();
                    string query = "DELETE FROM Clientes WHERE ClienteID=@id";
                    SqlCommand comando = new SqlCommand(query, db.leer);
                    comando.Parameters.AddWithValue("@id", idSeleccionadoInterno);
                    comando.ExecuteNonQuery();

                    LlenarTabla();
                    LimpiarCampos();
                }
                catch (Exception ex) { MessageBox.Show("Error al eliminar: " + ex.Message); }
                finally { db.Cerrar(); }
            }
        }

        private void LimpiarCampos()
        {
            txtNombreCliente.Clear();
            txtDocumento.Clear();
            txtTelefono.Clear();
            idSeleccionadoInterno = 0;
            IdSeleccionado = "";
            NombreSeleccionado = "";
        }

        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }
    }
}