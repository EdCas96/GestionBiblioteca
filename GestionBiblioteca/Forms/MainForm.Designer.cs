namespace GestionBiblioteca
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            tabControl1 = new TabControl();
            tabAdminLibros = new TabPage();
            groupBoxTopUsuarios = new GroupBox();
            chartTopUsers = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxTopLibros = new GroupBox();
            chartTopLibros = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxLibros = new GroupBox();
            btnEliminarLibro = new Button();
            btnEditarLibro = new Button();
            btnAgregarLibro = new Button();
            dataGridViewLibros = new DataGridView();
            tabAdminUsuarios = new TabPage();
            groupBox2 = new GroupBox();
            chartUsuariosResumen = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox1 = new GroupBox();
            btnEliminarUsuario = new Button();
            btnEditarUsuario = new Button();
            btnAgregarUsuario = new Button();
            dataGridViewUsuarios = new DataGridView();
            tabGestionPrestamos = new TabPage();
            groupBox5 = new GroupBox();
            chartPrestamos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBox4 = new GroupBox();
            dataGridViewPrestamos = new DataGridView();
            groupBox3 = new GroupBox();
            numericUpDownDias = new NumericUpDown();
            label3 = new Label();
            btnDevolverPrestamo = new Button();
            comboBoxLibros = new ComboBox();
            label2 = new Label();
            btnPrestar = new Button();
            comboBoxUsuarios = new ComboBox();
            label1 = new Label();
            labelMainForm1 = new Label();
            labelMainForm2 = new Label();
            btnDocumentacion = new Button();
            tabControl1.SuspendLayout();
            tabAdminLibros.SuspendLayout();
            groupBoxTopUsuarios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTopUsers).BeginInit();
            groupBoxTopLibros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTopLibros).BeginInit();
            groupBoxLibros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLibros).BeginInit();
            tabAdminUsuarios.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartUsuariosResumen).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsuarios).BeginInit();
            tabGestionPrestamos.SuspendLayout();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartPrestamos).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPrestamos).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDias).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabAdminLibros);
            tabControl1.Controls.Add(tabAdminUsuarios);
            tabControl1.Controls.Add(tabGestionPrestamos);
            tabControl1.Location = new Point(-1, 84);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1250, 521);
            tabControl1.TabIndex = 0;
            // 
            // tabAdminLibros
            // 
            tabAdminLibros.Controls.Add(groupBoxTopUsuarios);
            tabAdminLibros.Controls.Add(groupBoxTopLibros);
            tabAdminLibros.Controls.Add(groupBoxLibros);
            tabAdminLibros.Location = new Point(4, 24);
            tabAdminLibros.Name = "tabAdminLibros";
            tabAdminLibros.Padding = new Padding(3);
            tabAdminLibros.Size = new Size(1242, 493);
            tabAdminLibros.TabIndex = 0;
            tabAdminLibros.Text = "Administrar Libros";
            tabAdminLibros.UseVisualStyleBackColor = true;
            // 
            // groupBoxTopUsuarios
            // 
            groupBoxTopUsuarios.Controls.Add(chartTopUsers);
            groupBoxTopUsuarios.Location = new Point(765, 242);
            groupBoxTopUsuarios.Name = "groupBoxTopUsuarios";
            groupBoxTopUsuarios.Size = new Size(468, 229);
            groupBoxTopUsuarios.TabIndex = 3;
            groupBoxTopUsuarios.TabStop = false;
            groupBoxTopUsuarios.Text = "Usuarios mas activos";
            // 
            // chartTopUsers
            // 
            chartArea1.Name = "ChartArea1";
            chartTopUsers.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTopUsers.Legends.Add(legend1);
            chartTopUsers.Location = new Point(34, 40);
            chartTopUsers.Name = "chartTopUsers";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartTopUsers.Series.Add(series1);
            chartTopUsers.Size = new Size(404, 165);
            chartTopUsers.TabIndex = 0;
            chartTopUsers.Text = "chart1";
            // 
            // groupBoxTopLibros
            // 
            groupBoxTopLibros.Controls.Add(chartTopLibros);
            groupBoxTopLibros.Location = new Point(768, 6);
            groupBoxTopLibros.Name = "groupBoxTopLibros";
            groupBoxTopLibros.Size = new Size(465, 211);
            groupBoxTopLibros.TabIndex = 2;
            groupBoxTopLibros.TabStop = false;
            groupBoxTopLibros.Text = "Libros mas prestados";
            // 
            // chartTopLibros
            // 
            chartArea2.Name = "ChartArea1";
            chartTopLibros.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            chartTopLibros.Legends.Add(legend2);
            chartTopLibros.Location = new Point(22, 38);
            chartTopLibros.Name = "chartTopLibros";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            chartTopLibros.Series.Add(series2);
            chartTopLibros.Size = new Size(424, 156);
            chartTopLibros.TabIndex = 0;
            chartTopLibros.Text = "chart1";
            // 
            // groupBoxLibros
            // 
            groupBoxLibros.Controls.Add(btnEliminarLibro);
            groupBoxLibros.Controls.Add(btnEditarLibro);
            groupBoxLibros.Controls.Add(btnAgregarLibro);
            groupBoxLibros.Controls.Add(dataGridViewLibros);
            groupBoxLibros.Location = new Point(6, 6);
            groupBoxLibros.Name = "groupBoxLibros";
            groupBoxLibros.Size = new Size(726, 384);
            groupBoxLibros.TabIndex = 1;
            groupBoxLibros.TabStop = false;
            groupBoxLibros.Text = "Lista de libros";
            // 
            // btnEliminarLibro
            // 
            btnEliminarLibro.Location = new Point(612, 56);
            btnEliminarLibro.Name = "btnEliminarLibro";
            btnEliminarLibro.Size = new Size(75, 23);
            btnEliminarLibro.TabIndex = 3;
            btnEliminarLibro.Text = "Eliminar";
            btnEliminarLibro.UseVisualStyleBackColor = true;
            // 
            // btnEditarLibro
            // 
            btnEditarLibro.Location = new Point(518, 56);
            btnEditarLibro.Name = "btnEditarLibro";
            btnEditarLibro.Size = new Size(75, 23);
            btnEditarLibro.TabIndex = 2;
            btnEditarLibro.Text = "Editar";
            btnEditarLibro.UseVisualStyleBackColor = true;
            // 
            // btnAgregarLibro
            // 
            btnAgregarLibro.Location = new Point(422, 56);
            btnAgregarLibro.Name = "btnAgregarLibro";
            btnAgregarLibro.Size = new Size(75, 23);
            btnAgregarLibro.TabIndex = 1;
            btnAgregarLibro.Text = "Agregar";
            btnAgregarLibro.UseVisualStyleBackColor = true;
            // 
            // dataGridViewLibros
            // 
            dataGridViewLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLibros.Location = new Point(6, 110);
            dataGridViewLibros.Name = "dataGridViewLibros";
            dataGridViewLibros.Size = new Size(698, 236);
            dataGridViewLibros.TabIndex = 0;
            // 
            // tabAdminUsuarios
            // 
            tabAdminUsuarios.Controls.Add(groupBox2);
            tabAdminUsuarios.Controls.Add(groupBox1);
            tabAdminUsuarios.Location = new Point(4, 24);
            tabAdminUsuarios.Name = "tabAdminUsuarios";
            tabAdminUsuarios.Padding = new Padding(3);
            tabAdminUsuarios.Size = new Size(1242, 493);
            tabAdminUsuarios.TabIndex = 1;
            tabAdminUsuarios.Text = "Administrar Usuarios";
            tabAdminUsuarios.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chartUsuariosResumen);
            groupBox2.Location = new Point(718, 6);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(506, 337);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Estadisticas de usuarios";
            // 
            // chartUsuariosResumen
            // 
            chartArea3.Name = "ChartArea1";
            chartUsuariosResumen.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chartUsuariosResumen.Legends.Add(legend3);
            chartUsuariosResumen.Location = new Point(66, 38);
            chartUsuariosResumen.Name = "chartUsuariosResumen";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chartUsuariosResumen.Series.Add(series3);
            chartUsuariosResumen.Size = new Size(418, 260);
            chartUsuariosResumen.TabIndex = 0;
            chartUsuariosResumen.Text = "chart2";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnEliminarUsuario);
            groupBox1.Controls.Add(btnEditarUsuario);
            groupBox1.Controls.Add(btnAgregarUsuario);
            groupBox1.Controls.Add(dataGridViewUsuarios);
            groupBox1.Location = new Point(9, 6);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(693, 337);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lista de Usuarios";
            // 
            // btnEliminarUsuario
            // 
            btnEliminarUsuario.Location = new Point(532, 38);
            btnEliminarUsuario.Name = "btnEliminarUsuario";
            btnEliminarUsuario.Size = new Size(75, 23);
            btnEliminarUsuario.TabIndex = 3;
            btnEliminarUsuario.Text = "Eliminar";
            btnEliminarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnEditarUsuario
            // 
            btnEditarUsuario.Location = new Point(432, 38);
            btnEditarUsuario.Name = "btnEditarUsuario";
            btnEditarUsuario.Size = new Size(75, 23);
            btnEditarUsuario.TabIndex = 2;
            btnEditarUsuario.Text = "Editar";
            btnEditarUsuario.UseVisualStyleBackColor = true;
            // 
            // btnAgregarUsuario
            // 
            btnAgregarUsuario.Location = new Point(331, 38);
            btnAgregarUsuario.Name = "btnAgregarUsuario";
            btnAgregarUsuario.Size = new Size(75, 23);
            btnAgregarUsuario.TabIndex = 1;
            btnAgregarUsuario.Text = "Agregar";
            btnAgregarUsuario.UseVisualStyleBackColor = true;
            // 
            // dataGridViewUsuarios
            // 
            dataGridViewUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUsuarios.Location = new Point(6, 90);
            dataGridViewUsuarios.Name = "dataGridViewUsuarios";
            dataGridViewUsuarios.Size = new Size(681, 241);
            dataGridViewUsuarios.TabIndex = 0;
            // 
            // tabGestionPrestamos
            // 
            tabGestionPrestamos.Controls.Add(groupBox5);
            tabGestionPrestamos.Controls.Add(groupBox4);
            tabGestionPrestamos.Controls.Add(groupBox3);
            tabGestionPrestamos.Location = new Point(4, 24);
            tabGestionPrestamos.Name = "tabGestionPrestamos";
            tabGestionPrestamos.Padding = new Padding(3);
            tabGestionPrestamos.RightToLeft = RightToLeft.No;
            tabGestionPrestamos.Size = new Size(1242, 493);
            tabGestionPrestamos.TabIndex = 2;
            tabGestionPrestamos.Text = "Gestionar prestamos";
            tabGestionPrestamos.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(chartPrestamos);
            groupBox5.Location = new Point(698, 13);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(527, 273);
            groupBox5.TabIndex = 2;
            groupBox5.TabStop = false;
            groupBox5.Text = "Estadisticas de prestamos";
            // 
            // chartPrestamos
            // 
            chartArea4.Name = "ChartArea1";
            chartPrestamos.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chartPrestamos.Legends.Add(legend4);
            chartPrestamos.Location = new Point(71, 22);
            chartPrestamos.Name = "chartPrestamos";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartPrestamos.Series.Add(series4);
            chartPrestamos.Size = new Size(378, 238);
            chartPrestamos.TabIndex = 0;
            chartPrestamos.Text = "chart1";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridViewPrestamos);
            groupBox4.Location = new Point(9, 295);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(647, 188);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Prestamos activos";
            // 
            // dataGridViewPrestamos
            // 
            dataGridViewPrestamos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPrestamos.Location = new Point(6, 22);
            dataGridViewPrestamos.Name = "dataGridViewPrestamos";
            dataGridViewPrestamos.Size = new Size(635, 160);
            dataGridViewPrestamos.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numericUpDownDias);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(btnDevolverPrestamo);
            groupBox3.Controls.Add(comboBoxLibros);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(btnPrestar);
            groupBox3.Controls.Add(comboBoxUsuarios);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(9, 6);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(647, 283);
            groupBox3.TabIndex = 0;
            groupBox3.TabStop = false;
            groupBox3.Text = "Gestionar prestamos";
            // 
            // numericUpDownDias
            // 
            numericUpDownDias.Location = new Point(19, 204);
            numericUpDownDias.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownDias.Name = "numericUpDownDias";
            numericUpDownDias.Size = new Size(120, 23);
            numericUpDownDias.TabIndex = 7;
            numericUpDownDias.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 179);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 6;
            label3.Text = "Numero de dias";
            // 
            // btnDevolverPrestamo
            // 
            btnDevolverPrestamo.Enabled = false;
            btnDevolverPrestamo.Location = new Point(505, 244);
            btnDevolverPrestamo.Name = "btnDevolverPrestamo";
            btnDevolverPrestamo.Size = new Size(75, 23);
            btnDevolverPrestamo.TabIndex = 5;
            btnDevolverPrestamo.Text = "Devolver";
            btnDevolverPrestamo.UseVisualStyleBackColor = true;
            // 
            // comboBoxLibros
            // 
            comboBoxLibros.FormattingEnabled = true;
            comboBoxLibros.Location = new Point(19, 131);
            comboBoxLibros.Name = "comboBoxLibros";
            comboBoxLibros.Size = new Size(575, 23);
            comboBoxLibros.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 100);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 3;
            label2.Text = "Libro";
            // 
            // btnPrestar
            // 
            btnPrestar.Location = new Point(415, 244);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(75, 23);
            btnPrestar.TabIndex = 2;
            btnPrestar.Text = "Prestar";
            btnPrestar.UseVisualStyleBackColor = true;
            // 
            // comboBoxUsuarios
            // 
            comboBoxUsuarios.FormattingEnabled = true;
            comboBoxUsuarios.Location = new Point(19, 57);
            comboBoxUsuarios.Name = "comboBoxUsuarios";
            comboBoxUsuarios.Size = new Size(575, 23);
            comboBoxUsuarios.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 29);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            // 
            // labelMainForm1
            // 
            labelMainForm1.AutoSize = true;
            labelMainForm1.Font = new Font("Tahoma", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMainForm1.Location = new Point(18, 9);
            labelMainForm1.Name = "labelMainForm1";
            labelMainForm1.Size = new Size(364, 33);
            labelMainForm1.TabIndex = 1;
            labelMainForm1.Text = "GESTION DE BIBLIOTECA";
            // 
            // labelMainForm2
            // 
            labelMainForm2.AutoSize = true;
            labelMainForm2.Font = new Font("Sitka Text", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelMainForm2.Location = new Point(18, 52);
            labelMainForm2.Name = "labelMainForm2";
            labelMainForm2.Size = new Size(874, 19);
            labelMainForm2.TabIndex = 2;
            labelMainForm2.Text = "Aplicación de escritorio para la gestión de una biblioteca que permite administrar libros, usuarios y préstamos mediante un CRUD completo.\r\n";
            // 
            // btnDocumentacion
            // 
            btnDocumentacion.Location = new Point(1115, 65);
            btnDocumentacion.Name = "btnDocumentacion";
            btnDocumentacion.Size = new Size(102, 23);
            btnDocumentacion.TabIndex = 3;
            btnDocumentacion.Text = "Documentación";
            btnDocumentacion.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1248, 603);
            Controls.Add(btnDocumentacion);
            Controls.Add(labelMainForm2);
            Controls.Add(labelMainForm1);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "Gestion de Biblioteca";
            tabControl1.ResumeLayout(false);
            tabAdminLibros.ResumeLayout(false);
            groupBoxTopUsuarios.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTopUsers).EndInit();
            groupBoxTopLibros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartTopLibros).EndInit();
            groupBoxLibros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewLibros).EndInit();
            tabAdminUsuarios.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartUsuariosResumen).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewUsuarios).EndInit();
            tabGestionPrestamos.ResumeLayout(false);
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartPrestamos).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPrestamos).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabAdminLibros;
        private TabPage tabAdminUsuarios;
        private GroupBox groupBoxLibros;
        private Button btnEliminarLibro;
        private Button btnEditarLibro;
        private Button btnAgregarLibro;
        private DataGridView dataGridViewLibros;
        private GroupBox groupBoxTopLibros;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopLibros;
        private GroupBox groupBoxTopUsuarios;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopUsers;
        private GroupBox groupBox1;
        private Button btnAgregarUsuario;
        private DataGridView dataGridViewUsuarios;
        private GroupBox groupBox2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartUsuariosResumen;
        private Button btnEliminarUsuario;
        private Button btnEditarUsuario;
        private TabPage tabGestionPrestamos;
        private GroupBox groupBox3;
        private ComboBox comboBoxUsuarios;
        private Label label1;
        private ComboBox comboBoxLibros;
        private Label label2;
        private Button btnPrestar;
        private Label label3;
        private Button btnDevolverPrestamo;
        private GroupBox groupBox5;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPrestamos;
        private GroupBox groupBox4;
        private DataGridView dataGridViewPrestamos;
        private NumericUpDown numericUpDownDias;
        private Label labelMainForm1;
        private Label labelMainForm2;
        private Button btnDocumentacion;
    }
}
