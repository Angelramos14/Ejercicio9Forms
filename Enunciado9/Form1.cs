using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enunciado9
{
    public partial class frmEnunciado9 : Form
    {
        public frmEnunciado9()
        {
            InitializeComponent();
        }

        private void frmEnunciado9_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double producto, dinero, respuesta;
            if (string.IsNullOrEmpty(txtCantidadDeDinero.Text))
            {
                lblError.Text = "Porfavor ingresa un valor";
            }
            else
            {
                dinero = double.Parse(txtCantidadDeDinero.Text);
                producto = double.Parse(txtCostoProducto.Text);
                if (dinero > 0)
                {
                    respuesta = dinero - producto;
                    txtRespuesta.Text = respuesta.ToString();
                    lblError.Text = string.Empty;
                }
                else
                {
                    lblError.Text = "No puedes ingresar numeros negativos";
                }
            }
            txtCantidadDeDinero.ReadOnly = true;
            txtCostoProducto.ReadOnly = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCantidadDeDinero.Clear();
            txtCostoProducto.Clear();
            txtCantidadDeDinero.ReadOnly = false;
            txtCostoProducto.ReadOnly = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblError_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
        }
    }
}
