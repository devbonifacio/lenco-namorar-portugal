using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // TERCEIRA parte do FormAssistente ("partial class"): o passo da FRASE.
    // O visitante toca numa das frases prontas (com o autor por baixo, à direita): só a frase entra no lenço
    // (miniatura do canto) e o programa avança sozinho para a Assinatura.
    public partial class FormAssistente
    {
        // ------------------------------------------------------------
        //  FRASES DISPONÍVEIS
        //  Estão nos ficheiros Idiomas\pt.txt, en.txt, ... (lista das clientes):
        //      frase_1 = Amor é um fogo que arde sem se ver.
        //      autor_1 = Luís de Camões
        //      pais_1  = Portugal
        //  Entram TODAS as frases que estiverem no ficheiro (sem # à frente),
        //  por ordem do número. Cabem bem 8 no ecrã.
        // ------------------------------------------------------------
        private const int MAX_FRASES = 20;
        private string[] _chavesFrases;   // "frase_1", "frase_3", ... (só as que existem)

        // Um botão grande por frase
        private Button[] _botoesFrase;

        // Letras dos botões: a frase (manuscrita) e o autor (pequeno, por baixo).
        // O tamanho é calculado no PosicionarPassoFrase: o MESMO para todas as frases.
        private Font _letraFraseBotao;
        private Font _letraAutorBotao;

        // As chaves das frases que existem nos ficheiros de texto
        private static string[] ChavesDasFrases()
        {
            var chaves = new System.Collections.Generic.List<string>();
            for (int i = 1; i <= MAX_FRASES; i++)
                if (Idioma.Existe("frase_" + i)) chaves.Add("frase_" + i);
            return chaves.ToArray();
        }

        // "frase_3" -> "autor_3"  /  "pais_3"
        private static string ChaveIrma(string chaveFrase, string prefixo)
        {
            return prefixo + chaveFrase.Substring("frase_".Length);
        }

        // Autor da frase (vazio se o ficheiro não tiver)
        private static string AutorDaFrase(string chaveFrase)
        {
            string chave = ChaveIrma(chaveFrase, "autor_");
            return Idioma.Existe(chave) ? Idioma.T(chave) : "";
        }

        // O que aparece por baixo da frase no BOTÃO: "Luís de Camões · Portugal"
        private static string AutorEPais(string chaveFrase)
        {
            string autor = AutorDaFrase(chaveFrase);
            string chavePais = ChaveIrma(chaveFrase, "pais_");
            string pais = Idioma.Existe(chavePais) ? Idioma.T(chavePais) : "";
            if (autor.Length > 0 && pais.Length > 0) return autor + "  ·  " + pais;
            return autor + pais;
        }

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

            _chavesFrases = ChavesDasFrases();
            _botoesFrase = new Button[_chavesFrases.Length];

            for (int i = 0; i < _chavesFrases.Length; i++)
            {
                Button botao = CriarBotaoGrande();
                botao.Tag = i;                                       // número da frase
                botao.Text = "";                                     // o texto é desenhado à mão (frase + autor)
                botao.Paint += DesenharTextoBotaoFrase;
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
            int n = Math.Max(1, _botoesFrase.Length);
            int espaco = n > 6 ? 12 : 18;

            // Botões altos (bons para o dedo), mas que caibam todos no ecrã.
            // Cada botão tem 2 partes: a frase (em cima) e o autor (em baixo).
            int altBotao = (area.Height - altTitulo - n * espaco) / n;
            altBotao = Math.Max(60, Math.Min(EmPe() ? 175 : 130, altBotao));

            int largura = Math.Min(area.Width, EmPe() ? 960 : 1100);
            int x = area.X + (area.Width - largura) / 2;

            int altTotal = altTitulo + n * (altBotao + espaco);
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            PosicionarTitulo(lblTexto, tabMensagem, true, new Rectangle(x, y, largura, altTitulo));
            y += altTitulo + espaco;

            for (int i = 0; i < _botoesFrase.Length; i++)
            {
                _botoesFrase[i].SetBounds(x, y, largura, altBotao);
                y += altBotao + espaco;
            }

            CalcularLetrasBotoesFrase(largura, altBotao);
        }

        // ============================================================
        //  BOTÃO DA FRASE: a frase em cima e, por baixo, o autor e o país
        //
        //      ┌─────────────────────────────────────────┐
        //      │    Amor é um fogo que arde sem se ver.  │  <- letra manuscrita
        //      │                Luís de Camões · Portugal │  <- pequeno, azul, à direita
        //      └─────────────────────────────────────────┘
        // ============================================================
        private const TextFormatFlags FORMATO_FRASE =
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.WordBreak | TextFormatFlags.NoPadding;

        // Divide o botão nas 2 partes
        private static void PartesBotaoFrase(Size botao, out Rectangle zonaFrase, out Rectangle zonaAutor)
        {
            Rectangle r = new Rectangle(18, 6, Math.Max(10, botao.Width - 36), Math.Max(10, botao.Height - 12));
            int altAutor = Math.Max(18, (int)(r.Height * 0.28));
            zonaFrase = new Rectangle(r.X, r.Y, r.Width, r.Height - altAutor);
            zonaAutor = new Rectangle(r.X, zonaFrase.Bottom, r.Width, altAutor);
        }

        // Procura a MAIOR letra em que TODAS as frases cabem (no máximo 2 linhas cada)
        private void CalcularLetrasBotoesFrase(int largura, int altura)
        {
            Rectangle zonaFrase, zonaAutor;
            PartesBotaoFrase(new Size(largura, altura), out zonaFrase, out zonaAutor);

            float tamanho = EmPe() ? 34F : 26F;
            for (; tamanho > 9F; tamanho -= 1F)
            {
                bool cabemTodas = true;
                using (Font f = new Font(DesenhoLenco.FamiliaFrase(), tamanho, FontStyle.Bold))
                {
                    int duasLinhas = (int)(f.GetHeight() * 2.1f);
                    foreach (string chave in _chavesFrases)
                    {
                        Size medida = TextRenderer.MeasureText(Idioma.T(chave), f,
                                          new Size(zonaFrase.Width, int.MaxValue), FORMATO_FRASE);
                        if (medida.Width > zonaFrase.Width || medida.Height > zonaFrase.Height || medida.Height > duasLinhas)
                        {
                            cabemTodas = false;
                            break;
                        }
                    }
                }
                if (cabemTodas) break;
            }

            if (_letraFraseBotao != null) _letraFraseBotao.Dispose();
            if (_letraAutorBotao != null) _letraAutorBotao.Dispose();
            _letraFraseBotao = new Font(DesenhoLenco.FamiliaFrase(), tamanho, FontStyle.Bold);
            // o autor: letra simples, mais pequena, e que caiba na sua faixa
            float tamAutor = Math.Max(10F, Math.Min(tamanho * 0.8f, zonaAutor.Height * 0.62f * 72f / 96f));
            _letraAutorBotao = new Font("Segoe UI", tamAutor, FontStyle.Italic);

            foreach (Button b in _botoesFrase) b.Invalidate();
        }

        private void DesenharTextoBotaoFrase(object sender, PaintEventArgs e)
        {
            Button botao = (Button)sender;
            if (_letraFraseBotao == null || botao.Tag == null) return;
            string chave = _chavesFrases[(int)botao.Tag];

            Rectangle zonaFrase, zonaAutor;
            PartesBotaoFrase(botao.ClientSize, out zonaFrase, out zonaAutor);

            bool escolhido = botao.BackColor == Estilo.Vermelho;
            TextRenderer.DrawText(e.Graphics, Idioma.T(chave), _letraFraseBotao, zonaFrase,
                                  botao.ForeColor, FORMATO_FRASE);
            // o autor fica por baixo, ALINHADO À DIREITA (pedido do professor)
            TextRenderer.DrawText(e.Graphics, AutorEPais(chave), _letraAutorBotao, zonaAutor,
                                  escolhido ? Color.White : Estilo.AzulTexto,
                                  TextFormatFlags.Right | TextFormatFlags.VerticalCenter |
                                  TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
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
            _postal.Autor = AutorDaFrase(_chavesFrases[indice]);   // guardado, mas NÃO vai para o lenço (só a frase)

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

            // Os botões desenham a frase sozinhos: só é preciso recalcular a letra
            // (as frases mudam de tamanho de uma língua para a outra)
            for (int i = 0; i < _botoesFrase.Length; i++)
                _botoesFrase[i].AccessibleName = Idioma.T(_chavesFrases[i]);
            if (_botoesFrase.Length > 0 && _botoesFrase[0].Width > 0)
                CalcularLetrasBotoesFrase(_botoesFrase[0].Width, _botoesFrase[0].Height);

            // Se já havia frase escolhida, passa-a para o novo idioma
            if (_postal.FraseIndice >= 0 && _postal.FraseIndice < _chavesFrases.Length)
            {
                _postal.Frase = Idioma.T(_chavesFrases[_postal.FraseIndice]);
                _postal.Autor = AutorDaFrase(_chavesFrases[_postal.FraseIndice]);
                RedesenharLencos();
            }

            MarcarFraseEscolhida();
        }
    }
}
