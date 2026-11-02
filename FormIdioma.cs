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
    public partial class FormIdioma : Form
    {
        public FormIdioma()
        {
            InitializeComponent();
        }

        private void FormIdioma_FormClosed(object sender, FormClosedEventArgs e)
        {
            // vazio de propósito
        }

        private void FormIdioma_Load(object sender, EventArgs e)
        {

        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            // Fecha essa tela e o Form1 reaparece sozinho
            this.Close();
        }
    }
}
