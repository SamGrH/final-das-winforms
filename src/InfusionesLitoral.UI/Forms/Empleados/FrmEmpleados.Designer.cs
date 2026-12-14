namespace InfusionesLitoral.UI.Forms.Empleados;

partial class FrmEmpleados
{
    private System.ComponentModel.IContainer components = null!;

    private GroupBox grpFormulario = null!;
    private Label lblLegajo = null!;
    private TextBox txtLegajo = null!;
    private Label lblDni = null!;
    private TextBox txtDni = null!;
    private Label lblNombre = null!;
    private TextBox txtNombre = null!;
    private Label lblApellido = null!;
    private TextBox txtApellido = null!;
    private Label lblFechaIngreso = null!;
    private DateTimePicker dtpFechaIngreso = null!;
    private Label lblArea = null!;
    private ComboBox cmbArea = null!;
    private Label lblRol = null!;
    private ComboBox cmbRol = null!;
    private Label lblSueldoBase = null!;
    private TextBox txtSueldoBase = null!;
    private CheckBox chkActivo = null!;
    private Button btnNuevo = null!;
    private Button btnGuardar = null!;
    private Button btnBaja = null!;
    private CheckBox chkSoloActivos = null!;
    private DataGridView dgvEmpleados = null!;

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
        grpFormulario = new GroupBox();
        lblLegajo = new Label();
        txtLegajo = new TextBox();
        lblDni = new Label();
        txtDni = new TextBox();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblApellido = new Label();
        txtApellido = new TextBox();
        lblFechaIngreso = new Label();
        dtpFechaIngreso = new DateTimePicker();
        lblArea = new Label();
        cmbArea = new ComboBox();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblSueldoBase = new Label();
        txtSueldoBase = new TextBox();
        chkActivo = new CheckBox();
        btnNuevo = new Button();
        btnGuardar = new Button();
        btnBaja = new Button();
        chkSoloActivos = new CheckBox();
        dgvEmpleados = new DataGridView();

