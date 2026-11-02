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
            // Fecha o programa inteiro quando essa tela for fechada
            Application.Exit();
        }
    }
}
