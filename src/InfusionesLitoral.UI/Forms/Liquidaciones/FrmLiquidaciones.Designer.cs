namespace InfusionesLitoral.UI.Forms.Liquidaciones;

partial class FrmLiquidaciones
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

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
        btnConsultar = new Button();
        btnProcesar = new Button();
        splPrincipal = new SplitContainer();
        dgvLiquidaciones = new DataGridView();
        lblDetalle = new Label();
        dgvDetalle = new DataGridView();
        lblResumen = new Label();
        ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
        ((System.ComponentModel.ISupportInitialize)splPrincipal).BeginInit();
        splPrincipal.Panel1.SuspendLayout();
        splPrincipal.Panel2.SuspendLayout();
        splPrincipal.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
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
        // btnConsultar
        // 
        btnConsultar.Location = new Point(340, 13);
        btnConsultar.Name = "btnConsultar";
        btnConsultar.Size = new Size(110, 32);
        btnConsultar.TabIndex = 2;
        btnConsultar.Text = "Consultar";
        btnConsultar.UseVisualStyleBackColor = true;
        btnConsultar.Click += btnConsultar_Click;
        // 
        // btnProcesar
        // 
        btnProcesar.BackColor = Color.FromArgb(15, 118, 110);
        btnProcesar.FlatAppearance.BorderSize = 0;
        btnProcesar.FlatStyle = FlatStyle.Flat;
        btnProcesar.ForeColor = Color.White;
        btnProcesar.Location = new Point(460, 13);
        btnProcesar.Name = "btnProcesar";
        btnProcesar.Size = new Size(205, 32);
        btnProcesar.TabIndex = 3;
        btnProcesar.Text = "Procesar liquidación";
        btnProcesar.UseVisualStyleBackColor = false;
        btnProcesar.Click += btnProcesar_Click;
        // 
        // splPrincipal
        // 
        splPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        splPrincipal.Location = new Point(12, 60);
        splPrincipal.Name = "splPrincipal";
        splPrincipal.Orientation = Orientation.Horizontal;
        // 
        // splPrincipal.Panel1
        // 
        splPrincipal.Panel1.Controls.Add(dgvLiquidaciones);
        // 
        // splPrincipal.Panel2
        // 
        splPrincipal.Panel2.Controls.Add(dgvDetalle);
        splPrincipal.Panel2.Controls.Add(lblDetalle);
        splPrincipal.Size = new Size(916, 420);
        splPrincipal.SplitterDistance = 230;
        splPrincipal.TabIndex = 4;
        // 
        // dgvLiquidaciones
        // 
        dgvLiquidaciones.AllowUserToAddRows = false;
        dgvLiquidaciones.AllowUserToDeleteRows = false;
        dgvLiquidaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLiquidaciones.BackgroundColor = Color.White;
        dgvLiquidaciones.Dock = DockStyle.Fill;
        dgvLiquidaciones.MultiSelect = false;
        dgvLiquidaciones.Name = "dgvLiquidaciones";
        dgvLiquidaciones.ReadOnly = true;
        dgvLiquidaciones.RowHeadersVisible = false;
        dgvLiquidaciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLiquidaciones.TabIndex = 0;
        dgvLiquidaciones.SelectionChanged += dgvLiquidaciones_SelectionChanged;
        // 
        // lblDetalle
        // 
        lblDetalle.Dock = DockStyle.Top;
        lblDetalle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetalle.Name = "lblDetalle";
        lblDetalle.Padding = new Padding(0, 6, 0, 0);
        lblDetalle.Size = new Size(916, 32);
        lblDetalle.Text = "Detalle del recibo";
        // 
        // dgvDetalle
        // 
        dgvDetalle.AllowUserToAddRows = false;
        dgvDetalle.AllowUserToDeleteRows = false;
        dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDetalle.BackgroundColor = Color.White;
        dgvDetalle.Dock = DockStyle.Fill;
        dgvDetalle.MultiSelect = false;
        dgvDetalle.Name = "dgvDetalle";
        dgvDetalle.ReadOnly = true;
        dgvDetalle.RowHeadersVisible = false;
        dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDetalle.TabIndex = 1;
        // 
        // lblResumen
        // 
        lblResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblResumen.Location = new Point(12, 490);
        lblResumen.Name = "lblResumen";
        lblResumen.Size = new Size(916, 25);
        lblResumen.Text = "";
        // 
        // FrmLiquidaciones
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(940, 525);
        Controls.Add(lblAnio);
        Controls.Add(nudAnio);
        Controls.Add(lblMes);
        Controls.Add(cboMes);
        Controls.Add(btnConsultar);
        Controls.Add(btnProcesar);
        Controls.Add(splPrincipal);
        Controls.Add(lblResumen);
        MinimumSize = new Size(700, 400);
        Name = "FrmLiquidaciones";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Liquidaciones";
        Load += FrmLiquidaciones_Load;
        ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
        splPrincipal.Panel1.ResumeLayout(false);
        splPrincipal.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splPrincipal).EndInit();
        splPrincipal.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvLiquidaciones).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblAnio = null!;
    private NumericUpDown nudAnio = null!;
    private Label lblMes = null!;
    private ComboBox cboMes = null!;
    private Button btnConsultar = null!;
    private Button btnProcesar = null!;
    private SplitContainer splPrincipal = null!;
    private DataGridView dgvLiquidaciones = null!;
    private Label lblDetalle = null!;
    private DataGridView dgvDetalle = null!;
    private Label lblResumen = null!;
}