        grpFormulario.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEmpleados).BeginInit();
        SuspendLayout();

        // 
        // grpFormulario
        // 
        grpFormulario.Controls.Add(lblLegajo);
        grpFormulario.Controls.Add(txtLegajo);
        grpFormulario.Controls.Add(lblDni);
        grpFormulario.Controls.Add(txtDni);
        grpFormulario.Controls.Add(lblNombre);
        grpFormulario.Controls.Add(txtNombre);
        grpFormulario.Controls.Add(lblApellido);
        grpFormulario.Controls.Add(txtApellido);
        grpFormulario.Controls.Add(lblFechaIngreso);
        grpFormulario.Controls.Add(dtpFechaIngreso);
        grpFormulario.Controls.Add(lblArea);
        grpFormulario.Controls.Add(cmbArea);
        grpFormulario.Controls.Add(lblRol);
        grpFormulario.Controls.Add(cmbRol);
        grpFormulario.Controls.Add(lblSueldoBase);
        grpFormulario.Controls.Add(txtSueldoBase);
        grpFormulario.Controls.Add(chkActivo);
        grpFormulario.Controls.Add(btnNuevo);
        grpFormulario.Controls.Add(btnGuardar);
        grpFormulario.Controls.Add(btnBaja);
        grpFormulario.Controls.Add(chkSoloActivos);
        grpFormulario.Dock = DockStyle.Top;
        grpFormulario.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        grpFormulario.Location = new Point(0, 0);
        grpFormulario.Name = "grpFormulario";
        grpFormulario.Padding = new Padding(10);
        grpFormulario.Size = new Size(960, 196);
        grpFormulario.TabIndex = 0;
        grpFormulario.TabStop = false;
        grpFormulario.Text = "Datos del Empleado";

        // 
        // lblLegajo
        // 
        lblLegajo.AutoSize = true;
        lblLegajo.Location = new Point(16, 26);
        lblLegajo.Name = "lblLegajo";
        lblLegajo.Size = new Size(46, 15);
        lblLegajo.TabIndex = 0;
        lblLegajo.Text = "Legajo:";

        // 
        // txtLegajo
        // 
        txtLegajo.Location = new Point(16, 46);
        txtLegajo.MaxLength = 20;
        txtLegajo.Name = "txtLegajo";
        txtLegajo.Size = new Size(140, 23);
        txtLegajo.TabIndex = 1;

        // 
        // lblDni
        // 
        lblDni.AutoSize = true;
        lblDni.Location = new Point(174, 26);
        lblDni.Name = "lblDni";
        lblDni.Size = new Size(30, 15);
        lblDni.TabIndex = 2;
        lblDni.Text = "DNI:";

        // 
        // txtDni
        // 
        txtDni.Location = new Point(174, 46);
        txtDni.MaxLength = 20;
        txtDni.Name = "txtDni";
        txtDni.Size = new Size(150, 23);
        txtDni.TabIndex = 3;

        // 
        // lblNombre
        // 
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(342, 26);
        lblNombre.Name = "lblNombre";
        lblNombre.Size = new Size(55, 15);
        lblNombre.TabIndex = 4;
        lblNombre.Text = "Nombre:";

        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(342, 46);
        txtNombre.MaxLength = 100;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(220, 23);
        txtNombre.TabIndex = 5;

        // 
        // lblApellido
        // 
        lblApellido.AutoSize = true;
        lblApellido.Location = new Point(580, 26);
        lblApellido.Name = "lblApellido";
        lblApellido.Size = new Size(55, 15);
        lblApellido.TabIndex = 6;
        lblApellido.Text = "Apellido:";

        // 
        // txtApellido
        // 
        txtApellido.Location = new Point(580, 46);
        txtApellido.MaxLength = 100;
        txtApellido.Name = "txtApellido";
        txtApellido.Size = new Size(220, 23);
        txtApellido.TabIndex = 7;

        // 
        // lblFechaIngreso
        // 
        lblFechaIngreso.AutoSize = true;
        lblFechaIngreso.Location = new Point(16, 84);
        lblFechaIngreso.Name = "lblFechaIngreso";
        lblFechaIngreso.Size = new Size(99, 15);
        lblFechaIngreso.TabIndex = 8;
        lblFechaIngreso.Text = "Fecha de Ingreso:";

        // 
        // dtpFechaIngreso
        // 
        dtpFechaIngreso.Format = DateTimePickerFormat.Short;
        dtpFechaIngreso.Location = new Point(16, 104);
        dtpFechaIngreso.Name = "dtpFechaIngreso";
        dtpFechaIngreso.Size = new Size(140, 23);
        dtpFechaIngreso.TabIndex = 9;

        // 
        // lblArea
        // 
        lblArea.AutoSize = true;
        lblArea.Location = new Point(174, 84);
        lblArea.Name = "lblArea";
        lblArea.Size = new Size(34, 15);
        lblArea.TabIndex = 10;
        lblArea.Text = "Área:";

        // 
        // cmbArea
        // 
        cmbArea.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbArea.FormattingEnabled = true;
        cmbArea.Location = new Point(174, 104);
        cmbArea.Name = "cmbArea";
        cmbArea.Size = new Size(220, 23);
        cmbArea.TabIndex = 11;
        cmbArea.SelectedIndexChanged += cmbArea_SelectedIndexChanged;

        // 
        // lblRol
        // 
        lblRol.AutoSize = true;
        lblRol.Location = new Point(412, 84);
        lblRol.Name = "lblRol";
        lblRol.Size = new Size(27, 15);
        lblRol.TabIndex = 12;
        lblRol.Text = "Rol:";

        // 
        // cmbRol
        // 
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.FormattingEnabled = true;
        cmbRol.Location = new Point(412, 104);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(220, 23);
        cmbRol.TabIndex = 13;
        cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;

        // 
        // lblSueldoBase
        // 
        lblSueldoBase.AutoSize = true;
        lblSueldoBase.Location = new Point(650, 84);
        lblSueldoBase.Name = "lblSueldoBase";
        lblSueldoBase.Size = new Size(76, 15);
        lblSueldoBase.TabIndex = 14;
        lblSueldoBase.Text = "Sueldo Base:";

        // 
        // txtSueldoBase
        // 
        txtSueldoBase.BackColor = Color.FromArgb(241, 245, 249);
        txtSueldoBase.Location = new Point(650, 104);
        txtSueldoBase.Name = "txtSueldoBase";
        txtSueldoBase.ReadOnly = true;
        txtSueldoBase.Size = new Size(150, 23);
        txtSueldoBase.TabIndex = 15;
        txtSueldoBase.TextAlign = HorizontalAlignment.Right;

        // 
        // chkActivo
        // 
        chkActivo.AutoSize = true;
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(820, 107);
        chkActivo.Name = "chkActivo";
        chkActivo.Size = new Size(60, 19);
        chkActivo.TabIndex = 16;
        chkActivo.Text = "Activo";
        chkActivo.UseVisualStyleBackColor = true;

        // 
        // btnNuevo
        // 
        btnNuevo.Location = new Point(16, 146);
        btnNuevo.Name = "btnNuevo";
        btnNuevo.Size = new Size(100, 32);
        btnNuevo.TabIndex = 17;
        btnNuevo.Text = "Limpiar";
        btnNuevo.UseVisualStyleBackColor = true;
        btnNuevo.Click += btnNuevo_Click;

        // 
        // btnGuardar
        // 
        btnGuardar.BackColor = Color.FromArgb(15, 118, 110);
        btnGuardar.FlatAppearance.BorderSize = 0;
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.ForeColor = Color.White;
        btnGuardar.Location = new Point(124, 146);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(110, 32);
        btnGuardar.TabIndex = 18;
        btnGuardar.Text = "Crear";
        btnGuardar.UseVisualStyleBackColor = false;
        btnGuardar.Click += btnGuardar_Click;

        // 
        // btnBaja
        // 
        btnBaja.BackColor = Color.FromArgb(185, 28, 28);
        btnBaja.Enabled = false;
        btnBaja.FlatAppearance.BorderSize = 0;
        btnBaja.FlatStyle = FlatStyle.Flat;
        btnBaja.ForeColor = Color.White;
        btnBaja.Location = new Point(242, 146);
        btnBaja.Name = "btnBaja";
        btnBaja.Size = new Size(110, 32);
        btnBaja.TabIndex = 19;
        btnBaja.Text = "Dar de baja";
        btnBaja.UseVisualStyleBackColor = false;
        btnBaja.Click += btnBaja_Click;

        // 
        // chkSoloActivos
        // 
        chkSoloActivos.AutoSize = true;
        chkSoloActivos.Checked = true;
        chkSoloActivos.CheckState = CheckState.Checked;
        chkSoloActivos.Location = new Point(650, 153);
        chkSoloActivos.Name = "chkSoloActivos";
        chkSoloActivos.Size = new Size(136, 19);
        chkSoloActivos.TabIndex = 20;
        chkSoloActivos.Text = "Mostrar solo activos";
        chkSoloActivos.UseVisualStyleBackColor = true;
        chkSoloActivos.CheckedChanged += chkSoloActivos_CheckedChanged;

        // 
        // dgvEmpleados
        // 
        dgvEmpleados.AllowUserToAddRows = false;
        dgvEmpleados.AllowUserToDeleteRows = false;
        dgvEmpleados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEmpleados.BackgroundColor = Color.White;
        dgvEmpleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvEmpleados.Dock = DockStyle.Fill;
        dgvEmpleados.Location = new Point(0, 196);
        dgvEmpleados.MultiSelect = false;
        dgvEmpleados.Name = "dgvEmpleados";
        dgvEmpleados.ReadOnly = true;
        dgvEmpleados.RowHeadersVisible = false;
        dgvEmpleados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEmpleados.Size = new Size(960, 424);
        dgvEmpleados.TabIndex = 1;
        dgvEmpleados.CellClick += dgvEmpleados_CellClick;

        // 
        // FrmEmpleados
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(960, 620);
        Controls.Add(dgvEmpleados);
        Controls.Add(grpFormulario);
        Name = "FrmEmpleados";
        Text = "Empleados";
        Load += FrmEmpleados_Load;

        grpFormulario.ResumeLayout(false);
        grpFormulario.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEmpleados).EndInit();
        ResumeLayout(false);
    }
}
