
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public class FundoVideo : Panel
    {
        private System.Windows.Forms.Integration.ElementHost _host;
        private System.Windows.Controls.MediaElement _video;
        private FundoAnimado _planoB;
        private bool _usandoPlanoB = false;

        public event EventHandler ToqueNoFundo;

        public FundoVideo(string caminhoVideo)
        {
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

            Click += (s, e) => ToqueNoFundo?.Invoke(this, EventArgs.Empty);
        }

        private void TentarVideo(string caminhoVideo)
        {
            try
            {
                _video = new System.Windows.Controls.MediaElement();

                _video.LoadedBehavior =
                    System.Windows.Controls.MediaState.Manual;

                _video.UnloadedBehavior =
                    System.Windows.Controls.MediaState.Manual;

                _video.Stretch =
                    System.Windows.Media.Stretch.UniformToFill;

                _video.IsMuted = true;
                _video.Source = new Uri(caminhoVideo, UriKind.Absolute);

                _video.MediaEnded += (s, e) =>
                {
                    _video.Position = TimeSpan.Zero;
                    _video.Play();
                };

                _video.MediaFailed += (s, e) => UsarPlanoB();

                _video.Loaded += (s, e) => _video.Play();

                _host = new System.Windows.Forms.Integration.ElementHost();
                _host.Dock = DockStyle.Fill;
                _host.Child = _video;

                // Encaminhar o clique do vídeo para o formulário
                _host.Click += (s, e) =>
                {
                    ToqueNoFundo?.Invoke(this, EventArgs.Empty);
                };

                _host.Child.MouseDown += (s, e) =>
                {
                    ToqueNoFundo?.Invoke(this, EventArgs.Empty);
                };

                Controls.Add(_host);
                _host.BringToFront();
            }
            catch (Exception)
            {
                UsarPlanoB();
            }
        }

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
            _planoB.DesenharBordaProprio = false;
            _planoB.Titulo = "Lenço dos Namorados";

            _planoB.Click += (s, e) =>
            {
                ToqueNoFundo?.Invoke(this, EventArgs.Empty);
            };

            Controls.Add(_planoB);
            _planoB.BringToFront();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (_video != null && !_usandoPlanoB)
            {
                try
                {
                    if (Visible)
                        _video.Play();
                    else
                        _video.Pause();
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

    internal class FaixaBorda : Control
    {
        public FaixaBorda(DockStyle lado)
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw, true);

            Dock = lado;
            BackColor = Estilo.Linho;

            if (lado == DockStyle.Top || lado == DockStyle.Bottom)
                Height = 18;
            else
                Width = 18;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Parent == null) return;

            Graphics g = e.Graphics;
            g.Clear(Estilo.Linho);

            g.TranslateTransform(-Left, -Top);

            Estilo.DesenharBorda(
                g,
                new Rectangle(
                    0, 0,
                    Parent.ClientSize.Width,
                    Parent.ClientSize.Height
                )
            );
        }
    }
}
