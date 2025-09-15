using System;
using System.Drawing;
using System.Windows.Forms;
using GestionBiblioteca.Models;
using GestionBiblioteca.Forms;

namespace GestionBiblioteca.Forms
{
    public class FormUsuario : Form
    {
        private TextBox txtNombre;
        private TextBox txtCorreo;
        private Button btnGuardar, btnCancelar;

        private readonly bool _edicion;
        private readonly Usuario _original;

        public Usuario UsuarioResult { get; private set; }

        public FormUsuario()
        {
            _edicion = false;
            InitializeComponent();
            Text = "Agregar Usuario";
        }

        public FormUsuario(Usuario u) : this()
        {
            _edicion = true;
            _original = u;
            Text = "Editar Usuario";

            txtNombre.Text = u.Nombre;
            txtCorreo.Text = u.CorreoElectronico;
        }

        private void InitializeComponent()
        {
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            ClientSize = new Size(460, 180);
            Font = new Font("Segoe UI", 9F);

            var lblNombre = new Label { Text = "Nombre:", Location = new Point(20, 25), AutoSize = true };
            var lblCorreo = new Label { Text = "Correo:", Location = new Point(20, 70), AutoSize = true };

            txtNombre = new TextBox { Location = new Point(90, 20), Size = new Size(340, 27) };
            txtCorreo = new TextBox { Location = new Point(90, 65), Size = new Size(340, 27) };

            btnGuardar = new Button { Text = "Guardar", Location = new Point(230, 120), Size = new Size(95, 30) };
            btnCancelar = new Button { Text = "Cancelar", Location = new Point(335, 120), Size = new Size(95, 30) };

            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (_, __) => DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[] { lblNombre, lblCorreo, txtNombre, txtCorreo, btnGuardar, btnCancelar });
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text?.Trim() ?? "";
            var correo = txtCorreo.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre es obligatorio.");
                txtNombre.Focus(); return;
            }
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
            {
                MessageBox.Show("Correo inválido.");
                txtCorreo.Focus(); return;
            }

            UsuarioResult = new Usuario
            {
                Id = _edicion ? _original.Id : 0,
                Nombre = nombre,
                CorreoElectronico = correo
            };

            DialogResult = DialogResult.OK;
        }
    }
}
