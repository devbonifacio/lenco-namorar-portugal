using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnComecar_Click(object sender, EventArgs e)
        {
            FormIdioma telaIdioma = new FormIdioma();

            // Esconde a tela atual
            this.Hide();

            // Abre a nova tela e "pausa" aqui até ela fechar
            telaIdioma.ShowDialog();

            // Quando a tela de idioma fechar, o código continua daqui:
            this.Show();
        }
    }

}

