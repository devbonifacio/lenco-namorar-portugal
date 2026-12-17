using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // SÉTIMA parte do FormAssistente ("partial class"): o passo GRAFISMO.
    //
    // Depois de escolher o modelo, o visitante escolhe o GRAFISMO (o desenho do lenço).
    // O grafismo escolhido vai para o sítio da figura: em cima ou em baixo,
    // conforme o modelo escolhido no passo anterior.
    //
    // As opções são as imagens da pasta Grafismos\Opcoes (uma imagem = uma opção).
    // Para acrescentar ou trocar grafismos, basta mexer nas imagens dessa pasta.
    //
    // A aba é criada aqui em código (como a do Email), por isso o Designer não muda.
    public partial class FormAssistente
    {
        private TabPage tabGrafismo;
        private Label _lblGrafismo;
        private CartaoToque[] _cartoesGrafismo;

        // ============================================================
        //  CRIAR (chamado uma vez, em CriarPassosNovos)
        // ============================================================
        private void CriarPassoGrafismo()
        {
            tabGrafismo = new TabPage();
            tabGrafismo.Name = "tabGrafismo";
            InserirAba(tabGrafismo, PASSO_GRAFISMO);   // logo a seguir ao Modelo

            _lblGrafismo = new Label();
            PrepararTitulo(_lblGrafismo);
            tabGrafismo.Controls.Add(_lblGrafismo);

            // Um cartão por grafismo. Cada cartão mostra SÓ A FIGURA (sem o lenço à volta),
            // a pedido do professor. Depois de escolher, a miniatura do canto mostra
            // o lenço já com a figura, no sítio certo (em cima ou em baixo).
            int n = Grafismos.QuantasOpcoes();
            _cartoesGrafismo = new CartaoToque[n];

            for (int i = 0; i < n; i++)
            {
                int indice = i;   // cópia para a "função dentro da função" (lambda)

                CartaoToque cartao = new CartaoToque();
                cartao.Tag = indice;
                cartao.Desenho = (g, area) =>
                {
                    // Só a figura, com uma margem à volta, centrada no cartão
                    Image figura = Grafismos.Opcao(indice);
                    if (figura == null) return;
                    RectangleF dentro = RectangleF.Inflate(area, -area.Width * 0.1f, -area.Height * 0.1f);
                    Grafismos.DesenharAjustada(g, figura, dentro);
                };
                cartao.Click += CartaoGrafismo_Click;

                tabGrafismo.Controls.Add(cartao);
                _cartoesGrafismo[i] = cartao;
            }

            tabGrafismo.Resize += (s, e) => PosicionarPassoGrafismo();
        }

        // Põe uma aba nova numa posição do meio.
        // NÃO usar TabPages.Insert no construtor (defeito do Windows Forms, ver Email):
        // tiram-se as abas que vêm depois, junta-se a nova e voltam a pôr-se as outras.
        private void InserirAba(TabPage nova, int posicao)
        {
            System.Collections.Generic.List<TabPage> depois = new System.Collections.Generic.List<TabPage>();
            while (tabPassos.TabPages.Count > posicao)
            {
                TabPage aba = tabPassos.TabPages[posicao];
                depois.Add(aba);
                tabPassos.TabPages.Remove(aba);
            }

            tabPassos.TabPages.Add(nova);
            foreach (TabPage aba in depois)
                tabPassos.TabPages.Add(aba);
        }

        // ============================================================
        //  POSICIONAR: título + grelha de cartões (a grelha que dá cartões maiores), tudo centrado
        // ============================================================
        private void PosicionarPassoGrafismo()
        {
            if (_cartoesGrafismo == null) return;

            Rectangle area = AreaUtil(tabGrafismo, true);   // espaço para a miniatura
            int altTitulo = AltTitulo();
            const int espaco = 24;
            int n = _cartoesGrafismo.Length;

            // Experimenta todas as grelhas possíveis (1 coluna, 2 colunas, ...) e fica com a que
            // dá os cartões MAIORES. Em pé (ecrã alto) costuma dar 2 colunas x 4 filas;
            // deitado (ecrã largo), 4 colunas x 2 filas.
            int colunas = 1, filas = n, lado = 0;
            for (int c = 1; c <= Math.Max(1, n); c++)
            {
                int f = (n + c - 1) / c;
                int l = Math.Min((area.Width - (c - 1) * espaco) / c,
                                 (area.Height - altTitulo - f * espaco) / f);
                if (l > lado) { lado = l; colunas = c; filas = f; }
            }
            lado = Math.Max(80, lado);

            int largBloco = colunas * lado + (colunas - 1) * espaco;
            int altBloco = altTitulo + filas * lado + (filas - 1) * espaco;
            int x0 = area.X + (area.Width - largBloco) / 2;
            int y0 = area.Y + Math.Max(0, (area.Height - altBloco) / 2);

            PosicionarTitulo(_lblGrafismo, tabGrafismo, true, new Rectangle(area.X, y0, area.Width, altTitulo));

            for (int i = 0; i < n; i++)
            {
                int coluna = i % colunas;
                int linha = i / colunas;
                _cartoesGrafismo[i].SetBounds(x0 + coluna * (lado + espaco),
                                              y0 + altTitulo + linha * (lado + espaco),
                                              lado, lado);
            }
        }

        // ============================================================
        //  TOCAR NUM GRAFISMO: guardar, atualizar o lenço e avançar
        // ============================================================
        private void CartaoGrafismo_Click(object sender, EventArgs e)
        {
            _postal.GrafismoIndice = (int)((CartaoToque)sender).Tag;

            MarcarGrafismoEscolhido();
            RedesenharLencos();   // o grafismo aparece logo na miniatura

            // Avança sozinho para a Frase
            IrParaPasso(PASSO_MENSAGEM);
        }

        // Destaca o escolhido (útil se o visitante voltar atrás)
        private void MarcarGrafismoEscolhido()
        {
            if (_cartoesGrafismo == null) return;
            for (int i = 0; i < _cartoesGrafismo.Length; i++)
                _cartoesGrafismo[i].Selecionado = i == _postal.GrafismoIndice;
        }

        // Os cartões mostram o modelo escolhido: redesenhar quando o modelo muda
        private void RedesenharCartoesGrafismo()
        {
            if (_cartoesGrafismo == null) return;
            foreach (CartaoToque cartao in _cartoesGrafismo)
                cartao.Invalidate();
        }

        // ============================================================
        //  TRADUÇÕES (chamado pelo AplicarIdiomaPassos)
        // ============================================================
        private void AplicarIdiomaGrafismo()
        {
            if (tabGrafismo == null) return;

            tabGrafismo.Text = Idioma.T("aba_grafismo");
            _lblGrafismo.Text = Idioma.T("lbl_grafismo");
        }
    }
}
