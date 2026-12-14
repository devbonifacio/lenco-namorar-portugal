using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Parte do FormAssistente ("partial class"): o MODO PRINTS.
    //
    // Serve para tirar fotografias (prints) de TODAS as abas em TODAS as línguas,
    // sem ninguém ter de clicar. Usado para mandar imagens ao professor e às clientes.
    //
    // Como usar: dar dois cliques no "TirarPrints.bat" (na pasta do projeto),
    // depois de Recompilar. O programa abre, faz tudo sozinho e fecha.
    // As imagens ficam na pasta "Prints", ao lado do programa (bin\Debug\Prints):
    //    Prints\01_portugues\01_idioma.png, 02_modelo.png, ...
    //
    // Os prints saem em Full HD na horizontal (1920 x 1080), mesmo que o ecrã do PC
    // tenha zoom ou seja mais pequeno (ver Tela.TamanhoPrints no Program.cs).
    //
    // Este modo só corre com o argumento "--prints": a aplicação normal não muda.
    // NÃO envia nada para o servidor CrisHome (o QR Code é provisório).
    public partial class FormAssistente
    {
        // Línguas pela ordem das pastas (código do Idioma.cs + nome da pasta)
        public static readonly string[,] LinguasPrints =
        {
            { "pt", "01_portugues" }, { "de", "02_alemao" },    { "fr", "03_frances" },
            { "it", "04_italiano" },  { "nl", "05_neerlandes" }, { "es", "06_espanhol" },
            { "en", "07_ingles" },    { "et", "08_estonio" },   { "hi", "09_hindi" }
        };

        // Lista de passos: cada um é uma ação ou um print.
        // O temporizador faz um passo de cada vez, com tempo para o ecrã se desenhar.
        private readonly List<Action> _passosPrints = new List<Action>();
        private Timer _timerPrints;

        // Ligado durante os prints: o GerarQrCode NÃO envia para o servidor
        // (senão ficavam 9 entregas falsas no CrisHome, uma por língua)
        private bool _modoPrints = false;

        // Prepara a sequência de prints para UMA língua (o Program.cs abre um assistente por língua)
        public void PrepararPrints(string codigo, string pasta)
        {
            Directory.CreateDirectory(pasta);
            _modoPrints = true;

            // Bandeira desta língua
            int bandeira = 0;
            for (int i = 0; i < _idiomas.Length; i++)
                if (_idiomas[i].Codigo == codigo) { bandeira = i; break; }

            // 1. Idioma: escolhe a bandeira (a app muda de língua) e volta à aba Idioma para a foto
            _passosPrints.Add(() => _botoesIdioma[bandeira].PerformClick());
            _passosPrints.Add(() => IrParaPasso(PASSO_IDIOMA));
            _passosPrints.Add(() => TirarPrint(pasta, "01_idioma.png"));

            // 2. Modelo (foto antes de escolher: lenços com o "risco") e escolhe o primeiro
            _passosPrints.Add(() => IrParaPasso(PASSO_MODELO));
            _passosPrints.Add(() => TirarPrint(pasta, "02_modelo.png"));
            _passosPrints.Add(() => CartaoModelo_Click(_cartoesModelo[0], EventArgs.Empty));

            // 3. Desenho (grafismo): foto antes de escolher e escolhe o primeiro
            _passosPrints.Add(() => TirarPrint(pasta, "03_desenho.png"));
            _passosPrints.Add(() => CartaoGrafismo_Click(_cartoesGrafismo[0], EventArgs.Empty));

            // 4. Frase (foto antes de escolher) e escolhe a primeira
            _passosPrints.Add(() => TirarPrint(pasta, "04_frase.png"));
            _passosPrints.Add(() => _botoesFrase[0].PerformClick());

            // 5. Assinatura: escreve "Maria" no teclado do ecrã
            _passosPrints.Add(() => CarregarTeclas(_teclado, "M", "A", "R", "I", "A"));
            _passosPrints.Add(() => TirarPrint(pasta, "05_assinatura.png"));
            _passosPrints.Add(() => _btnConcluir.PerformClick());

            // 6. Pré-visualização (com o botão OK a pulsar no lugar da seta)
            _passosPrints.Add(() => IrParaPasso(PASSO_PREVISUALIZACAO));
            _passosPrints.Add(() => TirarPrint(pasta, "06_previsualizacao.png"));

            // 7. Email: escreve um exemplo (NÃO envia nada)
            _passosPrints.Add(() => IrParaPasso(PASSO_EMAIL));
            _passosPrints.Add(() => CarregarTeclas(_tecladoEmail, "M", "A", "R", "I", "A", "@gmail.com"));
            _passosPrints.Add(() => TirarPrint(pasta, "07_email.png"));

            // 8. Exportar: o QR Code aparece sozinho (provisório, sem enviar nada)
            _passosPrints.Add(() => { _postal.Email = _tecladoEmail.Texto; IrParaPasso(PASSO_EXPORTAR); });
            _passosPrints.Add(() => TirarPrint(pasta, "08_exportar.png"));

            // 9. Ecrã final
            _passosPrints.Add(() => MostrarEcraFim());
            _passosPrints.Add(() => TirarPrint(pasta, "09_ecra_final.png"));

            // 10. Conheça a equipa
            _passosPrints.Add(() => MostrarEquipa());
            _passosPrints.Add(() => TirarPrint(pasta, "10_equipa.png"));

            // Fim desta língua
            _passosPrints.Add(() => { _timerFim.Stop(); PararPulso(); _timerPrints.Stop(); Close(); });

            _timerPrints = new Timer();
            _timerPrints.Interval = 900;   // tempo entre passos (o ecrã tem de acabar de se desenhar)
            _timerPrints.Tick += (s, e) =>
            {
                Action passo = _passosPrints[0];
                _passosPrints.RemoveAt(0);
                passo();
            };
            this.Shown += (s, e) =>
            {
                // Tamanho fixo dos prints (Tela.TamanhoPrints), mesmo que seja maior do que o ecrã
                Tela.ForcarTamanhoPrints(this);

                // Rato no canto: assim nenhum botão aparece "aceso" (efeito de passar por cima)
                Cursor.Position = new Point(this.Left, this.Top);
                _timerPrints.Start();
            };
        }

        // Carrega nas teclas do teclado do ecrã, como se fosse um dedo
        private void CarregarTeclas(TecladoVirtual teclado, params string[] teclas)
        {
            foreach (string tecla in teclas)
                foreach (Control controlo in teclado.Controls)
                {
                    Button botao = controlo as Button;
                    if (botao != null && string.Equals(botao.Tag as string, tecla, StringComparison.OrdinalIgnoreCase))
                    {
                        botao.PerformClick();
                        break;
                    }
                }
        }

        // Função do Windows que pede a uma janela para se desenhar numa imagem.
        // Ao contrário de fotografar o ECRÃ (CopyFromScreen), não depende do zoom
        // do Windows (125%, 150%...), que fazia alguns prints saírem cortados.
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool PrintWindow(IntPtr janela, IntPtr hdc, uint opcoes);
        private const uint PW_RENDERFULLCONTENT = 2;   // desenha tudo, incluindo o conteúdo dos controlos

        // Fotografa a janela inteira
        private void TirarPrint(string pasta, string nome)
        {
            this.Activate();
            this.Refresh();   // garante que tudo está desenhado

            using (Bitmap imagem = new Bitmap(this.Width, this.Height))
            {
                using (Graphics g = Graphics.FromImage(imagem))
                {
                    bool correu = false;
                    IntPtr hdc = g.GetHdc();
                    try
                    {
                        correu = PrintWindow(this.Handle, hdc, PW_RENDERFULLCONTENT);
                    }
                    catch (Exception)
                    {
                        correu = false;   // função não disponível neste sistema
                    }
                    finally
                    {
                        g.ReleaseHdc(hdc);
                    }

                    // Plano B (ex.: Linux/Mono, onde o PrintWindow não existe): fotografar o ecrã
                    if (!correu)
                        g.CopyFromScreen(this.Location, Point.Empty, this.Size);
                }
                imagem.Save(Path.Combine(pasta, nome), ImageFormat.Png);
            }
        }
    }
}
