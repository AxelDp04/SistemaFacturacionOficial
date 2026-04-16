using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaFacturacionOficial
{
    public static class HelperUI
    {
        public static void FormatearFormulario(Form formulario)
        {
            // Centrado y bordes limpios
            formulario.StartPosition = FormStartPosition.CenterScreen;
            formulario.FormBorderStyle = FormBorderStyle.FixedSingle;
            formulario.MaximizeBox = false;

            // --- ESTILO DARKNESS MATE ---
            formulario.BackColor = Color.FromArgb(30, 30, 30);
            formulario.ForeColor = Color.White;

            // Fuente base para todo el formulario (Segoe UI)
            formulario.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Aplicamos estilo recursivo a todos los elementos
            AplicarEstiloControles(formulario.Controls);
        }

        private static void AplicarEstiloControles(Control.ControlCollection controles)
        {
            foreach (Control c in controles)
            {
                // Por defecto, todo texto es blanco
                c.ForeColor = Color.White;

                // --- CONFIGURACIÓN DE FUENTES POR TIPO DE CONTROL ---

                if (c is Label)
                {
                    // Títulos y etiquetas en Semibold para que resalten sobre el gris
                    c.Font = new Font("Segoe UI Semibold", 11f);
                }
                else if (c is Button)
                {
                    Button btn = (Button)c;
                    // Botones con letra clara y profesional
                    btn.Font = new Font("Segoe UI Semibold", 9.5f);

                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
                    btn.BackColor = Color.FromArgb(45, 45, 48);

                    // Efecto sutil al pasar el mouse
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 60, 65);
                }
                else if (c is TextBox || c is DataGridView)
                {
                    // Texto estándar para datos, fondo oscuro para no cansar la vista
                    c.Font = new Font("Segoe UI", 10f);
                    c.BackColor = Color.FromArgb(45, 45, 48);
                }

                // Si el control tiene hijos (Paneles, GroupBox), los estilizamos también
                if (c.HasChildren)
                {
                    AplicarEstiloControles(c.Controls);
                }
            }
        }
    }
}