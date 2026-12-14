namespace InfusionesLitoral.UI.Forms.Asistencia;

partial class FrmAsistencia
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
        lblAnio = new Label();
        nudAnio = new NumericUpDown();
        lblMes = new Label();
        cboMes = new ComboBox();
        lblEmpleado = new Label();
        cboEmpleado = new ComboBox();
        btnBuscar = new Button();
        btnImportar = new Button();
        dgvAsistencia = new DataGridView();
        lblResumen = new Label();
        ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvAsistencia).BeginInit();
        SuspendLayout();
        // 
        // lblAnio
        // 
        lblAnio.AutoSize = true;
        lblAnio.Location = new Point(12, 18);
        lblAnio.Name = "lblAnio";
        lblAnio.Text = "Año:";
        // 
        // nudAnio
        // 
        nudAnio.Location = new Point(55, 15);
        nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
        nudAnio.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
        nudAnio.Name = "nudAnio";
        nudAnio.Size = new Size(80, 27);
        nudAnio.TabIndex = 0;
        nudAnio.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        // 
        // lblMes
        // 
        lblMes.AutoSize = true;
        lblMes.Location = new Point(150, 18);
        lblMes.Name = "lblMes";
        lblMes.Text = "Mes:";
        // 
        // cboMes
        // 
        cboMes.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMes.Location = new Point(195, 15);
        cboMes.Name = "cboMes";
        cboMes.Size = new Size(130, 28);
        cboMes.TabIndex = 1;
        // 
        // lblEmpleado
        // 
        lblEmpleado.AutoSize = true;
        lblEmpleado.Location = new Point(340, 18);
        lblEmpleado.Name = "lblEmpleado";
        lblEmpleado.Text = "Empleado:";
        // 
        // cboEmpleado
        // 
        cboEmpleado.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmpleado.Location = new Point(415, 15);
        cboEmpleado.Name = "cboEmpleado";
        cboEmpleado.Size = new Size(210, 28);
        cboEmpleado.TabIndex = 2;
        // 
        // btnBuscar
        // 
        btnBuscar.Location = new Point(640, 13);
        btnBuscar.Name = "btnBuscar";
        btnBuscar.Size = new Size(95, 32);
        btnBuscar.TabIndex = 3;
        btnBuscar.Text = "Buscar";
        btnBuscar.UseVisualStyleBackColor = true;
        btnBuscar.Click += btnBuscar_Click;
        // 
        // btnImportar
        // 
        btnImportar.BackColor = Color.FromArgb(15, 118, 110);
        btnImportar.FlatAppearance.BorderSize = 0;
        btnImportar.FlatStyle = FlatStyle.Flat;
        btnImportar.ForeColor = Color.White;
        btnImportar.Location = new Point(745, 13);
        btnImportar.Name = "btnImportar";
        btnImportar.Size = new Size(180, 32);
        btnImportar.TabIndex = 4;
        btnImportar.Text = "Importar desde Excel...";
        btnImportar.UseVisualStyleBackColor = false;
        btnImportar.Click += btnImportar_Click;
        // 
        // dgvAsistencia
        // 
        dgvAsistencia.AllowUserToAddRows = false;
        dgvAsistencia.AllowUserToDeleteRows = false;
        dgvAsistencia.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAsistencia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAsistencia.BackgroundColor = Color.White;
        dgvAsistencia.Location = new Point(12, 60);
        dgvAsistencia.MultiSelect = false;
        dgvAsistencia.Name = "dgvAsistencia";
        dgvAsistencia.ReadOnly = true;
        dgvAsistencia.RowHeadersVisible = false;
        dgvAsistencia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAsistencia.Size = new Size(916, 420);
        dgvAsistencia.TabIndex = 5;
        // 
        // lblResumen
        // 
        lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblResumen.Location = new Point(12, 490);
        lblResumen.Name = "lblResumen";
        lblResumen.Size = new Size(916, 25);
        lblResumen.Text = "";
        // 
        // FrmAsistencia
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(940, 525);
        Controls.Add(lblAnio);
        Controls.Add(nudAnio);
        Controls.Add(lblMes);
        Controls.Add(cboMes);
        Controls.Add(lblEmpleado);
        Controls.Add(cboEmpleado);
        Controls.Add(btnBuscar);
        Controls.Add(btnImportar);
        Controls.Add(dgvAsistencia);
        Controls.Add(lblResumen);
        MinimumSize = new Size(700, 400);
        Name = "FrmAsistencia";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Asistencia";
        Load += FrmAsistencia_Load;
        ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvAsistencia).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblAnio;
    private NumericUpDown nudAnio;
    private Label lblMes;
    private ComboBox cboMes;
    private Label lblEmpleado;
    private ComboBox cboEmpleado;
    private Button btnBuscar;
    private Button btnImportar;
    private DataGridView dgvAsistencia;
    private Label lblResumen;
}
