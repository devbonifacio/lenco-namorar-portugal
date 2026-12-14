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

            // MODO PRINTS (TirarPrints.bat): fotografa todas as abas em todas as línguas
            // e guarda na pasta "Prints". Ver FormAssistente.Capturas.cs
            if (args.Contains("--prints"))
            {
                TirarPrints();
                return;
            }
            Application.Run(new Form1());
        }

        // Abre o assistente uma vez por língua; cada um tira os seus prints e fecha sozinho
        static void TirarPrints()
        {
            // EM PÉ (TirarPrints.bat, com --vertical): 1080 x 1920, como no totem da feira.
            // DEITADO (TirarPrintsHorizontal.bat): 1920 x 1080.
            // Cada um tem a sua pasta, para não se apagarem um ao outro.
            bool emPe = Tela.SimularVertical;
            string pastaPrints = System.IO.Path.Combine(Application.StartupPath, emPe ? "Prints" : "Prints_horizontal");
            Tela.TamanhoPrints = emPe ? new System.Drawing.Size(1080, 1920) : new System.Drawing.Size(1920, 1080);

            // Apaga os prints antigos (para não misturar com os novos)
            if (System.IO.Directory.Exists(pastaPrints))
                System.IO.Directory.Delete(pastaPrints, true);

            // Volta de AQUECIMENTO: com o zoom do Windows (ex.: 125%), a primeira janela
            // saía com o print cortado. Esta primeira volta só serve para o Windows
            // acertar o zoom; as imagens dela são apagadas logo a seguir.
            string pastaAquecimento = System.IO.Path.Combine(pastaPrints, "_aquecimento");
            Idioma.Atual = "pt";
            using (FormAssistente aquecimento = new FormAssistente())
            {
                aquecimento.PrepararPrints("pt", pastaAquecimento);
                aquecimento.ShowDialog();
            }
            System.IO.Directory.Delete(pastaAquecimento, true);

            for (int i = 0; i < FormAssistente.LinguasPrints.GetLength(0); i++)
            {
                string codigo = FormAssistente.LinguasPrints[i, 0];
                string pasta = System.IO.Path.Combine(pastaPrints, FormAssistente.LinguasPrints[i, 1]);

                Idioma.Atual = "pt";   // cada assistente começa em português, como um visitante novo
                using (FormAssistente assistente = new FormAssistente())
                {
                    assistente.PrepararPrints(codigo, pasta);
                    assistente.ShowDialog();
                }
            }

            MessageBox.Show("Prints guardados em:\n" + pastaPrints, "Lenço dos Namorados");
            System.Diagnostics.Process.Start("explorer.exe", pastaPrints);   // abre a pasta
        }
    }
}
