using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // "--vertical": abre em pé, numa janela 9:16, para testar o modo totem
            // sem rodar o ecrã (é o que o TestarVertical.bat faz)
            if (args.Contains("--vertical"))
                Tela.SimularVertical = true;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
