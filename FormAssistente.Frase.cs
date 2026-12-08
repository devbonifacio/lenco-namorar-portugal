using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // TERCEIRA parte do FormAssistente ("partial class"): o passo da FRASE.
    // O visitante toca numa das frases prontas: a frase entra no lenço
    // (miniatura do canto) e o programa avança sozinho para a Assinatura.
    public partial class FormAssistente
    {
        // ------------------------------------------------------------
        //  FRASES DISPONÍVEIS
        //  São só CHAVES: o texto de cada frase está no Idioma.cs
        //  ("frase_1", "frase_2", ...), traduzido nos 9 idiomas.
        //
        //  ATENÇÃO: frases PROVISÓRIAS, para testar.
        //  Quando as clientes enviarem as frases verdadeiras:
        //    1. trocar os textos no Idioma.cs (nos 9 idiomas);
        //    2. se forem mais ou menos frases, acrescentar/tirar chaves aqui.
        // ------------------------------------------------------------
        private readonly string[] _chavesFrases = { "frase_1", "frase_2", "frase_3", "frase_4" };

        // Um botão grande por frase
        private Button[] _botoesFrase;

        // ============================================================
        //  CRIAR (chamado uma vez, em CriarPassosNovos)
        // ============================================================
        private void CriarPassoFrase()
        {
            // Esconde o formulário antigo (Para / De / Mensagem).
            // Os controlos continuam no Designer, só deixam de se ver.
            lblPara.Visible = false;
            txtPara.Visible = false;
            lblDe.Visible = false;
            txtDe.Visible = false;
            lblTexto.Visible = false;
            txtTexto.Visible = false;

            // Título do passo: usa o lblTexto antigo, com o aspeto dos outros títulos
            PrepararTitulo(lblTexto);
            lblTexto.Visible = true;

            _botoesFrase = new Button[_chavesFrases.Length];

            for (int i = 0; i < _chavesFrases.Length; i++)
            {
                Button botao = CriarBotaoGrande();
                botao.Tag = i;                                       // número da frase
                botao.Font = new Font(DesenhoLenco.FamiliaFrase(), 24F, FontStyle.Bold);   // letra manuscrita (como no lenço)
                botao.Click += BotaoFrase_Click;

                tabMensagem.Controls.Add(botao);
                _botoesFrase[i] = botao;
            }

            tabMensagem.Resize += (s, e) => PosicionarPassoFrase();
        }

        // ============================================================
        //  POSICIONAR: título + frases empilhadas, tudo centrado
        // ============================================================
        private void PosicionarPassoFrase()
        {
            if (_botoesFrase == null) return;

            // "true": deixa espaço para a miniatura do canto, dos dois lados
            Rectangle area = AreaUtil(tabMensagem, true);

            int altTitulo = AltTitulo();
            const int espaco = 18;

            // Botões altos (bons para o dedo), mas que caibam todos no ecrã
            int n = _botoesFrase.Length;
            int altBotao = (area.Height - altTitulo - n * espaco) / n;
            altBotao = Math.Max(60, Math.Min(110, altBotao));

            int largura = Math.Min(area.Width, 900);
            int x = area.X + (area.Width - largura) / 2;

            int altTotal = altTitulo + n * (altBotao + espaco);
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            PosicionarTitulo(lblTexto, tabMensagem, true, new Rectangle(x, y, largura, altTitulo));
            y += altTitulo + espaco;

            for (int i = 0; i < n; i++)
            {
                _botoesFrase[i].SetBounds(x, y, largura, altBotao);
                y += altBotao + espaco;
            }
        }

        // ============================================================
        //  TOCAR NUMA FRASE: guardar, atualizar o lenço e avançar
        // ============================================================
        private void BotaoFrase_Click(object sender, EventArgs e)
        {
            int indice = (int)((Button)sender).Tag;

            // Guarda no Postal o NÚMERO e o TEXTO da frase.
            // O número serve para traduzir a frase se o visitante voltar atrás e mudar o idioma.
            _postal.FraseIndice = indice;
            _postal.Frase = Idioma.T(_chavesFrases[indice]);

            MarcarFraseEscolhida();
            RedesenharLencos();   // a frase aparece logo na miniatura

            // Avança sozinho para a Assinatura
            IrParaPasso(PASSO_ASSINATURA);
        }

        // Pinta a frase escolhida a vermelho (útil se o visitante voltar atrás)
        private void MarcarFraseEscolhida()
        {
            for (int i = 0; i < _botoesFrase.Length; i++)
                MarcarBotao(_botoesFrase[i], i == _postal.FraseIndice);
        }

        // ============================================================
        //  TRADUÇÕES (chamado pelo AplicarIdiomaPassos)
        // ============================================================
        private void AplicarIdiomaFrase()
        {
            if (_botoesFrase == null) return;

            lblTexto.Text = Idioma.T("lbl_frase");

            for (int i = 0; i < _botoesFrase.Length; i++)
                _botoesFrase[i].Text = Idioma.T(_chavesFrases[i]);

            // Se já havia frase escolhida, passa-a para o novo idioma
            if (_postal.FraseIndice >= 0)
            {
                _postal.Frase = Idioma.T(_chavesFrases[_postal.FraseIndice]);
                RedesenharLencos();
            }

            MarcarFraseEscolhida();
        }
    }
}
