using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Fundo em VÍDEO (arquivo .mp4), tocando em loop e sem som.
    // Usa o MediaElement do WPF (já vem no Windows) dentro de um ElementHost.
    // Se o vídeo não existir ou não tocar, troca sozinho pelo fundo animado de imagens.
    public class FundoVideo : Panel
    {
        private System.Windows.Forms.Integration.ElementHost _host;
        private System.Windows.Controls.MediaElement _video;
        private FundoAnimado _planoB;
        private bool _usandoPlanoB = false;

        public FundoVideo(string caminhoVideo)
        {
            // As 4 faixas da borda de festões ficam POR CIMA do vídeo
            // (o vídeo é uma "janela" própria do Windows e cobriria um desenho feito no formulário)
            Controls.Add(new FaixaBorda(DockStyle.Top));
            Controls.Add(new FaixaBorda(DockStyle.Bottom));
            Controls.Add(new FaixaBorda(DockStyle.Left));
            Controls.Add(new FaixaBorda(DockStyle.Right));

            if (File.Exists(caminhoVideo))
            {
                TentarVideo(caminhoVideo);
            }
            else
            {
                UsarPlanoB();
            }
        }

        private void TentarVideo(string caminhoVideo)
        {
            try
            {
                _video = new System.Windows.Controls.MediaElement();
                _video.LoadedBehavior = System.Windows.Controls.MediaState.Manual;
                _video.UnloadedBehavior = System.Windows.Controls.MediaState.Manual;
                _video.Stretch = System.Windows.Media.Stretch.UniformToFill; // preenche sem esticar
                _video.IsMuted = true;                                       // feira é barulhenta
                _video.Source = new Uri(caminhoVideo, UriKind.Absolute);

                // Loop: quando acabar, volta pro começo e toca de novo
                _video.MediaEnded += (s, e) =>
                {
                    _video.Position = TimeSpan.Zero;
                    _video.Play();
                };

                // Se der qualquer problema com o vídeo, usa o plano B
                _video.MediaFailed += (s, e) => UsarPlanoB();

                _video.Loaded += (s, e) => _video.Play();

                _host = new System.Windows.Forms.Integration.ElementHost();
                _host.Dock = DockStyle.Fill;
                _host.Child = _video;

                Controls.Add(_host);
                _host.BringToFront(); // o "Fill" precisa ser o último a ocupar espaço
            }
            catch (Exception)
            {
                UsarPlanoB();
            }
        }

        // Plano B: o fundo animado de imagens (zoom + fade) que a gente já tinha feito
        private void UsarPlanoB()
        {
            if (_usandoPlanoB) return;
            _usandoPlanoB = true;

            if (_host != null)
            {
                Controls.Remove(_host);
                _host.Dispose();
                _host = null;
            }

            _planoB = new FundoAnimado();
            _planoB.Dock = DockStyle.Fill;
            _planoB.DesenharBordaProprio = false; // a borda já vem das faixas
            _planoB.Titulo = "Lenço dos Namorados";
            Controls.Add(_planoB);
            _planoB.BringToFront();
        }

        // Pausa o vídeo quando a tela está escondida (enquanto o assistente está aberto)
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (_video != null && !_usandoPlanoB)
            {
                try
                {
                    if (Visible) _video.Play();
                    else _video.Pause();
                }
                catch (Exception) { }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _video != null)
            {
                try
                {
                    _video.Stop();
                    _video.Close();
                }
                catch (Exception) { }
            }
            base.Dispose(disposing);
        }
    }

    // Uma faixa fina que desenha o pedaço da borda vermelha correspondente ao seu lado
    internal class FaixaBorda : Control
    {
        public FaixaBorda(DockStyle lado)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint
                   | ControlStyles.UserPaint
                   | ControlStyles.OptimizedDoubleBuffer
                   | ControlStyles.ResizeRedraw, true);

            Dock = lado;
            BackColor = Estilo.Linho;

            if (lado == DockStyle.Top || lado == DockStyle.Bottom) Height = 18;
            else Width = 18;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Parent == null) return;

            Graphics g = e.Graphics;
            g.Clear(Estilo.Linho);

            // Desenha a borda do "quadro inteiro" e desloca para mostrar só o pedaço desta faixa
            g.TranslateTransform(-Left, -Top);
            Estilo.DesenharBorda(g, new Rectangle(0, 0, Parent.ClientSize.Width, Parent.ClientSize.Height));
        }
    }
}
