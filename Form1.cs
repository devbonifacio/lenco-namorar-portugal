using System;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public partial class Form1 : Form
    {
        private FundoAnimado fundo;

        public Form1()
        {
            InitializeComponent();

            // Cria o fundo animado por código e coloca ele ATRÁS do botão Começar
            fundo = new FundoAnimado();
            fundo.Dock = DockStyle.Fill;   // ocupa a janela toda
            fundo.Titulo = "Bem-vindo ao\nLenço dos Namorados";
            this.Controls.Add(fundo);
            fundo.SendToBack();            // manda para trás de tudo
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnComecar_Click(object sender, EventArgs e)
        {
            FormAssistente assistente = new FormAssistente();

            // Esconde a tela atual
            this.Hide();

            // Abre o assistente (passos 2 a 6) e "pausa" aqui até ele fechar
            assistente.ShowDialog();

            // Quando o assistente fechar, o código continua daqui:
            this.Show();
        }
    }
}
