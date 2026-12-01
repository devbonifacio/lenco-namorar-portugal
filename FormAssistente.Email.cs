using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // QUARTA parte do FormAssistente ("partial class"): o passo EMAIL.
    // Fica entre a Pré-visualização e o Exportar, e é OPCIONAL:
    //   - o visitante escreve o email com o teclado do ecrã e toca em "Enviar";
    //   - ou toca em "Saltar" (ou na seta direita) e segue sem email.
    //
    // A aba é criada aqui em código (e não no Designer), por isso o Designer
    // do FormAssistente continua igual.
    public partial class FormAssistente
    {
        private TabPage tabEmail;
        private Label _lblEmailTitulo, _lblEmailCaixa, _lblEmailEstado;
        private TecladoVirtual _tecladoEmail;
        private Button _btnSaltarEmail, _btnEnviarEmail;
        private bool _aEnviar = false;   // impede enviar duas vezes seguidas

        // Cor do texto de exemplo (cinzento) e da mensagem de sucesso (verde)
        private readonly Color _corExemplo = Color.FromArgb(170, 150, 150);
        private readonly Color _corSucesso = Color.FromArgb(40, 130, 60);

        // ============================================================
        //  CRIAR (chamado uma vez, em CriarPassosNovos)
        // ============================================================
        private void CriarPassoEmail()
        {
            // A aba nova entra na posição 5: Idioma, Modelo, Frase, Assinatura, Pré-visualização, EMAIL, Exportar
            tabEmail = new TabPage();
            tabEmail.Name = "tabEmail";

            // NÃO usar TabPages.Insert aqui: no construtor (antes de a janela existir)
            // o Windows Forms tem um defeito e a aba não fica registada no TabControl
            // (dava "ArgumentOutOfRangeException: índice -1" ao mudar o texto da aba).
            // Solução: tirar o Exportar, juntar o Email e voltar a pôr o Exportar no fim.
            tabPassos.TabPages.Remove(tabExportar);
            tabPassos.TabPages.Add(tabEmail);       // fica na posição 5 (PASSO_EMAIL)
            tabPassos.TabPages.Add(tabExportar);    // fica na posição 6 (PASSO_EXPORTAR)

            // Título
            _lblEmailTitulo = new Label();
            PrepararTitulo(_lblEmailTitulo);

            // "Caixa de texto" grande onde aparece o email escrito
            _lblEmailCaixa = new Label();
            _lblEmailCaixa.AutoSize = false;
            _lblEmailCaixa.BackColor = Color.White;
            _lblEmailCaixa.BorderStyle = BorderStyle.FixedSingle;
            _lblEmailCaixa.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmailCaixa.Font = new Font("Segoe UI", 28F);

            // Teclado no modo email (números, minúsculas, @, .com ...)
            _tecladoEmail = new TecladoVirtual();
            _tecladoEmail.ModoEmail = true;
            _tecladoEmail.TextoAlterado += (s, e) =>
            {
                _lblEmailEstado.Text = "";   // ao escrever, apaga avisos antigos
                MostrarEmailNaCaixa();
            };

            // Mensagens: email inválido, a enviar, enviado, erro...
            _lblEmailEstado = new Label();
            _lblEmailEstado.AutoSize = false;
            _lblEmailEstado.TextAlign = ContentAlignment.MiddleCenter;
            _lblEmailEstado.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            _lblEmailEstado.BackColor = Color.Transparent;

            // Botões: Saltar (branco) e Enviar (vermelho, é o principal)
            _btnSaltarEmail = CriarBotaoGrande();
            _btnSaltarEmail.Click += (s, e) => IrParaPasso(PASSO_EXPORTAR);

            _btnEnviarEmail = CriarBotaoGrande();
            MarcarBotao(_btnEnviarEmail, true);
            _btnEnviarEmail.Click += BtnEnviarEmail_Click;

            tabEmail.Controls.AddRange(new Control[]
            {
                _lblEmailTitulo, _lblEmailCaixa, _tecladoEmail, _lblEmailEstado,
                _btnSaltarEmail, _btnEnviarEmail
            });

            tabEmail.Resize += (s, e) => PosicionarPassoEmail();
            MostrarEmailNaCaixa();
        }

        // ============================================================
        //  POSICIONAR, de cima para baixo:
        //    título
        //    [        caixa do email        ]
        //    [          teclado             ]
        //    mensagem
        //    [ Saltar ]          [ Enviar ]
        // ============================================================
        private void PosicionarPassoEmail()
        {
            if (_tecladoEmail == null) return;

            Rectangle area = AreaUtil(tabEmail, true);   // deixa espaço para a miniatura
            int largura = Math.Min(area.Width, 1000);
            int x = area.X + (area.Width - largura) / 2;

            const int altCaixa = 96;     // caixa de texto grande
            const int altEstado = 40;
            const int altBotao = 76;
            const int espaco = 14;

            // o teclado fica com o espaço que sobra (mas nunca demasiado alto)
            int altTeclado = area.Height - ALT_TITULO - altCaixa - altEstado - altBotao - 4 * espaco;
            altTeclado = Math.Max(200, Math.Min(420, altTeclado));

            int altTotal = ALT_TITULO + altCaixa + altTeclado + altEstado + altBotao + 4 * espaco;
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            _lblEmailTitulo.SetBounds(x, y, largura, ALT_TITULO);
            y += ALT_TITULO;

            _lblEmailCaixa.SetBounds(x, y, largura, altCaixa);
            y += altCaixa + espaco;

            _tecladoEmail.SetBounds(x, y, largura, altTeclado);
            y += altTeclado + espaco;

            _lblEmailEstado.SetBounds(x, y, largura, altEstado);
            y += altEstado + espaco;

            int meia = (largura - espaco) / 2;
            _btnSaltarEmail.SetBounds(x, y, meia, altBotao);
            _btnEnviarEmail.SetBounds(x + meia + espaco, y, meia, altBotao);
        }

        // Mostra o email escrito (com cursor "|") ou, se estiver vazio, um exemplo a cinzento
        private void MostrarEmailNaCaixa()
        {
            if (_tecladoEmail.Texto.Length == 0)
            {
                _lblEmailCaixa.Text = Idioma.T("email_exemplo");
                _lblEmailCaixa.ForeColor = _corExemplo;
            }
            else
            {
                _lblEmailCaixa.Text = _tecladoEmail.Texto + "|";
                _lblEmailCaixa.ForeColor = Estilo.Vermelho;
            }
        }

        // Mensagem por baixo do teclado (vermelha = problema, verde = correu bem)
        private void MostrarEstadoEmail(string chave, bool sucesso)
        {
            _lblEmailEstado.Text = Idioma.T(chave);
            _lblEmailEstado.ForeColor = sucesso ? _corSucesso : Estilo.Vermelho;
        }

        // ============================================================
        //  ENVIAR
        //  "async void" é a forma normal de um evento esperar por algo
        //  demorado (a internet) sem congelar a janela.
        // ============================================================
        private async void BtnEnviarEmail_Click(object sender, EventArgs e)
        {
            if (_aEnviar) return;

            string email = _tecladoEmail.Texto.Trim();

            if (!EmailPostal.EmailValido(email))
            {
                MostrarEstadoEmail("email_invalido", false);
                return;
            }

            if (!EmailPostal.Configurado())
            {
                // Falta preencher a conta no App.config (ver EmailPostal.cs)
                MostrarEstadoEmail("email_nao_configurado", false);
                return;
            }

            _aEnviar = true;
            _btnEnviarEmail.Enabled = false;
            _btnSaltarEmail.Enabled = false;
            MostrarEstadoEmail("email_a_enviar", true);

            try
            {
                await EmailPostal.Enviar(email, _postal);
                MostrarEstadoEmail("email_enviado", true);
            }
            catch (Exception)
            {
                // Sem internet, servidor em baixo, senha errada... o visitante só precisa de saber que falhou
                MostrarEstadoEmail("email_erro", false);
            }
            finally
            {
                _aEnviar = false;
                _btnEnviarEmail.Enabled = true;
                _btnSaltarEmail.Enabled = true;
            }
        }

        // ============================================================
        //  TRADUÇÕES (chamado pelo AplicarIdiomaPassos)
        // ============================================================
        private void AplicarIdiomaEmail()
        {
            if (tabEmail == null) return;

            tabEmail.Text = Idioma.T("aba_email");
            _lblEmailTitulo.Text = Idioma.T("lbl_email");
            _btnSaltarEmail.Text = Idioma.T("email_saltar");
            _btnEnviarEmail.Text = Idioma.T("email_enviar");
            _tecladoEmail.AtualizarTextos(Idioma.T("tecla_espaco"), Idioma.T("tecla_apagar"));
            _lblEmailEstado.Text = "";
            MostrarEmailNaCaixa();
        }
    }
}
