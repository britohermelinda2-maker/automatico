using static System.Net.Mime.MediaTypeNames;

namespace automatico
{
    partial class frmLogin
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
            object value = base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lblTitulo = new Label();
            label2 = new Label();
            lblPin = new Label();
            lblintento = new Label();
            txtTarjeta = new TextBox();
            txtPin = new TextBox();
            btnIngresar = new Button();
            btnLimpiar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(32, -2);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(129, 15);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CAJERO AUTOMATICO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(86, 13);
            label2.Name = "label2";
            label2.Size = new Size(105, 15);
            label2.TabIndex = 1;
            label2.Text = "Numero de Tarjeta";
            // 
            // lblPin
            // 
            lblPin.AutoSize = true;
            lblPin.Location = new Point(123, 60);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(63, 15);
            lblPin.TabIndex = 2;
            lblPin.Text = "PIN/Clave:";
            // 
            // lblintento
            // 
            lblintento.AutoSize = true;
            lblintento.Location = new Point(148, 166);
            lblintento.Name = "lblintento";
            lblintento.Size = new Size(38, 15);
            lblintento.TabIndex = 3;
            lblintento.Text = "label4";
            // 
            // txtTarjeta
            // 
            txtTarjeta.Location = new Point(86, 34);
            txtTarjeta.Name = "txtTarjeta";
            txtTarjeta.Size = new Size(100, 23);
            txtTarjeta.TabIndex = 5;
            // 
            // txtPin
            // 
            txtPin.Location = new Point(86, 82);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(100, 23);
            txtPin.TabIndex = 6;
            txtPin.Text = "passwordChar=*";
            txtPin.TextChanged += this.txtPin_TextChanged;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(111, 111);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(75, 23);
            btnIngresar.TabIndex = 7;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(123, 140);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(123, 195);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 111);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnLimpiar);
            Controls.Add(btnIngresar);
            Controls.Add(txtPin);
            object value = Controls.Add(txtTarjeta);
            Controls.Add(lblintento);
            Controls.Add(lblPin);
            Controls.value(label2);
            object value1 = Controls.Add(lblTitulo);
            Name = "frmLogin";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void ResumeLayout(bool v)
        {
            throw new NotImplementedException();
        }

        private void PerformLayout()
        {
            throw new NotImplementedException();
        }

        private void SuspendLayout()
        {
            throw new NotImplementedException();
        }

        #endregion

        private Label lblTitulo;
        private Label label2;
        private Label lblPin;
        private Label lblintento;
        private TextBox txtTarjeta;
        private TextBox txtPin;
        private Button btnIngresar;
        private Button btnLimpiar;
        private PictureBox pictureBox1;

        public SizeF AutoScaleDimensions { get; private set; }
        public AutoScaleMode AutoScaleMode { get; private set; }
        public Size ClientSize { get; private set; }
        public object Controls { get; private set; }
        public string Name { get; private set; }
    }
}
