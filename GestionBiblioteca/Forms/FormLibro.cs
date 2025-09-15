// FormLibro.cs – versión autocontenida (sin Designer)
using System;
using System.Drawing;
using System.Windows.Forms;
using GestionBiblioteca.Models;
using GestionBiblioteca.Forms;

namespace GestionBiblioteca.Forms
{
    public partial class FormLibro : Form
    {
        private TextBox txtTitulo;
        private TextBox txtAutor;
        private NumericUpDown numAnio;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label lblTitulo;
        private Label lblAutor;
        private Label lblAnio;

        private readonly bool _modoEdicion;
        private readonly Libro _libroOriginal;

        public Libro LibroResult { get; private set; }

        // ---- Constructores ----
        public FormLibro()
        {
            _modoEdicion = false;
            InitializeComponent();
            Text = "Agregar Nuevo Libro";
        }

        public FormLibro(Libro libro) : this()
        {
            _modoEdicion = true;
            _libroOriginal = libro;
            Text = "Editar Libro";

            txtTitulo.Text = libro.Titulo;
            txtAutor.Text = libro.Autor;
            numAnio.Value = libro.Año;
        }

        // ---- InitializeComponent hecho a mano ----
        private void InitializeComponent()
        {
            // Form
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 240);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // Labels
            lblTitulo = new Label { Text = "Título:", AutoSize = true, Location = new Point(24, 24) };
            lblAutor = new Label { Text = "Autor:", AutoSize = true, Location = new Point(24, 74) };
            lblAnio = new Label { Text = "Año:", AutoSize = true, Location = new Point(24, 124) };

            // TextBoxes
            txtTitulo = new TextBox { Location = new Point(90, 20), Size = new Size(400, 27) };
            txtAutor = new TextBox { Location = new Point(90, 70), Size = new Size(400, 27) };

            // NumericUpDown Año
            numAnio = new NumericUpDown
            {
                Location = new Point(90, 120),
                Size = new Size(120, 27),
                Minimum = 1500,
                Maximum = DateTime.Now.Year + 1,
                Value = 2025
            };

            // Botones
            btnGuardar = new Button
            {
                Text = "Guardar",
                Location = new Point(290, 175),
                Size = new Size(100, 32)
            };
            btnGuardar.Click += btnGuardar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(400, 175),
                Size = new Size(100, 32)
            };
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

            // Agregar controles al Form
            Controls.Add(lblTitulo);
            Controls.Add(lblAutor);
            Controls.Add(lblAnio);
            Controls.Add(txtTitulo);
            Controls.Add(txtAutor);
            Controls.Add(numAnio);
            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
        }

        // ---- Guardar ----
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var titulo = txtTitulo.Text?.Trim() ?? "";
            var autor = txtAutor.Text?.Trim() ?? "";
            var anio = (int)numAnio.Value;

            if (string.IsNullOrWhiteSpace(titulo))
            {
                MessageBox.Show("El título es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitulo.Focus(); return;
            }
            if (string.IsNullOrWhiteSpace(autor))
            {
                MessageBox.Show("El autor es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAutor.Focus(); return;
            }
            if (anio < 1500 || anio > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Año fuera de rango.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LibroResult = new Libro(
                _modoEdicion ? _libroOriginal.Id : 0,
                titulo,
                autor,
                anio,
                "",     // genero
                ""      // isbn
            );

            DialogResult = DialogResult.OK;
        }
    }
}
