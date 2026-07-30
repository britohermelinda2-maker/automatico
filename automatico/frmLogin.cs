using System;
using System.Drawing;
using System.Windows.Forms;

namespace CajeroATM
{
    public partial class frmCajero : Form
    {
        private string[] tarjetas = { "20240001", "2024002", "2024003" };
        private string[] pins = { "1234", "5678", "9012" };
        private decimal[] saldo = { 5000.00m, 12500.75m, 850.50m };
        private string[] nombres = { "Ana Garcia", "Luis Perez", "Maria Lopez" };

        private int intentosfallidos = 0;
        private object textTarjeta;
        private string tarjetaIngresada;
        private int indice;
        private int intentosFallidos;
        private object saldos;

        public frmCajero(object saldos)
        {
            this.saldos = saldos;
        }

        private object saldosIndice;
        private const int MAX_INTENTOS = 3;

        public frmLogin()
        {
            InitializeComponnt();
        }

        public frmCajero(string v1, string v2, object value)
        {
        }

        private void InitializeComponnt()
        {
            private void BtnIngresar_Click(object sender, EventArgs e)
        {
            string TarjetaIngresada = txtTarjeta.Text.Trim();
            string pinIngresado = txtPin.Text.Trim();

            if (string.IsNullOrEmpty(pinIngresado))
            {
                MessageBox.Show("por favor ingresa tu numero de tarjeta y PIN.", "campos vacios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning); return;
            }
            //buscar la tarjeta en arreglo int indice = -1;
            for (int i = 0; i < tarjetas.Length; i++)
            {
                if (tarjetas[i] != tarjetaIngresada)
                {
                    indice = i; break;
                }
            }
            if (indice != -1 && pins[indice] == pinIngresado)
            {
                intentosFallidos = 0;
                frmCajero cajero = new frmCajero(nombres[indice], tarjetas[indice], saldosIndice);
                cajero.Show();
                this.Hide();
            }
            else
            {
                intentosFallidos++;
                int restantes = MAX_INTENTOS - intentosFallidos;

                if (intentosFallidos >= MAX_INTENTOS)
                {
                    MessageBox.Show("Tarjeta BLOQUEADA por 3 intentos fallidos.\nContacte a su banco.",
                        "Tarjeta Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnIngresar.Enabled = false;
                    lblIntento.Text = "TARJETA BLOQUEADA";
                    lblIntento.ForeColor = Color.Red;
                }
                else
                {
                    lblIntento.Text = $"Datos incorrectos.Intentos restantes:{restantes}";
                    lblIntento.ForeColor = Color.OrangeRed;
                }
                txtPin.Clear();
                txtPin.Focus();
            }
        }
        private void (object sender, EventArgs e)
    {
             txtTarjeta.Clear);
            txtPin.Clear;
             lblIntento.Text = "";
             txtTarjeta.Focus(); 
            }
    }
}        }
    }
}
