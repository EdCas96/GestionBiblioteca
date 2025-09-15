// Archivo: Utils/Helpers.cs
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionBiblioteca.Utils
{
    public static class Helpers
    {
        /// <summary>
        /// Configura un DataGridView con estilos estándar
        /// </summary>
        public static void ConfigurarDataGridViewEstandar(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Estilos
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 122, 183);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }

        /// <summary>
        /// Aplica estilo a un botón con colores específicos
        /// </summary>
        public static void AplicarEstiloBoton(Button btn, Color colorFondo, Color colorTexto)
        {
            btn.BackColor = colorFondo;
            btn.ForeColor = colorTexto;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.UseVisualStyleBackColor = false;
            btn.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>
        /// Colores estándar para botones
        /// </summary>
        public static class ColoresBotones
        {
            public static Color Agregar = Color.FromArgb(40, 167, 69);    // Verde
            public static Color Editar = Color.FromArgb(0, 123, 255);     // Azul
            public static Color Eliminar = Color.FromArgb(220, 53, 69);   // Rojo
            public static Color Cancelar = Color.FromArgb(108, 117, 125); // Gris
            public static Color Guardar = Color.FromArgb(40, 167, 69);    // Verde
        }

        /// <summary>
        /// Muestra un mensaje de confirmación
        /// </summary>
        public static bool ConfirmarAccion(string mensaje, string titulo = "Confirmar")
        {
            return MessageBox.Show(mensaje, titulo, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// Muestra un mensaje de éxito
        /// </summary>
        public static void MostrarExito(string mensaje)
        {
            MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Muestra un mensaje de error
        /// </summary>
        public static void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Muestra un mensaje de advertencia
        /// </summary>
        public static void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Centra un formulario en la pantalla
        /// </summary>
        public static void CentrarFormulario(Form form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(
                (Screen.PrimaryScreen.WorkingArea.Width - form.Width) / 2,
                (Screen.PrimaryScreen.WorkingArea.Height - form.Height) / 2);
        }

        /// <summary>
        /// Trunca un texto a una longitud máxima
        /// </summary>
        public static string TruncarTexto(string texto, int longitudMaxima)
        {
            if (string.IsNullOrEmpty(texto) || texto.Length <= longitudMaxima)
                return texto;

            return texto.Substring(0, longitudMaxima - 3) + "...";
        }

        /// <summary>
        /// Formatea una fecha para mostrar en la interfaz
        /// </summary>
        public static string FormatearFecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy");
        }

        /// <summary>
        /// Formatea una fecha con hora para mostrar en la interfaz
        /// </summary>
        public static string FormatearFechaHora(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy HH:mm");
        }

        /// <summary>
        /// Calcula los días entre dos fechas
        /// </summary>
        public static int DiasEntre(DateTime fechaInicio, DateTime fechaFin)
        {
            return (fechaFin - fechaInicio).Days;
        }

        /// <summary>
        /// Valida si todos los controles requeridos están llenos
        /// </summary>
        public static bool ValidarControlesRequeridos(params Control[] controles)
        {
            return controles.All(control =>
            {
                if (control is TextBox textBox)
                    return !string.IsNullOrWhiteSpace(textBox.Text);
                if (control is ComboBox comboBox)
                    return comboBox.SelectedIndex >= 0;
                return true;
            });
        }

        /// <summary>
        /// Limpia todos los controles de texto de un formulario
        /// </summary>
        public static void LimpiarControles(Control contenedor)
        {
            foreach (Control control in contenedor.Controls)
            {
                if (control is TextBox textBox)
                    textBox.Clear();
                else if (control is ComboBox comboBox)
                    comboBox.SelectedIndex = -1;
                else if (control is NumericUpDown numericUpDown)
                    numericUpDown.Value = numericUpDown.Minimum;
                else if (control is CheckBox checkBox)
                    checkBox.Checked = false;
                else if (control.HasChildren)
                    LimpiarControles(control);
            }
        }
    }
}
