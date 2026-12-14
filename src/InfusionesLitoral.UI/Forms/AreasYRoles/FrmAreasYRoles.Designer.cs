namespace InfusionesLitoral.UI.Forms.AreasYRoles;

partial class FrmAreasYRoles
{
    private System.ComponentModel.IContainer components = null!;

    private GroupBox grpAreas = null!;
    private Panel pnlFormArea = null!;
    private Label lblNombreArea = null!;
    private TextBox txtNombreArea = null!;
    private CheckBox chkAreaActivo = null!;
    private Button btnNuevaArea = null!;
    private Button btnGuardarArea = null!;
    private Button btnBajaArea = null!;
    private DataGridView dgvAreas = null!;

    private GroupBox grpRoles = null!;
    private Panel pnlFormRol = null!;
    private Label lblAreaSeleccionadaTitulo = null!;
    private Label lblAreaSeleccionada = null!;
    private Label lblNombreRol = null!;
    private TextBox txtNombreRol = null!;
    private Label lblSueldoBase = null!;
    private NumericUpDown nudSueldoBase = null!;
    private CheckBox chkRolActivo = null!;
    private Button btnNuevoRol = null!;
    private Button btnGuardarRol = null!;
    private Button btnBajaRol = null!;
    private DataGridView dgvRoles = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpAreas = new GroupBox();
        pnlFormArea = new Panel();
        lblNombreArea = new Label();
        txtNombreArea = new TextBox();
        chkAreaActivo = new CheckBox();
        btnNuevaArea = new Button();
        btnGuardarArea = new Button();
        btnBajaArea = new Button();
        dgvAreas = new DataGridView();
        grpRoles = new GroupBox();
        pnlFormRol = new Panel();
        lblAreaSeleccionadaTitulo = new Label();
        lblAreaSeleccionada = new Label();
        lblNombreRol = new Label();
        txtNombreRol = new TextBox();
        lblSueldoBase = new Label();
        nudSueldoBase = new NumericUpDown();
        chkRolActivo = new CheckBox();
        btnNuevoRol = new Button();
        btnGuardarRol = new Button();
        btnBajaRol = new Button();
        dgvRoles = new DataGridView();

