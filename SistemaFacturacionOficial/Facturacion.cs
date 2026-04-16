using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using SistemaFacturacionOficial.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public partial class Facturacion : Form
    {
        string idClienteSeleccionado = "";
        string idProductoSeleccionado = "";
        double precioSeleccionado = 0;
        int stockSeleccionado = 0;

        public Facturacion()
        {
            InitializeComponent();
            ConfigurarDisenoOscuro();
        }

        private void ConfigurarDisenoOscuro()
        {
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            dgvDetalle.BackgroundColor = System.Drawing.Color.FromArgb(30, 30, 30);
            dgvDetalle.BorderStyle = BorderStyle.None;
            dgvDetalle.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            dgvDetalle.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvDetalle.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Black;
            dgvDetalle.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvDetalle.EnableHeadersVisualStyles = false;
        }

        private void btnAgregarLista_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtCantidad.Text, out int cantidad) && cantidad > 0 && cantidad <= stockSeleccionado)
            {
                double subtotal = precioSeleccionado * cantidad;
                dgvDetalle.Rows.Add(idProductoSeleccionado, txtProductoSeleccionado.Text, precioSeleccionado, cantidad, subtotal);
                stockSeleccionado -= cantidad;
                CalcularTotal();
                LimpiarSeleccionProducto();
            }
            else
            {
                MessageBox.Show("Cantidad inválida o stock insuficiente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CalcularTotal()
        {
            double total = 0;
            foreach (DataGridViewRow fila in dgvDetalle.Rows)
            {
                if (fila.Cells[4].Value != null)
                    total += Convert.ToDouble(fila.Cells[4].Value);
            }
            lblTotal.Text = "TOTAL: $" + total.ToString("N2");
        }

        private void btnGenerarFactura_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(idClienteSeleccionado) || dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Complete los datos de la factura.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Conexion db = new Conexion();
            SqlTransaction transaccion = null;

            try
            {
                db.Abrir();
                transaccion = db.leer.BeginTransaction();

                string queryF = "INSERT INTO Facturas (ClienteID, Fecha, Total) VALUES (@cid, @fec, @tot); SELECT SCOPE_IDENTITY();";
                SqlCommand cmdF = new SqlCommand(queryF, db.leer, transaccion);
                cmdF.Parameters.AddWithValue("@cid", idClienteSeleccionado);
                cmdF.Parameters.AddWithValue("@fec", DateTime.Now);

                string totalStr = lblTotal.Text.Replace("TOTAL: $", "").Replace(",", "").Trim();
                decimal totalFinal = decimal.Parse(totalStr);
                cmdF.Parameters.AddWithValue("@tot", totalFinal);

                int facturaID = Convert.ToInt32(cmdF.ExecuteScalar());

                foreach (DataGridViewRow fila in dgvDetalle.Rows)
                {
                    if (fila.Cells[0].Value == null) continue;

                    string queryD = "INSERT INTO DetalleFactura (FacturaID, ProductoID, Cantidad, PrecioVenta) VALUES (@fid, @pid, @cant, @prec)";
                    SqlCommand cmdD = new SqlCommand(queryD, db.leer, transaccion);
                    cmdD.Parameters.AddWithValue("@fid", facturaID);
                    cmdD.Parameters.AddWithValue("@pid", fila.Cells[0].Value);
                    cmdD.Parameters.AddWithValue("@prec", fila.Cells[2].Value);
                    cmdD.Parameters.AddWithValue("@cant", fila.Cells[3].Value);
                    cmdD.ExecuteNonQuery();

                    string queryS = "UPDATE Productos SET Stock = Stock - @cant WHERE ProductoID = @pid";
                    SqlCommand cmdS = new SqlCommand(queryS, db.leer, transaccion);
                    cmdS.Parameters.AddWithValue("@cant", fila.Cells[3].Value);
                    cmdS.Parameters.AddWithValue("@pid", fila.Cells[0].Value);
                    cmdS.ExecuteNonQuery();
                }

                transaccion.Commit();
                GenerarPDFPremium(facturaID, totalFinal);

                MessageBox.Show($"Factura #{facturaID} generada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarTodoFormulario();
            }
            catch (Exception ex)
            {
                if (transaccion != null) transaccion.Rollback();
                MessageBox.Show("Error: " + ex.Message);
            }
            finally { db.Cerrar(); }
        }

        private void GenerarPDFPremium(int nroFactura, decimal total)
        {
            string nombreArchivo = $"Factura_{nroFactura}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), nombreArchivo);

            try
            {
                using (FileStream fs = new FileStream(ruta, FileMode.Create))
                {
                    using (PdfWriter writer = new PdfWriter(fs))
                    {
                        using (PdfDocument pdf = new PdfDocument(writer))
                        {
                            Document doc = new Document(pdf);
                            PdfFont fontBold = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                            doc.Add(new Paragraph("COMPROBANTE ELECTRÓNICO")
                                .SetFont(fontBold).SetFontSize(18)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                            doc.Add(new Paragraph($"Factura: #{nroFactura} | Fecha: {DateTime.Now:dd/MM/yyyy}")
                                .SetFontSize(10).SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));

                            doc.Add(new Paragraph("\n"));
                            doc.Add(new Paragraph($"CLIENTE: {txtNombreClienteFactura.Text}").SetFont(fontBold));

                            Table table = new Table(4).UseAllAvailableWidth();
                            table.AddHeaderCell("Producto");
                            table.AddHeaderCell("Precio");
                            table.AddHeaderCell("Cant.");
                            table.AddHeaderCell("Subtotal");

                            foreach (DataGridViewRow r in dgvDetalle.Rows)
                            {
                                if (r.Cells[0].Value == null) continue;
                                table.AddCell(r.Cells[1].Value.ToString());
                                table.AddCell(r.Cells[2].Value.ToString());
                                table.AddCell(r.Cells[3].Value.ToString());
                                table.AddCell($"${Convert.ToDouble(r.Cells[4].Value):N2}");
                            }
                            doc.Add(table);

                            doc.Add(new Paragraph($"\nTOTAL A PAGAR: ${total:N2}")
                                .SetFont(fontBold).SetFontSize(14)
                                .SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT));

                            doc.Close();
                        }
                    }
                }
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(ruta) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error PDF: " + ex.Message);
            }
        }

        private void LimpiarSeleccionProducto() { txtProductoSeleccionado.Clear(); txtCantidad.Clear(); }

        private void LimpiarTodoFormulario()
        {
            dgvDetalle.Rows.Clear();
            txtNombreClienteFactura.Clear();
            lblTotal.Text = "TOTAL: $0.00";
            idClienteSeleccionado = "";
        }

        // --- BOTONES DE BÚSQUEDA: AQUÍ ESTÁ EL TRUCO ---

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            // SI ESTO DA ERROR ROJO: Cambia 'Clientes' por el nombre de tu Form de clientes
            using (Clientes buscador = new Clientes())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    idClienteSeleccionado = buscador.IdSeleccionado;
                    txtNombreClienteFactura.Text = buscador.NombreSeleccionado;
                }
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            // SI ESTO DA ERROR ROJO: Cambia 'Productos' por el nombre de tu Form de productos
            using (Productos buscador = new Productos())
            {
                if (buscador.ShowDialog() == DialogResult.OK)
                {
                    idProductoSeleccionado = buscador.IdSeleccionado;
                    txtProductoSeleccionado.Text = buscador.NombreSeleccionado;
                    precioSeleccionado = Convert.ToDouble(buscador.PrecioSeleccionado);
                    stockSeleccionado = Convert.ToInt32(buscador.StockSeleccionado);
                    txtCantidad.Focus();
                }
            }
        }
    }
}