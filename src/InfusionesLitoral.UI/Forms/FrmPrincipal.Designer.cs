namespace InfusionesLitoral.UI.Forms;

partial class FrmPrincipal
{
    private System.ComponentModel.IContainer components = null!;

    private Panel pnlMenu = null!;
    private Label lblMarca = null!;
    private Label lblSubtitulo = null!;
    private Button btnAreasYRoles = null!;
    private Button btnEmpleados = null!;
    private Button btnConceptos = null!;
    private Button btnAsistencia = null!;
    private Button btnLiquidaciones = null!;
    private Panel pnlHeader = null!;
    private Label lblTituloModulo = null!;
    private Panel pnlContenido = null!;
    private Label lblBienvenida = null!;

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
        pnlMenu = new Panel();
        lblMarca = new Label();
        lblSubtitulo = new Label();
        btnAreasYRoles = new Button();
        btnEmpleados = new Button();
        btnConceptos = new Button();
        btnAsistencia = new Button();
        btnLiquidaciones = new Button();
        pnlHeader = new Panel();
        lblTituloModulo = new Label();
        pnlContenido = new Panel();
        lblBienvenida = new Label();
        pnlMenu.SuspendLayout();
        pnlHeader.SuspendLayout();
        pnlContenido.SuspendLayout();
        SuspendLayout();

        // 
        // pnlMenu
        // 
        pnlMenu.BackColor = Color.FromArgb(30, 41, 59);
        pnlMenu.Controls.Add(lblMarca);
        pnlMenu.Controls.Add(lblSubtitulo);
        pnlMenu.Controls.Add(btnAreasYRoles);
        pnlMenu.Controls.Add(btnEmpleados);
        pnlMenu.Controls.Add(btnConceptos);
        pnlMenu.Controls.Add(btnAsistencia);
        pnlMenu.Controls.Add(btnLiquidaciones);
        pnlMenu.Dock = DockStyle.Left;
        pnlMenu.Location = new Point(0, 0);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new Size(230, 680);
        pnlMenu.TabIndex = 0;

        // 
        // lblMarca
        // 
        lblMarca.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblMarca.ForeColor = Color.White;
        lblMarca.Location = new Point(16, 18);
        lblMarca.Name = "lblMarca";
        lblMarca.Size = new Size(198, 48);
        lblMarca.TabIndex = 0;
        lblMarca.Text = "Infusiones del\nLitoral S.A.";

        // 
        // lblSubtitulo
        // 
        lblSubtitulo.Font = new Font("Segoe UI", 9F);
        lblSubtitulo.ForeColor = Color.FromArgb(148, 163, 184);
        lblSubtitulo.Location = new Point(16, 68);
        lblSubtitulo.Name = "lblSubtitulo";
        lblSubtitulo.Size = new Size(198, 22);
        lblSubtitulo.TabIndex = 1;
        lblSubtitulo.Text = "Liquidación de Sueldos";

        // 
        // btnAreasYRoles
        // 
        btnAreasYRoles.BackColor = Color.FromArgb(30, 41, 59);
        btnAreasYRoles.FlatAppearance.BorderSize = 0;
        btnAreasYRoles.FlatStyle = FlatStyle.Flat;
        btnAreasYRoles.Font = new Font("Segoe UI", 10F);
        btnAreasYRoles.ForeColor = Color.White;
        btnAreasYRoles.Location = new Point(0, 112);
        btnAreasYRoles.Name = "btnAreasYRoles";
        btnAreasYRoles.Padding = new Padding(18, 0, 0, 0);
        btnAreasYRoles.Size = new Size(230, 44);
        btnAreasYRoles.TabIndex = 2;
        btnAreasYRoles.Text = "Áreas y Roles";
        btnAreasYRoles.TextAlign = ContentAlignment.MiddleLeft;
        btnAreasYRoles.UseVisualStyleBackColor = false;
        btnAreasYRoles.Click += btnAreasYRoles_Click;

        // 
        // btnEmpleados
        // 
        btnEmpleados.BackColor = Color.FromArgb(30, 41, 59);
        btnEmpleados.FlatAppearance.BorderSize = 0;
        btnEmpleados.FlatStyle = FlatStyle.Flat;
        btnEmpleados.Font = new Font("Segoe UI", 10F);
        btnEmpleados.ForeColor = Color.White;
        btnEmpleados.Location = new Point(0, 158);
        btnEmpleados.Name = "btnEmpleados";
        btnEmpleados.Padding = new Padding(18, 0, 0, 0);
        btnEmpleados.Size = new Size(230, 44);
        btnEmpleados.TabIndex = 3;
        btnEmpleados.Text = "Empleados";
        btnEmpleados.TextAlign = ContentAlignment.MiddleLeft;
        btnEmpleados.UseVisualStyleBackColor = false;
        btnEmpleados.Click += btnEmpleados_Click;

