namespace automatico
{
    partial class frmCajero
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            lblBienvenido = new Label();
            lblSaldo = new Label();
            lblTrajetaNum = new Label();
            lblSaldoTitulo = new Label();
            grpOperaciones = new GroupBox();
            btnConsultar = new Button();
            btnDepositar = new Button();
            btnRetirar = new Button();
            btnHistorial = new Button();
            btnSalir = new Button();
            button1 = new Button();
            IstHistorial = new ListBox();
            lblFecha = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 46);
            label1.Name = "label1";
            label1.Size = new Size(10, 15);
            label1.TabIndex = 0;
            label1.Text = " ";
            // 
            // lblBienvenido
            // 
            lblBienvenido.AutoSize = true;
            lblBienvenido.Location = new Point(81, -3);
            lblBienvenido.Name = "lblBienvenido";
            lblBienvenido.Size = new Size(74, 15);
            lblBienvenido.TabIndex = 1;
            lblBienvenido.Text = "BIENVENIDO";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(123, 61);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Size = new Size(40, 15);
            lblSaldo.TabIndex = 2;
            lblSaldo.Text = "Q 0.00";
            // 
            // lblTrajetaNum
            // 
            lblTrajetaNum.AutoSize = true;
            lblTrajetaNum.Location = new Point(98, 23);
            lblTrajetaNum.Name = "lblTrajetaNum";
            lblTrajetaNum.Size = new Size(65, 15);
            lblTrajetaNum.TabIndex = 3;
            lblTrajetaNum.Text = "Tarjeta:****";
            // 
            // lblSaldoTitulo
            // 
            lblSaldoTitulo.AutoSize = true;
            lblSaldoTitulo.Location = new Point(98, 46);
            lblSaldoTitulo.Name = "lblSaldoTitulo";
            lblSaldoTitulo.Size = new Size(114, 15);
            lblSaldoTitulo.TabIndex = 4;
            lblSaldoTitulo.Text = "SALDO DISPONIBLE ";
            lblSaldoTitulo.Click += this.lblSaldoTitulo_Click;
            // 
            // grpOperaciones
            // 
            grpOperaciones.Location = new Point(125, 79);
            grpOperaciones.Name = "grpOperaciones";
            grpOperaciones.Size = new Size(93, 20);
            grpOperaciones.TabIndex = 6;
            grpOperaciones.TabStop = false;
            grpOperaciones.Text = "Operacones ";
            grpOperaciones.Enter += this.grpOperaciones_Enter;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(113, 101);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 7;
            btnConsultar.Text = "CONSULTAR SALDO ";
            btnConsultar.UseVisualStyleBackColor = true;
            // 
            // btnDepositar
            // 
            btnDepositar.Location = new Point(113, 120);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(75, 23);
            btnDepositar.TabIndex = 8;
            btnDepositar.Text = "DEPOSITAR";
            btnDepositar.UseVisualStyleBackColor = true;
            // 
            // btnRetirar
            // 
            btnRetirar.Location = new Point(113, 149);
            btnRetirar.Name = "btnRetirar";
            btnRetirar.Size = new Size(75, 23);
            btnRetirar.TabIndex = 9;
            btnRetirar.Text = "RETIRAR";
            btnRetirar.UseVisualStyleBackColor = true;
            // 
            // btnHistorial
            // 
            btnHistorial.Location = new Point(113, 178);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(75, 23);
            btnHistorial.TabIndex = 10;
            btnHistorial.Text = "VER HISTORIAL";
            btnHistorial.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(113, 197);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "CERRAR SESION";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(288, 224);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 12;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // IstHistorial
            // 
            IstHistorial.FormattingEnabled = true;
            IstHistorial.Location = new Point(98, 224);
            IstHistorial.Name = "IstHistorial";
            IstHistorial.Size = new Size(120, 34);
            IstHistorial.TabIndex = 13;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(134, 266);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(73, 15);
            lblFecha.TabIndex = 14;
            lblFecha.Text = "(fecha/hora)";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            // 
            // frmCajero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblFecha);
            Controls.Add(IstHistorial);
            Controls.Add(button1);
            Controls.Add(btnSalir);
            Controls.Add(btnHistorial);
            Controls.Add(btnRetirar);
            Controls.Add(btnDepositar);
            Controls.Add(btnConsultar);
            Controls.Add(grpOperaciones);
            Controls.Add(lblSaldoTitulo);
            Controls.Add(lblTrajetaNum);
            Controls.Add(lblSaldo);
            Controls.Add(lblBienvenido);
            Controls.Add(label1);
            Name = "frmCajero";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblBienvenido;
        private Label lblSaldo;
        private Label lblTrajetaNum;
        private Label lblSaldoTitulo;
        private Label label6;
        private GroupBox grpOperaciones;
        private Button btnConsultar;
        private Button btnDepositar;
        private Button btnRetirar;
        private Button btnHistorial;
        private Button btnSalir;
        private Button button1;
        private ListBox IstHistorial;
        private Label lblFecha;
        private System.Windows.Forms.Timer timer1;
    }
}