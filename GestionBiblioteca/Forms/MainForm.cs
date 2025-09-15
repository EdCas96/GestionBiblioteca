// MainForm.cs
using GestionBiblioteca.Models;
using GestionBiblioteca.Services;
using GestionBiblioteca.Forms;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GestionBiblioteca
{
    public partial class MainForm : Form
    {
        private readonly BibliotecaService bibliotecaService;

        // ===== DTOs de filas para DataGridView =====
        private class UsuarioRow
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string CorreoElectronico { get; set; }
            public int LibrosPrestados { get; set; }
        }

        private class PrestamoRow
        {
            public int Id { get; set; }
            public string Libro { get; set; }
            public string Usuario { get; set; }
            public DateTime FechaPrestamo { get; set; }
        }

        public MainForm()
        {
            InitializeComponent();
            bibliotecaService = new BibliotecaService();
            btnDocumentacion.Click += BtnDocumentacion_Click;

            // ==== Pestaña LIBROS ====
            ConfigurarDataGridViewLibros();
            ConfigurarGraficosLibros();
            CargarDatosLibros();
            ConfigurarEventosLibros();
            ActualizarGraficoTopLibros();
            ActualizarGraficoTopUsuarios();

            // ==== Pestaña USUARIOS ====
            ConfigurarDataGridViewUsuarios();
            ConfigurarChartUsuariosResumen();
            CargarDatosUsuarios();
            ConfigurarEventosUsuarios();
            ActualizarGraficoUsuariosResumen();

            // ==== Pestaña PRÉSTAMOS ====
            ConfigurarDataGridViewPrestamos();
            ConfigurarChartPrestamos();
            CargarCombosPrestamo();
            ConfigurarEventosPrestamos();
            CargarPrestamosActivos();
            ActualizarGraficoPrestamosResumen();
        }

        // =========================================================
        // ===============   LIBROS (UI + lógica)   ===============
        // =========================================================

        private void ConfigurarDataGridViewLibros()
        {
            dataGridViewLibros.Columns.Clear();
            dataGridViewLibros.AutoGenerateColumns = false;

            dataGridViewLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLibros.MultiSelect = false;
            dataGridViewLibros.ReadOnly = true;
            dataGridViewLibros.AllowUserToAddRows = false;
            dataGridViewLibros.AllowUserToDeleteRows = false;
            dataGridViewLibros.AllowUserToResizeRows = false;
            dataGridViewLibros.RowHeadersVisible = false;

            dataGridViewLibros.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dataGridViewLibros.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Titulo",
                HeaderText = "Título",
                DataPropertyName = "Titulo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewLibros.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Autor",
                HeaderText = "Autor",
                DataPropertyName = "Autor",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewLibros.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Año",
                HeaderText = "Año",
                DataPropertyName = "Año",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dataGridViewLibros.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dataGridViewLibros.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Bold);
            dataGridViewLibros.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewLibros.ColumnHeadersHeight = 35;

            dataGridViewLibros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dataGridViewLibros.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 122, 183);
            dataGridViewLibros.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ConfigurarGraficosLibros()
        {
            ConfigurarChartTopLibros();
            ConfigurarChartTopUsuarios();
        }

        private void ConfigurarChartTopLibros()
        {
            chartTopLibros.Series.Clear();
            chartTopLibros.ChartAreas.Clear();
            chartTopLibros.Titles.Clear();

            var area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisX.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisY.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisX.Interval = 1;
            chartTopLibros.ChartAreas.Add(area);

            var s = new Series("Prestamos")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.FromArgb(51, 122, 183),
                IsValueShownAsLabel = true,
                ChartArea = "MainArea"
            };
            s.LabelForeColor = Color.White;
            s.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            chartTopLibros.Series.Add(s);

            chartTopLibros.Legends.Clear();
            chartTopLibros.BackColor = Color.White;
            chartTopLibros.BorderSkin.SkinStyle = BorderSkinStyle.None;
        }

        private void ConfigurarChartTopUsuarios()
        {
            chartTopUsers.Series.Clear();
            chartTopUsers.ChartAreas.Clear();
            chartTopUsers.Titles.Clear();

            var area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisX.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisY.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisX.Interval = 1;
            chartTopUsers.ChartAreas.Add(area);

            var s = new Series("Prestamos")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.FromArgb(40, 167, 69),
                IsValueShownAsLabel = true,
                ChartArea = "MainArea"
            };
            s.LabelForeColor = Color.White;
            s.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            chartTopUsers.Series.Add(s);

            chartTopUsers.Legends.Clear();
            chartTopUsers.BackColor = Color.White;
            chartTopUsers.BorderSkin.SkinStyle = BorderSkinStyle.None;
        }

        private void CargarDatosLibros()
        {
            try
            {
                var libros = bibliotecaService.ObtenerTodosLosLibros();
                dataGridViewLibros.DataSource = null;
                dataGridViewLibros.DataSource = libros.ToList();
                dataGridViewLibros.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los libros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarGraficoTopLibros()
        {
            try
            {
                var topLibros = bibliotecaService.ObtenerLibrosMasPrestados(5).ToList();
                var s = chartTopLibros.Series["Prestamos"];
                s.Points.Clear();

                foreach (var l in topLibros)
                {
                    if (l.VecesPrestado > 0)
                    {
                        string nombreCorto = l.Titulo.Length > 15 ? l.Titulo.Substring(0, 15) + "..." : l.Titulo;
                        s.Points.AddXY(nombreCorto, l.VecesPrestado);
                    }
                }

                if (s.Points.Count == 0) s.Points.AddXY("Sin datos", 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar gráfico de libros: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ActualizarGraficoTopUsuarios()
        {
            try
            {
                var topUsuarios = bibliotecaService.ObtenerUsuariosMasActivos(5).ToList();
                var s = chartTopUsers.Series["Prestamos"];
                s.Points.Clear();

                foreach (var u in topUsuarios)
                {
                    if (u.TotalPrestamos > 0)
                    {
                        string nombre = u.Nombre.Length > 15 ? u.Nombre.Substring(0, 15) + "..." : u.Nombre;
                        s.Points.AddXY(nombre, u.TotalPrestamos);
                    }
                }

                if (s.Points.Count == 0) s.Points.AddXY("Sin datos", 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar gráfico de usuarios: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ConfigurarEventosLibros()
        {
            btnAgregarLibro.Click += BtnAgregarLibro_Click;
            btnEditarLibro.Click += BtnEditarLibro_Click;
            btnEliminarLibro.Click += BtnEliminarLibro_Click;

            dataGridViewLibros.SelectionChanged += (_, __) => ActualizarEstadoBotonesLibros();
            ActualizarEstadoBotonesLibros();
        }

        private void ActualizarEstadoBotonesLibros()
        {
            bool hay = dataGridViewLibros.SelectedRows.Count > 0;
            btnEditarLibro.Enabled = hay;
            btnEliminarLibro.Enabled = hay;
        }

        private void BtnAgregarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                using var form = new FormLibro();
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (bibliotecaService.AgregarLibro(form.LibroResult))
                    {
                        CargarDatosLibros();
                        ActualizarGraficoTopLibros();
                        ActualizarGraficoTopUsuarios();
                    }
                    else MessageBox.Show("Error al agregar el libro.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLibros.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un libro para editar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var libro = (Libro)dataGridViewLibros.SelectedRows[0].DataBoundItem;
                using var form = new FormLibro(libro);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (bibliotecaService.ActualizarLibro(form.LibroResult))
                    {
                        CargarDatosLibros();
                        ActualizarGraficoTopLibros();
                        ActualizarGraficoTopUsuarios();
                    }
                    else MessageBox.Show("No se pudo actualizar.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminarLibro_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewLibros.SelectedRows.Count == 0) return;

                var libro = (Libro)dataGridViewLibros.SelectedRows[0].DataBoundItem;
                if (MessageBox.Show($"¿Eliminar '{libro.Titulo}'?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (!bibliotecaService.EliminarLibro(libro.Id))
                        MessageBox.Show("No se puede eliminar: tiene préstamos registrados.",
                            "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    CargarDatosLibros();
                    ActualizarGraficoTopLibros();
                    ActualizarGraficoTopUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // =============   USUARIOS (UI + lógica)   ===============
        // =========================================================

        private void ConfigurarDataGridViewUsuarios()
        {
            dataGridViewUsuarios.Columns.Clear();
            dataGridViewUsuarios.AutoGenerateColumns = false;

            dataGridViewUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUsuarios.MultiSelect = false;
            dataGridViewUsuarios.ReadOnly = true;
            dataGridViewUsuarios.AllowUserToAddRows = false;
            dataGridViewUsuarios.AllowUserToDeleteRows = false;
            dataGridViewUsuarios.AllowUserToResizeRows = false;
            dataGridViewUsuarios.RowHeadersVisible = false;

            dataGridViewUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dataGridViewUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Correo",
                HeaderText = "Correo electrónico",
                DataPropertyName = "CorreoElectronico",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewUsuarios.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Prestamos",
                HeaderText = "Libros prestados",
                DataPropertyName = "LibrosPrestados",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dataGridViewUsuarios.ColumnHeadersHeight = 35;
            dataGridViewUsuarios.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewUsuarios.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dataGridViewUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(51, 122, 183);
            dataGridViewUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;

            dataGridViewUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarDatosUsuarios()
        {
            var rows = bibliotecaService.ObtenerTodosLosUsuarios()
                .Select(u => new UsuarioRow
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    CorreoElectronico = u.CorreoElectronico,
                    LibrosPrestados = bibliotecaService.ContarPrestamosDeUsuario(u.Id)
                })
                .ToList();

            dataGridViewUsuarios.DataSource = null;
            dataGridViewUsuarios.DataSource = rows;
        }

        private void ConfigurarChartUsuariosResumen()
        {
            chartUsuariosResumen.Series.Clear();
            chartUsuariosResumen.ChartAreas.Clear();
            chartUsuariosResumen.Titles.Clear();

            var area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisX.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisY.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisX.Interval = 1;
            chartUsuariosResumen.ChartAreas.Add(area);

            var s = new Series("Usuarios")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.FromArgb(23, 162, 184),
                IsValueShownAsLabel = true,
                ChartArea = "MainArea"
            };
            s.LabelForeColor = Color.White;
            s.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            chartUsuariosResumen.Series.Add(s);

            chartUsuariosResumen.Legends.Clear();
            chartUsuariosResumen.BackColor = Color.White;
            chartUsuariosResumen.BorderSkin.SkinStyle = BorderSkinStyle.None;
        }

        private void ActualizarGraficoUsuariosResumen()
        {
            var activos = bibliotecaService.ContarUsuariosActivos();
            var total = bibliotecaService.ContarUsuariosRegistrados();

            var s = chartUsuariosResumen.Series["Usuarios"];
            s.Points.Clear();
            s.Points.AddXY("Activos", activos);
            s.Points.AddXY("Registrados", total);
        }

        private void ConfigurarEventosUsuarios()
        {
            btnAgregarUsuario.Click += BtnAgregarUsuario_Click;
            btnEditarUsuario.Click += BtnEditarUsuario_Click;
            btnEliminarUsuario.Click += BtnEliminarUsuario_Click;

            dataGridViewUsuarios.SelectionChanged += (_, __) =>
            {
                bool hay = dataGridViewUsuarios.SelectedRows.Count > 0;
                btnEditarUsuario.Enabled = hay;
                btnEliminarUsuario.Enabled = hay;
            };
        }

        private void BtnAgregarUsuario_Click(object sender, EventArgs e)
        {
            using var f = new FormUsuario();
            if (f.ShowDialog() == DialogResult.OK)
            {
                if (bibliotecaService.AgregarUsuario(f.UsuarioResult))
                {
                    CargarDatosUsuarios();
                    ActualizarGraficoUsuariosResumen();
                    ActualizarGraficoTopUsuarios();
                }
                else MessageBox.Show("Datos inválidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditarUsuario_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsuarios.SelectedRows.Count == 0) return;

            var row = (UsuarioRow)dataGridViewUsuarios.SelectedRows[0].DataBoundItem;
            var usuario = new Usuario { Id = row.Id, Nombre = row.Nombre, CorreoElectronico = row.CorreoElectronico };

            using var f = new FormUsuario(usuario);
            if (f.ShowDialog() == DialogResult.OK)
            {
                if (bibliotecaService.ActualizarUsuario(f.UsuarioResult))
                {
                    CargarDatosUsuarios();
                    ActualizarGraficoUsuariosResumen();
                    ActualizarGraficoTopUsuarios();
                }
            }
        }

        private void BtnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (dataGridViewUsuarios.SelectedRows.Count == 0) return;

            var row = (UsuarioRow)dataGridViewUsuarios.SelectedRows[0].DataBoundItem;

            if (MessageBox.Show($"¿Eliminar al usuario '{row.Nombre}'?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!bibliotecaService.EliminarUsuario(row.Id))
                    MessageBox.Show("No se puede eliminar: tiene préstamos registrados.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                CargarDatosUsuarios();
                ActualizarGraficoUsuariosResumen();
                ActualizarGraficoTopUsuarios();
            }
        }

        // =========================================================
        // ============   PRÉSTAMOS (UI + lógica)   ===============
        // =========================================================

        private void ConfigurarDataGridViewPrestamos()
        {
            dataGridViewPrestamos.Columns.Clear();
            dataGridViewPrestamos.AutoGenerateColumns = false;

            dataGridViewPrestamos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPrestamos.MultiSelect = false;
            dataGridViewPrestamos.ReadOnly = true;
            dataGridViewPrestamos.AllowUserToAddRows = false;
            dataGridViewPrestamos.AllowUserToDeleteRows = false;
            dataGridViewPrestamos.AllowUserToResizeRows = false;
            dataGridViewPrestamos.RowHeadersVisible = false;

            dataGridViewPrestamos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Id",
                HeaderText = "ID",
                DataPropertyName = "Id",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            dataGridViewPrestamos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Libro",
                HeaderText = "Libro",
                DataPropertyName = "Libro",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewPrestamos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Usuario",
                HeaderText = "Usuario",
                DataPropertyName = "Usuario",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dataGridViewPrestamos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha préstamo",
                DataPropertyName = "FechaPrestamo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });

            dataGridViewPrestamos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Estado inicial del botón Devolver
            btnDevolverPrestamo.Enabled = false;
        }

        private void ConfigurarChartPrestamos()
        {
            chartPrestamos.Series.Clear();
            chartPrestamos.ChartAreas.Clear();
            chartPrestamos.Titles.Clear();

            var area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisX.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisY.LabelStyle.Font = new Font("Microsoft Sans Serif", 8);
            area.AxisX.Interval = 1;
            chartPrestamos.ChartAreas.Add(area);

            var s = new Series("Prestamos")
            {
                ChartType = SeriesChartType.Column,
                IsXValueIndexed = true,
                Color = Color.FromArgb(108, 117, 125),
                IsValueShownAsLabel = true,
                ChartArea = "MainArea"
            };
            s.LabelForeColor = Color.White;
            s.Font = new Font("Microsoft Sans Serif", 8, FontStyle.Bold);
            chartPrestamos.Series.Add(s);

            chartPrestamos.Legends.Clear();
            chartPrestamos.BackColor = Color.White;
            chartPrestamos.BorderSkin.SkinStyle = BorderSkinStyle.None;
        }

        private void CargarCombosPrestamo()
        {
            comboBoxUsuarios.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLibros.DropDownStyle = ComboBoxStyle.DropDownList;

            var usuarios = bibliotecaService.ObtenerTodosLosUsuarios()
                .Select(u => new { u.Id, Texto = $"{u.Id} - {u.Nombre}" })
                .ToList();
            comboBoxUsuarios.DisplayMember = "Texto";
            comboBoxUsuarios.ValueMember = "Id";
            comboBoxUsuarios.DataSource = usuarios;

            var libros = bibliotecaService.ObtenerTodosLosLibros()
                .Select(l => new { l.Id, Texto = $"{l.Id} - {l.Titulo}" })
                .ToList();
            comboBoxLibros.DisplayMember = "Texto";
            comboBoxLibros.ValueMember = "Id";
            comboBoxLibros.DataSource = libros;

            // Valores por defecto para días
            if (numericUpDownDias.Minimum < 1) numericUpDownDias.Minimum = 1;
            if (numericUpDownDias.Value < 1) numericUpDownDias.Value = 7;
        }

        private void CargarPrestamosActivos()
        {
            var activos = bibliotecaService.ObtenerPrestamosActivos()
                .Select(p => new PrestamoRow
                {
                    Id = p.Id,
                    Libro = bibliotecaService.ObtenerTodosLosLibros().First(l => l.Id == p.LibroId).Titulo,
                    Usuario = bibliotecaService.ObtenerTodosLosUsuarios().First(u => u.Id == p.UsuarioId).Nombre,
                    FechaPrestamo = p.FechaPrestamo
                })
                .OrderByDescending(r => r.FechaPrestamo)
                .ToList();

            dataGridViewPrestamos.DataSource = null;
            dataGridViewPrestamos.DataSource = activos;
        }

        private void ActualizarGraficoPrestamosResumen()
        {
            var activos = bibliotecaService.ObtenerPrestamosActivos().Count();
            var totales = bibliotecaService.ObtenerTodosLosPrestamos().Count();

            var s = chartPrestamos.Series["Prestamos"];
            s.Points.Clear();
            s.Points.AddXY("Activos", activos);
            s.Points.AddXY("Totales", totales);
        }

        private void ConfigurarEventosPrestamos()
        {
            btnPrestar.Click += BtnPrestar_Click;
            btnDevolverPrestamo.Click += BtnDevolverPrestamo_Click;

            dataGridViewPrestamos.SelectionChanged += (_, __) =>
                btnDevolverPrestamo.Enabled = dataGridViewPrestamos.SelectedRows.Count > 0;
        }

        private void BtnPrestar_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxUsuarios.SelectedValue is int usuarioId &&
                    comboBoxLibros.SelectedValue is int libroId)
                {
                    // Usar el número de días para simular fecha de devolución prevista (opcional)
                    var dias = (int)numericUpDownDias.Value;
                    var fecha = DateTime.Now; // podrías usar otra fecha base si lo deseas
                    bibliotecaService.Prestar(libroId, usuarioId, fecha);

                    CargarPrestamosActivos();
                    ActualizarGraficoPrestamosResumen();

                    // Refrescar también gráficos y grids relacionados
                    ActualizarGraficoTopLibros();
                    ActualizarGraficoTopUsuarios();
                    CargarDatosUsuarios();
                }
                else
                {
                    MessageBox.Show("Seleccione un usuario y un libro.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo crear el préstamo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDevolverPrestamo_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewPrestamos.SelectedRows.Count == 0) return;

                var row = (PrestamoRow)dataGridViewPrestamos.SelectedRows[0].DataBoundItem;

                if (MessageBox.Show($"¿Marcar como devuelto el préstamo #{row.Id}?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (bibliotecaService.Devolver(row.Id))
                    {
                        CargarPrestamosActivos();
                        ActualizarGraficoPrestamosResumen();

                        // Refrescar también gráficos y grids relacionados
                        ActualizarGraficoTopLibros();
                        ActualizarGraficoTopUsuarios();
                        CargarDatosUsuarios();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo devolver el préstamo: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnDocumentacion_Click(object sender, EventArgs e)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string docsDir = System.IO.Path.Combine(baseDir, "Docs");

                string[] candidates =
                {
            System.IO.Path.Combine(baseDir, "DOCUMENTACION.pdf"),
            System.IO.Path.Combine(baseDir, "DOCUMENTACION.html"),
            System.IO.Path.Combine(docsDir, "DOCUMENTACION.pdf"),
            System.IO.Path.Combine(docsDir, "DOCUMENTACION.html"),
        };

                foreach (var file in candidates)
                {
                    if (System.IO.File.Exists(file))
                    {
                        var psi = new System.Diagnostics.ProcessStartInfo(file) { UseShellExecute = true };
                        System.Diagnostics.Process.Start(psi);
                        return;
                    }
                }

                MessageBox.Show("No se encontró DOCUMENTACION.{pdf|html} en la carpeta raíz ni en /Docs.",
                    "Documentación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir la documentación: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryOpenLocalDocumentation()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] candidates =
                {
            Path.Combine(baseDir, "DOCUMENTACION.pdf"),
            Path.Combine(baseDir, "DOCUMENTACION.html"),
            Path.Combine(baseDir, "README.pdf"),
            Path.Combine(baseDir, "README.html")
        };

                foreach (var file in candidates)
                {
                    if (File.Exists(file))
                    {
                        var psi = new ProcessStartInfo(file) { UseShellExecute = true };
                        Process.Start(psi);
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
