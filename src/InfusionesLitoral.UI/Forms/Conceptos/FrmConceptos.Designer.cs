namespace InfusionesLitoral.UI.Forms.Conceptos;

partial class FrmConceptos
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
        tabPrincipal = new TabControl();
        tabConceptos = new TabPage();
        dgvConceptos = new DataGridView();
        lblNombre = new Label();
        txtNombre = new TextBox();
        lblTipo = new Label();
        cboTipo = new ComboBox();
        lblTipoCalculo = new Label();
        cboTipoCalculo = new ComboBox();
        lblValor = new Label();
        nudValor = new NumericUpDown();
        chkActivo = new CheckBox();
        btnNuevoConcepto = new Button();
        btnGuardarConcepto = new Button();
        btnBajaConcepto = new Button();
        tabFeriados = new TabPage();
        dgvFeriados = new DataGridView();
        lblFecha = new Label();
        dtpFecha = new DateTimePicker();
        lblDescripcion = new Label();
        txtDescripcion = new TextBox();
        btnNuevoFeriado = new Button();
        btnGuardarFeriado = new Button();
        btnEliminarFeriado = new Button();
        tabPrincipal.SuspendLayout();
        tabConceptos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvConceptos).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudValor).BeginInit();
        tabFeriados.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFeriados).BeginInit();
        SuspendLayout();
        // 
        // tabPrincipal
        // 
        tabPrincipal.Controls.Add(tabConceptos);
        tabPrincipal.Controls.Add(tabFeriados);
        tabPrincipal.Dock = DockStyle.Fill;
        tabPrincipal.Location = new Point(0, 0);
        tabPrincipal.Name = "tabPrincipal";
        tabPrincipal.SelectedIndex = 0;
        tabPrincipal.Size = new Size(820, 520);
        tabPrincipal.TabIndex = 0;
        // 
        // tabConceptos
        // 
        tabConceptos.Controls.Add(dgvConceptos);
        tabConceptos.Controls.Add(lblNombre);
        tabConceptos.Controls.Add(txtNombre);
        tabConceptos.Controls.Add(lblTipo);
        tabConceptos.Controls.Add(cboTipo);
        tabConceptos.Controls.Add(lblTipoCalculo);
        tabConceptos.Controls.Add(cboTipoCalculo);
        tabConceptos.Controls.Add(lblValor);
        tabConceptos.Controls.Add(nudValor);
        tabConceptos.Controls.Add(chkActivo);
        tabConceptos.Controls.Add(btnNuevoConcepto);
        tabConceptos.Controls.Add(btnGuardarConcepto);
        tabConceptos.Controls.Add(btnBajaConcepto);
        tabConceptos.BackColor = Color.FromArgb(248, 250, 252);
        tabConceptos.Location = new Point(4, 29);
        tabConceptos.Name = "tabConceptos";
        tabConceptos.Padding = new Padding(3);
        tabConceptos.Size = new Size(812, 487);
        tabConceptos.TabIndex = 0;
        tabConceptos.Text = "Conceptos salariales";
        tabConceptos.UseVisualStyleBackColor = false;
        // 
        // dgvConceptos
        // 
        dgvConceptos.AllowUserToAddRows = false;
        dgvConceptos.AllowUserToDeleteRows = false;
        dgvConceptos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvConceptos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvConceptos.BackgroundColor = Color.White;
        dgvConceptos.Location = new Point(10, 10);
        dgvConceptos.MultiSelect = false;
        dgvConceptos.Name = "dgvConceptos";
        dgvConceptos.ReadOnly = true;
        dgvConceptos.RowHeadersVisible = false;
        dgvConceptos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvConceptos.Size = new Size(790, 290);
        dgvConceptos.TabIndex = 0;
        dgvConceptos.CellClick += dgvConceptos_CellClick;
        dgvConceptos.DataBindingComplete += dgvConceptos_DataBindingComplete;
        // 
        // lblNombre
        // 
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(10, 323);
        lblNombre.Name = "lblNombre";
        lblNombre.Text = "Nombre:";
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(110, 320);
        txtNombre.MaxLength = 100;
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(250, 27);
        txtNombre.TabIndex = 1;
        // 
        // lblTipo
        // 
        lblTipo.AutoSize = true;
        lblTipo.Location = new Point(10, 358);
        lblTipo.Name = "lblTipo";
        lblTipo.Text = "Tipo:";
        // 
        // cboTipo
        // 
        cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipo.Location = new Point(110, 355);
        cboTipo.Name = "cboTipo";
        cboTipo.Size = new Size(250, 28);
        cboTipo.TabIndex = 2;
        // 
        // lblTipoCalculo
        // 
        lblTipoCalculo.AutoSize = true;
        lblTipoCalculo.Location = new Point(10, 393);
        lblTipoCalculo.Name = "lblTipoCalculo";
        lblTipoCalculo.Text = "Cálculo:";
        // 
        // cboTipoCalculo
        // 
        cboTipoCalculo.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTipoCalculo.Location = new Point(110, 390);
        cboTipoCalculo.Name = "cboTipoCalculo";
        cboTipoCalculo.Size = new Size(250, 28);
        cboTipoCalculo.TabIndex = 3;
        // 
        // lblValor
        // 
        lblValor.AutoSize = true;
        lblValor.Location = new Point(400, 323);
        lblValor.Name = "lblValor";
        lblValor.Text = "Valor:";
        // 
        // nudValor
        // 
        nudValor.DecimalPlaces = 2;
        nudValor.Location = new Point(520, 320);
        nudValor.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        nudValor.Name = "nudValor";
        nudValor.Size = new Size(150, 27);
        nudValor.TabIndex = 4;
        nudValor.ThousandsSeparator = true;
        // 
        // chkActivo
        // 
        chkActivo.AutoSize = true;
        chkActivo.Checked = true;
        chkActivo.CheckState = CheckState.Checked;
        chkActivo.Location = new Point(520, 357);
        chkActivo.Name = "chkActivo";
        chkActivo.TabIndex = 5;
        chkActivo.Text = "Activo";
        chkActivo.UseVisualStyleBackColor = true;
        // 
        // btnNuevoConcepto
        // 
        btnNuevoConcepto.Location = new Point(10, 440);
        btnNuevoConcepto.Name = "btnNuevoConcepto";
        btnNuevoConcepto.Size = new Size(120, 32);
        btnNuevoConcepto.TabIndex = 6;
        btnNuevoConcepto.Text = "Limpiar";
        btnNuevoConcepto.UseVisualStyleBackColor = true;
        btnNuevoConcepto.Click += btnNuevoConcepto_Click;
        // 
        // btnGuardarConcepto
        // 
        btnGuardarConcepto.BackColor = Color.FromArgb(15, 118, 110);
        btnGuardarConcepto.FlatAppearance.BorderSize = 0;
        btnGuardarConcepto.FlatStyle = FlatStyle.Flat;
        btnGuardarConcepto.ForeColor = Color.White;
        btnGuardarConcepto.Location = new Point(140, 440);
        btnGuardarConcepto.Name = "btnGuardarConcepto";
        btnGuardarConcepto.Size = new Size(120, 32);
        btnGuardarConcepto.TabIndex = 7;
        btnGuardarConcepto.Text = "Crear";
        btnGuardarConcepto.UseVisualStyleBackColor = false;
        btnGuardarConcepto.Click += btnGuardarConcepto_Click;
        // 
        // btnBajaConcepto
        // 
        btnBajaConcepto.BackColor = Color.FromArgb(185, 28, 28);
        btnBajaConcepto.Enabled = false;
        btnBajaConcepto.FlatAppearance.BorderSize = 0;
        btnBajaConcepto.FlatStyle = FlatStyle.Flat;
        btnBajaConcepto.ForeColor = Color.White;
        btnBajaConcepto.Location = new Point(270, 440);
        btnBajaConcepto.Name = "btnBajaConcepto";
        btnBajaConcepto.Size = new Size(120, 32);
        btnBajaConcepto.TabIndex = 8;
        btnBajaConcepto.Text = "Dar de baja";
        btnBajaConcepto.UseVisualStyleBackColor = false;
        btnBajaConcepto.Click += btnBajaConcepto_Click;
        // 
        // tabFeriados
        // 
        tabFeriados.Controls.Add(dgvFeriados);
        tabFeriados.Controls.Add(lblFecha);
        tabFeriados.Controls.Add(dtpFecha);
        tabFeriados.Controls.Add(lblDescripcion);
        tabFeriados.Controls.Add(txtDescripcion);
        tabFeriados.Controls.Add(btnNuevoFeriado);
        tabFeriados.Controls.Add(btnGuardarFeriado);
        tabFeriados.Controls.Add(btnEliminarFeriado);
        tabFeriados.BackColor = Color.FromArgb(248, 250, 252);
        tabFeriados.Location = new Point(4, 29);
        tabFeriados.Name = "tabFeriados";
        tabFeriados.Padding = new Padding(3);
        tabFeriados.Size = new Size(812, 487);
        tabFeriados.TabIndex = 1;
        tabFeriados.Text = "Feriados";
        tabFeriados.UseVisualStyleBackColor = false;
        // 
        // dgvFeriados
        // 
        dgvFeriados.AllowUserToAddRows = false;
        dgvFeriados.AllowUserToDeleteRows = false;
        dgvFeriados.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvFeriados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvFeriados.BackgroundColor = Color.White;
        dgvFeriados.Location = new Point(10, 10);
        dgvFeriados.MultiSelect = false;
        dgvFeriados.Name = "dgvFeriados";
        dgvFeriados.ReadOnly = true;
        dgvFeriados.RowHeadersVisible = false;
        dgvFeriados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvFeriados.Size = new Size(790, 290);
        dgvFeriados.TabIndex = 0;
        dgvFeriados.CellClick += dgvFeriados_CellClick;
        dgvFeriados.DataBindingComplete += dgvFeriados_DataBindingComplete;
        // 
        // lblFecha
        // 
        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(10, 323);
        lblFecha.Name = "lblFecha";
        lblFecha.Text = "Fecha:";
        // 
        // dtpFecha
        // 
        dtpFecha.Format = DateTimePickerFormat.Short;
        dtpFecha.Location = new Point(110, 320);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(150, 27);
        dtpFecha.TabIndex = 1;
        // 
        // lblDescripcion
        // 
        lblDescripcion.AutoSize = true;
        lblDescripcion.Location = new Point(10, 358);
        lblDescripcion.Name = "lblDescripcion";
        lblDescripcion.Text = "Descripción:";
        // 
        // txtDescripcion
        // 
        txtDescripcion.Location = new Point(110, 355);
        txtDescripcion.MaxLength = 150;
        txtDescripcion.Name = "txtDescripcion";
        txtDescripcion.Size = new Size(400, 27);
        txtDescripcion.TabIndex = 2;
        // 
        // btnNuevoFeriado
        // 
        btnNuevoFeriado.Location = new Point(10, 405);
        btnNuevoFeriado.Name = "btnNuevoFeriado";
        btnNuevoFeriado.Size = new Size(120, 32);
        btnNuevoFeriado.TabIndex = 3;
        btnNuevoFeriado.Text = "Limpiar";
        btnNuevoFeriado.UseVisualStyleBackColor = true;
        btnNuevoFeriado.Click += btnNuevoFeriado_Click;
        // 
        // btnGuardarFeriado
        // 
        btnGuardarFeriado.BackColor = Color.FromArgb(15, 118, 110);
        btnGuardarFeriado.FlatAppearance.BorderSize = 0;
        btnGuardarFeriado.FlatStyle = FlatStyle.Flat;
        btnGuardarFeriado.ForeColor = Color.White;
        btnGuardarFeriado.Location = new Point(140, 405);
        btnGuardarFeriado.Name = "btnGuardarFeriado";
        btnGuardarFeriado.Size = new Size(120, 32);
        btnGuardarFeriado.TabIndex = 4;
        btnGuardarFeriado.Text = "Crear";
        btnGuardarFeriado.UseVisualStyleBackColor = false;
        btnGuardarFeriado.Click += btnGuardarFeriado_Click;
        // 
        // btnEliminarFeriado
        // 
        btnEliminarFeriado.BackColor = Color.FromArgb(185, 28, 28);
        btnEliminarFeriado.Enabled = false;
        btnEliminarFeriado.FlatAppearance.BorderSize = 0;
        btnEliminarFeriado.FlatStyle = FlatStyle.Flat;
        btnEliminarFeriado.ForeColor = Color.White;
        btnEliminarFeriado.Location = new Point(270, 405);
        btnEliminarFeriado.Name = "btnEliminarFeriado";
        btnEliminarFeriado.Size = new Size(120, 32);
        btnEliminarFeriado.TabIndex = 5;
        btnEliminarFeriado.Text = "Eliminar";
        btnEliminarFeriado.UseVisualStyleBackColor = false;
        btnEliminarFeriado.Click += btnEliminarFeriado_Click;
        // 
        // FrmConceptos
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        ClientSize = new Size(820, 520);
        Controls.Add(tabPrincipal);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FrmConceptos";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Conceptos salariales y feriados";
        Load += FrmConceptos_Load;
        tabPrincipal.ResumeLayout(false);
        tabConceptos.ResumeLayout(false);
        tabConceptos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvConceptos).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudValor).EndInit();
        tabFeriados.ResumeLayout(false);
        tabFeriados.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvFeriados).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TabControl tabPrincipal;
    private TabPage tabConceptos;
    private DataGridView dgvConceptos;
    private Label lblNombre;
    private TextBox txtNombre;
    private Label lblTipo;
    private ComboBox cboTipo;
    private Label lblTipoCalculo;
    private ComboBox cboTipoCalculo;
    private Label lblValor;
    private NumericUpDown nudValor;
    private CheckBox chkActivo;
    private Button btnNuevoConcepto;
    private Button btnGuardarConcepto;
    private Button btnBajaConcepto;
    private TabPage tabFeriados;
    private DataGridView dgvFeriados;
    private Label lblFecha;
    private DateTimePicker dtpFecha;
    private Label lblDescripcion;
    private TextBox txtDescripcion;
    private Button btnNuevoFeriado;
    private Button btnGuardarFeriado;
    private Button btnEliminarFeriado;
}