        grpAreas.SuspendLayout();
        pnlFormArea.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAreas).BeginInit();
        grpRoles.SuspendLayout();
        pnlFormRol.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudSueldoBase).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
        SuspendLayout();

        // 
        // grpAreas
        // 
        grpAreas.Controls.Add(dgvAreas);
        grpAreas.Controls.Add(pnlFormArea);
        grpAreas.Dock = DockStyle.Left;
        grpAreas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpAreas.Location = new Point(0, 0);
        grpAreas.Name = "grpAreas";
        grpAreas.Padding = new Padding(10);
        grpAreas.Size = new Size(420, 620);
        grpAreas.TabIndex = 0;
        grpAreas.TabStop = false;
        grpAreas.Text = "Áreas";

        // 
        // pnlFormArea
        // 
        pnlFormArea.Controls.Add(lblNombreArea);
        pnlFormArea.Controls.Add(txtNombreArea);
        pnlFormArea.Controls.Add(chkAreaActivo);
        pnlFormArea.Controls.Add(btnNuevaArea);
        pnlFormArea.Controls.Add(btnGuardarArea);
        pnlFormArea.Controls.Add(btnBajaArea);
        pnlFormArea.Dock = DockStyle.Top;
        pnlFormArea.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        pnlFormArea.Location = new Point(10, 24);
        pnlFormArea.Name = "pnlFormArea";
        pnlFormArea.Size = new Size(400, 128);
        pnlFormArea.TabIndex = 0;

        // 
        // lblNombreArea
        // 
        lblNombreArea.AutoSize = true;
        lblNombreArea.Location = new Point(6, 10);
        lblNombreArea.Name = "lblNombreArea";
        lblNombreArea.Size = new Size(55, 15);
        lblNombreArea.TabIndex = 0;
        lblNombreArea.Text = "Nombre:";

        // 
        // txtNombreArea
        // 
        txtNombreArea.Location = new Point(6, 30);
        txtNombreArea.MaxLength = 100;
        txtNombreArea.Name = "txtNombreArea";
        txtNombreArea.Size = new Size(280, 23);
        txtNombreArea.TabIndex = 1;

        // 
        // chkAreaActivo
        // 
        chkAreaActivo.AutoSize = true;
        chkAreaActivo.Checked = true;
        chkAreaActivo.CheckState = CheckState.Checked;
        chkAreaActivo.Location = new Point(304, 33);
        chkAreaActivo.Name = "chkAreaActivo";
        chkAreaActivo.Size = new Size(60, 19);
        chkAreaActivo.TabIndex = 2;
        chkAreaActivo.Text = "Activo";
        chkAreaActivo.UseVisualStyleBackColor = true;

        // 
        // btnNuevaArea
        // 
        btnNuevaArea.Location = new Point(6, 72);
        btnNuevaArea.Name = "btnNuevaArea";
        btnNuevaArea.Size = new Size(92, 32);
        btnNuevaArea.TabIndex = 3;
        btnNuevaArea.Text = "Limpiar";
        btnNuevaArea.UseVisualStyleBackColor = true;
        btnNuevaArea.Click += btnNuevaArea_Click;

        // 
        // btnGuardarArea
        // 
        btnGuardarArea.BackColor = Color.FromArgb(15, 118, 110);
        btnGuardarArea.FlatAppearance.BorderSize = 0;
        btnGuardarArea.FlatStyle = FlatStyle.Flat;
        btnGuardarArea.ForeColor = Color.White;
        btnGuardarArea.Location = new Point(106, 72);
        btnGuardarArea.Name = "btnGuardarArea";
        btnGuardarArea.Size = new Size(100, 32);
        btnGuardarArea.TabIndex = 4;
        btnGuardarArea.Text = "Crear";
        btnGuardarArea.UseVisualStyleBackColor = false;
        btnGuardarArea.Click += btnGuardarArea_Click;

        // 
        // btnBajaArea
        // 
        btnBajaArea.BackColor = Color.FromArgb(185, 28, 28);
        btnBajaArea.Enabled = false;
        btnBajaArea.FlatAppearance.BorderSize = 0;
        btnBajaArea.FlatStyle = FlatStyle.Flat;
        btnBajaArea.ForeColor = Color.White;
        btnBajaArea.Location = new Point(214, 72);
        btnBajaArea.Name = "btnBajaArea";
        btnBajaArea.Size = new Size(100, 32);
        btnBajaArea.TabIndex = 5;
        btnBajaArea.Text = "Dar de baja";
        btnBajaArea.UseVisualStyleBackColor = false;
        btnBajaArea.Click += btnBajaArea_Click;

        // 
        // dgvAreas
        // 
        dgvAreas.AllowUserToAddRows = false;
        dgvAreas.AllowUserToDeleteRows = false;
        dgvAreas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAreas.BackgroundColor = Color.White;
        dgvAreas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvAreas.Dock = DockStyle.Fill;
        dgvAreas.Location = new Point(10, 152);
        dgvAreas.MultiSelect = false;
        dgvAreas.Name = "dgvAreas";
        dgvAreas.ReadOnly = true;
        dgvAreas.RowHeadersVisible = false;
        dgvAreas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAreas.Size = new Size(400, 458);
        dgvAreas.TabIndex = 1;
        dgvAreas.CellClick += dgvAreas_CellClick;

        // 
        // grpRoles
        // 
        grpRoles.Controls.Add(dgvRoles);
        grpRoles.Controls.Add(pnlFormRol);
        grpRoles.Dock = DockStyle.Fill;
        grpRoles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpRoles.Location = new Point(420, 0);
        grpRoles.Name = "grpRoles";
        grpRoles.Padding = new Padding(10);
        grpRoles.Size = new Size(540, 620);
        grpRoles.TabIndex = 1;
        grpRoles.TabStop = false;
        grpRoles.Text = "Roles del Área seleccionada";

        // 
        // pnlFormRol
        // 
        pnlFormRol.Controls.Add(lblAreaSeleccionadaTitulo);
        pnlFormRol.Controls.Add(lblAreaSeleccionada);
        pnlFormRol.Controls.Add(lblNombreRol);
        pnlFormRol.Controls.Add(txtNombreRol);
        pnlFormRol.Controls.Add(lblSueldoBase);
        pnlFormRol.Controls.Add(nudSueldoBase);
        pnlFormRol.Controls.Add(chkRolActivo);
        pnlFormRol.Controls.Add(btnNuevoRol);
        pnlFormRol.Controls.Add(btnGuardarRol);
        pnlFormRol.Controls.Add(btnBajaRol);
        pnlFormRol.Dock = DockStyle.Top;
        pnlFormRol.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        pnlFormRol.Location = new Point(10, 24);
        pnlFormRol.Name = "pnlFormRol";
        pnlFormRol.Size = new Size(520, 150);
        pnlFormRol.TabIndex = 0;

        // 
        // lblAreaSeleccionadaTitulo
        // 
        lblAreaSeleccionadaTitulo.AutoSize = true;
        lblAreaSeleccionadaTitulo.Location = new Point(6, 10);
        lblAreaSeleccionadaTitulo.Name = "lblAreaSeleccionadaTitulo";
        lblAreaSeleccionadaTitulo.Size = new Size(36, 15);
        lblAreaSeleccionadaTitulo.TabIndex = 0;
        lblAreaSeleccionadaTitulo.Text = "Área:";

        // 
        // lblAreaSeleccionada
        // 
        lblAreaSeleccionada.AutoSize = true;
        lblAreaSeleccionada.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAreaSeleccionada.ForeColor = Color.FromArgb(15, 118, 110);
        lblAreaSeleccionada.Location = new Point(48, 9);
        lblAreaSeleccionada.Name = "lblAreaSeleccionada";
        lblAreaSeleccionada.Size = new Size(120, 17);
        lblAreaSeleccionada.TabIndex = 1;
        lblAreaSeleccionada.Text = "(Ninguna)";

        // 
        // lblNombreRol
        // 
        lblNombreRol.AutoSize = true;
        lblNombreRol.Location = new Point(6, 38);
        lblNombreRol.Name = "lblNombreRol";
        lblNombreRol.Size = new Size(55, 15);
        lblNombreRol.TabIndex = 2;
        lblNombreRol.Text = "Rol:";

        // 
        // txtNombreRol
        // 
        txtNombreRol.Location = new Point(6, 58);
        txtNombreRol.MaxLength = 100;
        txtNombreRol.Name = "txtNombreRol";
        txtNombreRol.Size = new Size(220, 23);
        txtNombreRol.TabIndex = 3;

        // 
        // lblSueldoBase
        // 
        lblSueldoBase.AutoSize = true;
        lblSueldoBase.Location = new Point(242, 38);
        lblSueldoBase.Name = "lblSueldoBase";
        lblSueldoBase.Size = new Size(76, 15);
        lblSueldoBase.TabIndex = 4;
        lblSueldoBase.Text = "Sueldo Base:";

        // 
        // nudSueldoBase
        // 
        nudSueldoBase.DecimalPlaces = 2;
        nudSueldoBase.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
        nudSueldoBase.Location = new Point(242, 58);
        nudSueldoBase.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
        nudSueldoBase.Name = "nudSueldoBase";
        nudSueldoBase.Size = new Size(140, 23);
        nudSueldoBase.TabIndex = 5;
        nudSueldoBase.ThousandsSeparator = true;

        // 
        // chkRolActivo
        // 
        chkRolActivo.AutoSize = true;
        chkRolActivo.Checked = true;
        chkRolActivo.CheckState = CheckState.Checked;
        chkRolActivo.Location = new Point(398, 61);
        chkRolActivo.Name = "chkRolActivo";
        chkRolActivo.Size = new Size(60, 19);
        chkRolActivo.TabIndex = 6;
        chkRolActivo.Text = "Activo";
        chkRolActivo.UseVisualStyleBackColor = true;

        // 
        // btnNuevoRol
        // 
        btnNuevoRol.Location = new Point(6, 100);
        btnNuevoRol.Name = "btnNuevoRol";
        btnNuevoRol.Size = new Size(92, 32);
        btnNuevoRol.TabIndex = 7;
        btnNuevoRol.Text = "Limpiar";
        btnNuevoRol.UseVisualStyleBackColor = true;
        btnNuevoRol.Click += btnNuevoRol_Click;

        // 
        // btnGuardarRol
        // 
        btnGuardarRol.BackColor = Color.FromArgb(15, 118, 110);
        btnGuardarRol.FlatAppearance.BorderSize = 0;
        btnGuardarRol.FlatStyle = FlatStyle.Flat;
        btnGuardarRol.ForeColor = Color.White;
        btnGuardarRol.Location = new Point(106, 100);
        btnGuardarRol.Name = "btnGuardarRol";
        btnGuardarRol.Size = new Size(100, 32);
        btnGuardarRol.TabIndex = 8;
        btnGuardarRol.Text = "Crear";
        btnGuardarRol.UseVisualStyleBackColor = false;
        btnGuardarRol.Click += btnGuardarRol_Click;

        // 
        // btnBajaRol
        // 
        btnBajaRol.BackColor = Color.FromArgb(185, 28, 28);
        btnBajaRol.Enabled = false;
        btnBajaRol.FlatAppearance.BorderSize = 0;
        btnBajaRol.FlatStyle = FlatStyle.Flat;
        btnBajaRol.ForeColor = Color.White;
        btnBajaRol.Location = new Point(214, 100);
        btnBajaRol.Name = "btnBajaRol";
        btnBajaRol.Size = new Size(100, 32);
        btnBajaRol.TabIndex = 9;
        btnBajaRol.Text = "Dar de baja";
        btnBajaRol.UseVisualStyleBackColor = false;
        btnBajaRol.Click += btnBajaRol_Click;

        // 
        // dgvRoles
        // 
        dgvRoles.AllowUserToAddRows = false;
        dgvRoles.AllowUserToDeleteRows = false;
        dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRoles.BackgroundColor = Color.White;
        dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRoles.Dock = DockStyle.Fill;
        dgvRoles.Location = new Point(10, 174);
        dgvRoles.MultiSelect = false;
        dgvRoles.Name = "dgvRoles";
        dgvRoles.ReadOnly = true;
        dgvRoles.RowHeadersVisible = false;
        dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRoles.Size = new Size(520, 436);
        dgvRoles.TabIndex = 1;
        dgvRoles.CellClick += dgvRoles_CellClick;

        // 
        // FrmAreasYRoles
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(960, 620);
        Controls.Add(grpRoles);
        Controls.Add(grpAreas);
        Name = "FrmAreasYRoles";
        Text = "Áreas y Roles";
        Load += FrmAreasYRoles_Load;

        grpAreas.ResumeLayout(false);
        pnlFormArea.ResumeLayout(false);
        pnlFormArea.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAreas).EndInit();
        grpRoles.ResumeLayout(false);
        pnlFormRol.ResumeLayout(false);
        pnlFormRol.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudSueldoBase).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
        ResumeLayout(false);
    }
}