        // 
        // btnConceptos
        // 
        btnConceptos.BackColor = Color.FromArgb(30, 41, 59);
        btnConceptos.FlatAppearance.BorderSize = 0;
        btnConceptos.FlatStyle = FlatStyle.Flat;
        btnConceptos.Font = new Font("Segoe UI", 10F);
        btnConceptos.ForeColor = Color.White;
        btnConceptos.Location = new Point(0, 204);
        btnConceptos.Name = "btnConceptos";
        btnConceptos.Padding = new Padding(18, 0, 0, 0);
        btnConceptos.Size = new Size(230, 44);
        btnConceptos.TabIndex = 4;
        btnConceptos.Text = "Conceptos y Feriados";
        btnConceptos.TextAlign = ContentAlignment.MiddleLeft;
        btnConceptos.UseVisualStyleBackColor = false;
        btnConceptos.Click += btnConceptos_Click;

        // 
        // btnAsistencia
        // 
        btnAsistencia.BackColor = Color.FromArgb(30, 41, 59);
        btnAsistencia.FlatAppearance.BorderSize = 0;
        btnAsistencia.FlatStyle = FlatStyle.Flat;
        btnAsistencia.Font = new Font("Segoe UI", 10F);
        btnAsistencia.ForeColor = Color.White;
        btnAsistencia.Location = new Point(0, 250);
        btnAsistencia.Name = "btnAsistencia";
        btnAsistencia.Padding = new Padding(18, 0, 0, 0);
        btnAsistencia.Size = new Size(230, 44);
        btnAsistencia.TabIndex = 5;
        btnAsistencia.Text = "Asistencia (Excel)";
        btnAsistencia.TextAlign = ContentAlignment.MiddleLeft;
        btnAsistencia.UseVisualStyleBackColor = false;
        btnAsistencia.Click += btnAsistencia_Click;

        // 
        // btnLiquidaciones
        // 
        btnLiquidaciones.BackColor = Color.FromArgb(30, 41, 59);
        btnLiquidaciones.FlatAppearance.BorderSize = 0;
        btnLiquidaciones.FlatStyle = FlatStyle.Flat;
        btnLiquidaciones.Font = new Font("Segoe UI", 10F);
        btnLiquidaciones.ForeColor = Color.White;
        btnLiquidaciones.Location = new Point(0, 296);
        btnLiquidaciones.Name = "btnLiquidaciones";
        btnLiquidaciones.Padding = new Padding(18, 0, 0, 0);
        btnLiquidaciones.Size = new Size(230, 44);
        btnLiquidaciones.TabIndex = 6;
        btnLiquidaciones.Text = "Liquidaciones";
        btnLiquidaciones.TextAlign = ContentAlignment.MiddleLeft;
        btnLiquidaciones.UseVisualStyleBackColor = false;
        btnLiquidaciones.Click += btnLiquidaciones_Click;

        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(lblTituloModulo);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(230, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(970, 56);
        pnlHeader.TabIndex = 1;

        // 
        // lblTituloModulo
        // 
        lblTituloModulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTituloModulo.ForeColor = Color.FromArgb(15, 23, 42);
        lblTituloModulo.Location = new Point(20, 12);
        lblTituloModulo.Name = "lblTituloModulo";
        lblTituloModulo.Size = new Size(600, 32);
        lblTituloModulo.TabIndex = 0;
        lblTituloModulo.Text = "Inicio";

        // 
        // pnlContenido
        // 
        pnlContenido.BackColor = Color.FromArgb(248, 250, 252);
        pnlContenido.Controls.Add(lblBienvenida);
        pnlContenido.Dock = DockStyle.Fill;
        pnlContenido.Location = new Point(230, 56);
        pnlContenido.Name = "pnlContenido";
        pnlContenido.Padding = new Padding(12);
        pnlContenido.Size = new Size(970, 624);
        pnlContenido.TabIndex = 2;

        // 
        // lblBienvenida
        // 
        lblBienvenida.AutoSize = true;
        lblBienvenida.Font = new Font("Segoe UI", 11F);
        lblBienvenida.ForeColor = Color.FromArgb(71, 85, 105);
        lblBienvenida.Location = new Point(24, 24);
        lblBienvenida.Name = "lblBienvenida";
        lblBienvenida.Size = new Size(460, 25);
        lblBienvenida.TabIndex = 0;
        lblBienvenida.Text = "Seleccioná un módulo del menú lateral para comenzar.";

        // 
        // FrmPrincipal
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 680);
        Controls.Add(pnlContenido);
        Controls.Add(pnlHeader);
        Controls.Add(pnlMenu);
        MinimumSize = new Size(1000, 600);
        Name = "FrmPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Infusiones del Litoral S.A. - Liquidación de Sueldos";
        pnlMenu.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlContenido.ResumeLayout(false);
        pnlContenido.PerformLayout();
        ResumeLayout(false);
    }
}
