using System;
using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    // Esta é a SEGUNDA parte do FormAssistente ("partial class").
    // Aqui ficam os passos novos: Modelo, Assinatura, miniatura do lenço,
    // e pré-visualização. O resto continua no FormAssistente.cs.
    public partial class FormAssistente
    {
        // Números das abas (a ordem é a do TabControl)
        private const int PASSO_IDIOMA = 0;
        private const int PASSO_MODELO = 1;
        private const int PASSO_MENSAGEM = 2;
        private const int PASSO_ASSINATURA = 3;
        private const int PASSO_PREVISUALIZACAO = 4;
        private const int PASSO_EMAIL = 5;          // aba criada em código (FormAssistente.Email.cs)
        private const int PASSO_EXPORTAR = 6;

        // Tamanho dos títulos de TODOS os passos (aumentado a pedido do professor)
        private const int ALT_TITULO = 104;          // altura da "caixa" do título, em píxeis
        private const float TAM_LETRA_TITULO = 40F;  // tamanho MÁXIMO da letra do título

        // Todas as escolhas do visitante
        private readonly Postal _postal = new Postal();

        // Passo 1: fica true quando o visitante toca numa bandeira
        private bool _idiomaTocado = false;

        // Miniatura fixa no canto superior direito
        private MiniaturaLenco _miniatura;

        // Passo 2: os 4 cartões dos modelos
        private CartaoToque[] _cartoesModelo;

        // Passo 4: assinatura
        private Button _btnTeclado, _btnDedo, _btnReta, _btnInclinada, _btnLimpar, _btnConcluir;
        private Label _lblNome, _lblAviso;
        private TecladoVirtual _teclado;
        private AreaDesenho _areaDesenho;
        private bool _modoDedo = false;     // false = teclado, true = dedo
        private bool _inclinada = false;    // false = reta, true = inclinada

        // Passos 5 e 6: lenço grande
        private MiniaturaLenco _lencoPrevisualizacao, _lencoExportar;

        // QR Code (parte do Ivan e do Kevin)
        private PictureBox _pictureBoxQrcode;
        private Button _btnGerarQrcode;

        // ============================================================
        //  CRIAR TUDO (chamado uma vez, no construtor)
        // ============================================================
        private void CriarPassosNovos()
        {
            CriarPassoEmail();   // passo 6: email (FormAssistente.Email.cs) – tem de ser antes do EsconderAbas
            EsconderAbas();
            CriarMiniatura();
            CriarPassoModelo();
            CriarPassoAssinatura();
            CriarPassoFinal();
            CriarEcraFim();      // botão Terminar + ecrã de agradecimento (FormAssistente.Fim.cs)
            CentrarPassoIdioma();
            CriarPassoFrase();   // passo 3: frases prontas (FormAssistente.Frase.cs)
        }

        // ------------------------------------------------------------
        //  Esconde a fila de abas (Idioma, Modelo, Mensagem, ...) no topo.
        //  As abas CONTINUAM a existir: só deixam de se ver.
        //  Mudar de passo continua a ser com IrParaPasso(indice).
        // ------------------------------------------------------------
        private void EsconderAbas()
        {
            tabPassos.Appearance = TabAppearance.FlatButtons; // abas como "botões" planos
            tabPassos.SizeMode = TabSizeMode.Fixed;           // todas do mesmo tamanho...
            tabPassos.ItemSize = new Size(0, 1);              // ...com 1 píxel de altura (invisíveis)

            foreach (TabPage aba in tabPassos.TabPages)
            {
                // Mesmo fundo de linho do resto do programa
                // (no Windows as abas vinham brancas)
                aba.UseVisualStyleBackColor = false;
                aba.BackColor = Estilo.Linho;

                // Tocar numa zona vazia tira o foco de um campo de texto,
                // e as setas do teclado voltam a mudar de passo
                aba.MouseDown += (s, e) => tabPassos.Focus();

                // Figuras bordadas do lenço nos cantos (desenhadas por baixo dos botões)
                FigurasFundo.Ligar(aba, MostrarFiguraCantoDireito);
            }
        }

        // ------------------------------------------------------------
        //  Botão grande, bom para o dedo
        // ------------------------------------------------------------
        private Button CriarBotaoGrande()
        {
            Button botao = new Button();
            botao.FlatStyle = FlatStyle.Flat;
            botao.FlatAppearance.BorderColor = Estilo.Vermelho;
            botao.FlatAppearance.BorderSize = 2;
            botao.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            botao.Cursor = Cursors.Hand;
            botao.TabStop = false;
            MarcarBotao(botao, false);
            return botao;
        }

        // Pinta o botão como escolhido (vermelho) ou não (branco), igual às bandeiras
        private void MarcarBotao(Button botao, bool escolhido)
        {
            botao.BackColor = escolhido ? Estilo.Vermelho : Color.White;
            botao.ForeColor = escolhido ? Color.White : Estilo.Vermelho;
            botao.FlatAppearance.BorderSize = escolhido ? 4 : 2;
            botao.FlatAppearance.MouseOverBackColor = escolhido ? Estilo.Vermelho : _corHover;

            // Se o botão tem ícone, volta a desenhá-lo na cor do texto (branco ou vermelho)
            string icone;
            if (_iconeDoBotao.TryGetValue(botao, out icone))
            {
                Image antiga = botao.Image;
                botao.Image = Icones.Criar(icone, TAM_ICONE_BOTAO, botao.ForeColor);
                if (antiga != null) antiga.Dispose();
            }
        }

        // ------------------------------------------------------------
        //  ÍCONES nos botões (Teclado, Dedo, Reta, Inclinada, Limpar, Concluir)
        //  O dicionário guarda: botão -> nome do ícone (ver a classe Icones)
        // ------------------------------------------------------------
        private const int TAM_ICONE_BOTAO = 30;
        private readonly System.Collections.Generic.Dictionary<Button, string> _iconeDoBotao =
            new System.Collections.Generic.Dictionary<Button, string>();

        private void PorIcone(Button botao, string icone)
        {
            _iconeDoBotao[botao] = icone;
            botao.TextImageRelation = TextImageRelation.ImageBeforeText;   // ícone à esquerda do texto
            botao.ImageAlign = ContentAlignment.MiddleCenter;
            botao.TextAlign = ContentAlignment.MiddleCenter;
        }

        // Título de cada passo (mesmo aspeto do título do Idioma)
        private void PrepararTitulo(Label titulo)
        {
            titulo.AutoSize = false;
            titulo.TextAlign = ContentAlignment.MiddleCenter;
            titulo.Font = Estilo.FonteTitulo(TAM_LETRA_TITULO);   // letra manuscrita do lenço
            titulo.ForeColor = Estilo.Vermelho;
            titulo.BackColor = Color.Transparent;   // deixa ver as figuras do fundo
        }

        // ------------------------------------------------------------
        //  Ajustar a letra de TODOS os títulos.
        //  IMPORTANTE: não mudar a letra dentro do evento Resize!
        //  O Windows ainda está a "arrumar" a página nesse momento e, se a letra
        //  muda a meio, a largura do título fica errada (o título ficava espremido
        //  no canto). Por isso pedimos com BeginInvoke: "faz isto quando acabares".
        // ------------------------------------------------------------
        private bool _ajusteTitulosPendente = false;

        private void PedirAjusteTitulos()
        {
            if (!IsHandleCreated || _ajusteTitulosPendente) return;
            _ajusteTitulosPendente = true;

            BeginInvoke(new Action(() =>
            {
                _ajusteTitulosPendente = false;
                Label[] titulos = { lblIdioma, lblModelo, lblTexto, lblAssinatura,
                                    lblPrevisualizacao, lblExportar, _lblEmailTitulo };
                foreach (Label titulo in titulos)
                    if (titulo != null) AjustarLetraTitulo(titulo);
            }));
        }

        // Títulos grandes, mas SEMPRE numa só linha:
        // começa no tamanho máximo e vai diminuindo até o texto caber na largura.
        // (Ex.: "Escolha o idioma" fica grande; "Quer receber o postal por email?" encolhe um pouco.)
        // "maximo" = tamanho de partida (os títulos dos passos usam TAM_LETRA_TITULO)
        private void AjustarLetraTitulo(Label titulo, float maximo = TAM_LETRA_TITULO)
        {
            if (titulo.Width < 50 || string.IsNullOrEmpty(titulo.Text)) return;

            float tamanho = maximo;
            while (tamanho > 18F)
            {
                using (Font teste = Estilo.FonteTitulo(tamanho))
                {
                    Size medida = TextRenderer.MeasureText(titulo.Text, teste);
                    if (medida.Width <= titulo.Width - 20 && medida.Height <= titulo.Height - 6) break;   // folga para as "pernas" das letras
                }
                tamanho -= 2F;
            }

            // Só troca a letra se o tamanho mudou (evita trabalho a mais)
            if (Math.Abs(titulo.Font.Size - tamanho) > 0.1f)
            {
                Font antiga = titulo.Font;
                titulo.Font = Estilo.FonteTitulo(tamanho);
                antiga.Dispose();
            }
        }

        // O canto superior DIREITO só leva figura nas abas onde a miniatura não aparece
        // (Idioma e Modelo). Nas outras, esse canto é da miniatura do lenço.
        private bool MostrarFiguraCantoDireito(TabPage aba)
        {
            return aba == tabIdioma || aba == tabModelo;
        }

        // ============================================================
        //  CENTRAR: a área útil de cada aba
        // ============================================================

        // Tamanho da miniatura do canto (acompanha o tamanho do ecrã)
        private int TamanhoMiniatura()
        {
            return Math.Max(120, Math.Min(220, ClientSize.Height / 5));
        }

        // Devolve a área onde o conteúdo da aba pode ficar.
        // Se a miniatura aparece nesta aba, deixamos a mesma margem
        // dos DOIS lados, para o conteúdo continuar centrado.
        private Rectangle AreaUtil(TabPage aba, bool temMiniatura)
        {
            int lateral = temMiniatura ? TamanhoMiniatura() + 20 : 20;
            Rectangle r = aba.ClientRectangle;
            return new Rectangle(r.X + lateral, r.Y + 12,
                                 Math.Max(50, r.Width - 2 * lateral),
                                 Math.Max(50, r.Height - 24));
        }

        // ============================================================
        //  PASSO 1: centrar a grelha de bandeiras (vertical e horizontal)
        // ============================================================

        // Largura máxima da grelha: em ecrãs muito largos as bandeiras
        // não esticam, ficam juntas no meio.
        private const int LARGURA_MAX_BANDEIRAS = 1400;
        private void CentrarPassoIdioma()
        {
            // O painel com as bandeiras foi criado em CriarBotoesIdioma()
            foreach (Control c in tabIdioma.Controls)
            {
                Panel painel = c as Panel;
                if (painel == null || painel.Controls.Count == 0) continue;

                Control grelha = painel.Controls[0];
                painel.Resize += (s, e) =>
                {
                    // vertical: espaço por cima = metade da altura que sobra
                    int sobraAltura = painel.ClientSize.Height - grelha.Height;
                    int cima = Math.Max(0, sobraAltura / 2);

                    // horizontal: se o ecrã for mais largo que o máximo,
                    // a sobra é dividida igualmente pelos dois lados
                    int sobraLargura = painel.ClientSize.Width - LARGURA_MAX_BANDEIRAS;
                    int lado = Math.Max(0, sobraLargura / 2);

                    painel.Padding = new Padding(lado, cima, lado, 0);
                };
            }
        }

        // ============================================================
        //  MINIATURA FIXA (canto superior direito)
        // ============================================================
        private void CriarMiniatura()
        {
            _miniatura = new MiniaturaLenco();
            _miniatura.Postal = _postal;
            _miniatura.BackColor = Color.Transparent;   // sem "caixa": só o lenço, sobre o linho
            _miniatura.Visible = false;
            this.Controls.Add(_miniatura);
            _miniatura.BringToFront();   // fica por cima das abas
        }

        // Põe a miniatura no canto superior direito da zona das abas
        private void PosicionarMiniatura()
        {
            if (_miniatura == null) return;

            int tam = TamanhoMiniatura();
            _miniatura.SetBounds(tabPassos.Right - tam - 8, tabPassos.Top + 2, tam, tam);
            _miniatura.BringToFront();
        }

        // Mostra a miniatura só DEPOIS do passo Modelo (e se já há modelo escolhido)
        private void AtualizarMiniatura()
        {
            if (_miniatura == null) return;

            // Aparece depois do Modelo, mas NÃO no último passo (aí o lenço já está em grande)
            _miniatura.Visible = _postal.ModeloEscolhido
                                 && tabPassos.SelectedIndex > PASSO_MODELO
                                 && tabPassos.SelectedIndex != PASSO_EXPORTAR;
            PosicionarPassosNovos();
            _miniatura.Invalidate();
        }

        // Recalcula as posições de todos os passos novos
        // (chamado quando a janela muda de tamanho e quando se muda de passo)
        private void PosicionarPassosNovos()
        {
            PedirAjusteTitulos();   // letra dos títulos (depois de o Windows arrumar a página)
            PosicionarMiniatura();
            PosicionarPassoModelo();
            PosicionarPassoFrase();
            PosicionarPassoAssinatura();
            PosicionarPassoPrevisualizacao();
            PosicionarPassoEmail();
            PosicionarPassoExportar();
            PosicionarBotaoTerminar();
        }

        // Volta a desenhar todos os lenços (miniatura e versões grandes)
        private void RedesenharLencos()
        {
            if (_miniatura != null) _miniatura.Invalidate();
            if (_lencoPrevisualizacao != null) _lencoPrevisualizacao.Invalidate();
            if (_lencoExportar != null) _lencoExportar.Invalidate();
        }

        // ============================================================
        //  PASSO 2: MODELO (4 miniaturas grandes, tocar = escolher e avançar)
        // ============================================================
        private void CriarPassoModelo()
        {
            PrepararTitulo(lblModelo);
            _cartoesModelo = new CartaoToque[4];

            for (int i = 0; i < 4; i++)
            {
                // Postal "de exemplo" só para desenhar este modelo
                Postal exemplo = new Postal();
                exemplo.Formato = (i >= 2) ? FormatoLenco.Losango : FormatoLenco.Quadrado;
                exemplo.Figura = (i % 2 == 1) ? PosicaoFigura.Baixo : PosicaoFigura.Cima;

                CartaoToque cartao = new CartaoToque();
                cartao.Tag = i;   // 0 a 3 (o mesmo número que Postal.Modelo)
                cartao.Desenho = (g, area) => DesenhoLenco.Desenhar(g, area, exemplo);
                cartao.Click += CartaoModelo_Click;

                tabModelo.Controls.Add(cartao);
                _cartoesModelo[i] = cartao;
            }

            tabModelo.Resize += (s, e) => PosicionarPassoModelo();
        }

        // Grelha 2x2 de cartões quadrados, centrada na aba
        private void PosicionarPassoModelo()
        {
            if (_cartoesModelo == null) return;

            Rectangle area = AreaUtil(tabModelo, false);
            const int altTitulo = ALT_TITULO;
            const int espaco = 24;

            // o maior cartão quadrado que cabe 2 vezes na largura e na altura
            int lado = Math.Min((area.Width - espaco) / 2, (area.Height - altTitulo - espaco) / 2);
            lado = Math.Max(80, lado);

            int largBloco = 2 * lado + espaco;
            int altBloco = altTitulo + 2 * lado + espaco;
            int x0 = area.X + (area.Width - largBloco) / 2;
            int y0 = area.Y + Math.Max(0, (area.Height - altBloco) / 2);

            lblModelo.SetBounds(area.X, y0, area.Width, altTitulo);

            for (int i = 0; i < 4; i++)
            {
                int coluna = i % 2;   // 0 = Figura em cima, 1 = Figura em baixo
                int linha = i / 2;    // 0 = Quadrado, 1 = Losango
                _cartoesModelo[i].SetBounds(x0 + coluna * (lado + espaco),
                                            y0 + altTitulo + linha * (lado + espaco),
                                            lado, lado);
            }
        }

        // Corre quando se toca num dos 4 modelos
        private void CartaoModelo_Click(object sender, EventArgs e)
        {
            int modelo = (int)((CartaoToque)sender).Tag;

            // Guarda a escolha no Postal
            _postal.Formato = (modelo >= 2) ? FormatoLenco.Losango : FormatoLenco.Quadrado;
            _postal.Figura = (modelo % 2 == 1) ? PosicaoFigura.Baixo : PosicaoFigura.Cima;
            _postal.ModeloEscolhido = true;

            // Destaca o escolhido (útil se o visitante voltar atrás)
            for (int i = 0; i < _cartoesModelo.Length; i++)
                _cartoesModelo[i].Selecionado = i == modelo;

            RedesenharLencos();

            // Avança sozinho para o passo seguinte
            IrParaPasso(PASSO_MENSAGEM);
        }

        // ============================================================
        //  PASSO 4: ASSINATURA
        // ============================================================
        private void CriarPassoAssinatura()
        {
            PrepararTitulo(lblAssinatura);

            // a) Escolher COMO escrever
            _btnTeclado = CriarBotaoGrande();
            _btnDedo = CriarBotaoGrande();
            _btnTeclado.Click += (s, e) => MudarModoAssinatura(false);
            _btnDedo.Click += (s, e) => MudarModoAssinatura(true);

            // b) Onde aparece o nome escrito no teclado
            _lblNome = new Label();
            _lblNome.AutoSize = false;
            _lblNome.BackColor = Color.White;
            _lblNome.BorderStyle = BorderStyle.FixedSingle;
            _lblNome.ForeColor = Estilo.Vermelho;
            _lblNome.TextAlign = ContentAlignment.MiddleCenter;
            _lblNome.Font = new Font(DesenhoLenco.FamiliaAssinatura(), 32F);   // caixa de texto maior
            _lblNome.Text = "|";

            // c) Teclado virtual
            _teclado = new TecladoVirtual();
            _teclado.TextoAlterado += (s, e) =>
            {
                _lblNome.Text = _teclado.Texto + "|";   // "|" = cursor
                _lblAviso.Visible = false;
                AtualizarAssinaturaAoVivo();            // o nome aparece logo no lenço
            };

            // d) Área para escrever com o dedo
            _areaDesenho = new AreaDesenho();
            _areaDesenho.Alterado += (s, e) =>
            {
                _lblAviso.Visible = false;
                AtualizarAssinaturaAoVivo();            // cada traço aparece logo no lenço
            };

            // e) Orientação: reta ou inclinada
            _btnReta = CriarBotaoGrande();
            _btnInclinada = CriarBotaoGrande();
            _btnReta.Click += (s, e) => MudarOrientacao(false);
            _btnInclinada.Click += (s, e) => MudarOrientacao(true);

            // f) Limpar e Concluir
            _btnLimpar = CriarBotaoGrande();
            _btnLimpar.Click += (s, e) =>
            {
                if (_modoDedo) _areaDesenho.Limpar();
                else _teclado.Limpar();
            };

            _btnConcluir = CriarBotaoGrande();
            _btnConcluir.Click += BtnConcluir_Click;

            // Ícones dos botões (desenhados na classe Icones, em ControlosToque.cs)
            PorIcone(_btnTeclado, "teclado");
            PorIcone(_btnDedo, "dedo");
            PorIcone(_btnReta, "reta");
            PorIcone(_btnInclinada, "inclinada");
            PorIcone(_btnLimpar, "limpar");
            PorIcone(_btnConcluir, "concluir");

            MarcarBotao(_btnLimpar, false);    // desenha o ícone do Limpar
            MarcarBotao(_btnConcluir, true);   // botão principal: sempre vermelho

            // g) Aviso quando se carrega em Concluir sem nome
            _lblAviso = new Label();
            _lblAviso.AutoSize = false;
            _lblAviso.TextAlign = ContentAlignment.MiddleCenter;
            _lblAviso.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            _lblAviso.ForeColor = Estilo.Vermelho;
            _lblAviso.BackColor = Color.Transparent;
            _lblAviso.Visible = false;

            tabAssinatura.Controls.AddRange(new Control[]
            {
                _btnTeclado, _btnDedo, _lblNome, _teclado, _areaDesenho,
                _btnReta, _btnInclinada, _btnLimpar, _btnConcluir, _lblAviso
            });

            tabAssinatura.Resize += (s, e) => PosicionarPassoAssinatura();

            // Começa com o teclado e a assinatura reta
            MudarModoAssinatura(false);
            MudarOrientacao(false);
        }

        // Organização do passo 4, de cima para baixo:
        //   título
        //   [ Teclado ] [ Dedo ]
        //   zona de escrita (nome + teclado  OU  área de desenho)
        //   aviso
        //   [ Reta ] [ Inclinada ]   [ Limpar ] [ Concluir ]
        // Largura máxima do teclado virtual (antes ficava preso aos 1100 dos outros controlos)
        private const int LARGURA_MAX_TECLADO = 1600;

        private void PosicionarPassoAssinatura()
        {
            if (_teclado == null) return;

            Rectangle area = AreaUtil(tabAssinatura, true);
            int largura = Math.Min(area.Width, 1100);
            int x = area.X + (area.Width - largura) / 2;

            const int altTitulo = ALT_TITULO;
            const int altBotao = 72;
            const int altAviso = 32;
            const int espaco = 12;

            // a zona de escrita fica com o espaço que sobra
            int altEscrita = area.Height - altTitulo - 2 * altBotao - altAviso - 4 * espaco;
            altEscrita = Math.Max(160, altEscrita);

            int altTotal = altTitulo + 2 * altBotao + altAviso + altEscrita + 4 * espaco;
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            // título
            lblAssinatura.SetBounds(x, y, largura, altTitulo);
            y += altTitulo + espaco;

            // modo: teclado / dedo (metade da largura cada)
            int meia = (largura - espaco) / 2;
            _btnTeclado.SetBounds(x, y, meia, altBotao);
            _btnDedo.SetBounds(x + meia + espaco, y, meia, altBotao);
            y += altBotao + espaco;

            // zona de escrita
            // Caixa do nome grande (para a letra de 32 caber), mas não demasiado alta,
            // para o teclado (que agora é mais largo) ter espaço para as teclas
            int altNome = Math.Max(72, altEscrita / 6);
            _lblNome.SetBounds(x, y, largura, altNome);

            // TECLADO MAIOR: o teclado já fica abaixo da miniatura do canto,
            // por isso pode usar quase toda a largura da aba (até LARGURA_MAX_TECLADO).
            // Se o ecrã for muito baixo e o teclado ficasse ao lado da miniatura,
            // usa a largura normal dos outros controlos.
            int topoTeclado = y + altNome + espaco;
            int largTeclado = largura;
            if (topoTeclado > TamanhoMiniatura() + 8)
                largTeclado = Math.Max(largura, Math.Min(tabAssinatura.ClientSize.Width - 40, LARGURA_MAX_TECLADO));
            int xTeclado = x + (largura - largTeclado) / 2;   // continua centrado
            _teclado.SetBounds(xTeclado, topoTeclado, largTeclado, altEscrita - altNome - espaco);
            _areaDesenho.SetBounds(x, y, largura, altEscrita);
            y += altEscrita + espaco;

            // aviso
            _lblAviso.SetBounds(x, y, largura, altAviso);
            y += altAviso + espaco;

            // orientação (à esquerda) e Limpar/Concluir (à direita)
            int quarto = (largura - 3 * espaco) / 4;
            _btnReta.SetBounds(x, y, quarto, altBotao);
            _btnInclinada.SetBounds(x + (quarto + espaco), y, quarto, altBotao);
            _btnLimpar.SetBounds(x + 2 * (quarto + espaco), y, quarto, altBotao);
            _btnConcluir.SetBounds(x + 3 * (quarto + espaco), y, quarto, altBotao);
        }

        // Teclado (false) ou dedo (true)
        private void MudarModoAssinatura(bool comDedo)
        {
            _modoDedo = comDedo;

            _lblNome.Visible = !comDedo;
            _teclado.Visible = !comDedo;
            _areaDesenho.Visible = comDedo;

            MarcarBotao(_btnTeclado, !comDedo);
            MarcarBotao(_btnDedo, comDedo);
            _lblAviso.Visible = false;
            AtualizarAssinaturaAoVivo();
        }

        // Reta (false) ou inclinada (true)
        private void MudarOrientacao(bool inclinada)
        {
            _inclinada = inclinada;
            MarcarBotao(_btnReta, !inclinada);
            MarcarBotao(_btnInclinada, inclinada);
            AtualizarAssinaturaAoVivo();   // a miniatura inclina/endireita logo
        }

        // Copia o que está a ser escrito/desenhado para o Postal e redesenha os lenços.
        // Assim a miniatura do canto acompanha o visitante em tempo real.
        // (O passo só fica "concluído" quando se carrega em Concluir.)
        private void AtualizarAssinaturaAoVivo()
        {
            if (_teclado == null || _areaDesenho == null) return;

            _postal.AssinaturaComDedo = _modoDedo;
            _postal.AssinaturaInclinada = _inclinada;

            if (_modoDedo)
                _postal.AssinaturaTracos = _areaDesenho.TracosNormalizados();
            else
                _postal.AssinaturaTexto = _teclado.Texto.Trim();

            RedesenharLencos();
        }

        // Concluir: guarda a assinatura no Postal, atualiza o lenço e avança
        private void BtnConcluir_Click(object sender, EventArgs e)
        {
            bool vazia = _modoDedo ? _areaDesenho.Vazia : _teclado.Texto.Trim().Length == 0;
            if (vazia)
            {
                _lblAviso.Text = Idioma.T("assin_vazia");
                _lblAviso.Visible = true;
                return;
            }

            _postal.AssinaturaComDedo = _modoDedo;
            _postal.AssinaturaInclinada = _inclinada;

            if (_modoDedo)
            {
                _postal.AssinaturaTracos = _areaDesenho.TracosNormalizados();
                _postal.AssinaturaTexto = "";
            }
            else
            {
                _postal.AssinaturaTexto = _teclado.Texto.Trim();
                _postal.AssinaturaTracos.Clear();
            }

            _postal.AssinaturaFeita = true;
            RedesenharLencos();

            IrParaPasso(PASSO_PREVISUALIZACAO);
        }

        // ============================================================
        //  PASSOS 5 e 6: lenço grande
        // ============================================================
        private void CriarPassoFinal()
        {
            // --- Pré-visualização: o lenço em grande ---
            PrepararTitulo(lblPrevisualizacao);
            _lencoPrevisualizacao = new MiniaturaLenco();
            _lencoPrevisualizacao.Postal = _postal;
            _lencoPrevisualizacao.BackColor = Color.Transparent;
            tabPrevisualizacao.Controls.Add(_lencoPrevisualizacao);
            tabPrevisualizacao.Resize += (s, e) => PosicionarPassoPrevisualizacao();

            // --- Exportar: o lenço em grande ---
            PrepararTitulo(lblExportar);

            _lencoExportar = new MiniaturaLenco();
            _lencoExportar.Postal = _postal;
            _lencoExportar.BackColor = Color.Transparent;
            tabExportar.Controls.Add(_lencoExportar);

            // Espaço para apresentar o QR Code
            _pictureBoxQrcode = new PictureBox();
            _pictureBoxQrcode.BackColor = Color.White;
            _pictureBoxQrcode.BorderStyle = BorderStyle.FixedSingle;
            _pictureBoxQrcode.SizeMode = PictureBoxSizeMode.Zoom;
            _pictureBoxQrcode.Visible = true;   // quadrado branco à espera do QR (ocupa o sítio grande)
            tabExportar.Controls.Add(_pictureBoxQrcode);

            // Botão para gerar o QR Code
            _btnGerarQrcode = CriarBotaoGrande();
            // (o texto vem do Idioma.cs: "btn_gerar_qr", ver AplicarIdiomaPassos)
            _btnGerarQrcode.Click += BtnGerarQrcode_Click;
            tabExportar.Controls.Add(_btnGerarQrcode);

            tabExportar.Resize += (s, e) => PosicionarPassoExportar();
        }
        private void PosicionarPassoPrevisualizacao()
        {
            if (_lencoPrevisualizacao == null) return;

            Rectangle area = AreaUtil(tabPrevisualizacao, true);
            const int altTitulo = ALT_TITULO;

            int lado = Math.Max(100, Math.Min(area.Width, area.Height - altTitulo));
            int y = area.Y + Math.Max(0, (area.Height - altTitulo - lado) / 2);

            lblPrevisualizacao.SetBounds(area.X, y, area.Width, altTitulo);
            _lencoPrevisualizacao.SetBounds(area.X + (area.Width - lado) / 2, y + altTitulo, lado, lado);
        }

        // Gera um QR Code provisório sem mensagem ou ligação associada.
        private void BtnGerarQrcode_Click(object sender, EventArgs e)
        {
            try
            {
                // Por enquanto, o QR Code contém apenas um espaço em branco.
                // Assim, é criado e apresentado, mas não abre mensagem nem site.
                Bitmap novoQr = QRcode.Gerar(" ");
                Image anterior = _pictureBoxQrcode.Image;
                _pictureBoxQrcode.Image = novoQr;
                _pictureBoxQrcode.Visible = true;
                if (anterior != null) anterior.Dispose();
                PosicionarPassoExportar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível gerar o QR Code: " + ex.Message,
                    "QR Code", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Organiza o lenço, o QR Code e o botão no passo Exportar.
        // Exportar: o QR Code fica GRANDE (à esquerda, com o título por cima)
        // e o lenço fica PEQUENO (à direita), com os botões por baixo.
        //
        //        Título
        //   [            ]   [lenço]
        //   [  QR Code   ]   [Gerar QR]
        //   [            ]   [Terminar]
        private void PosicionarPassoExportar()
        {
            if (_lencoExportar == null) return;

            Rectangle area = AreaUtil(tabExportar, true);
            const int altTitulo = ALT_TITULO;
            int margem = 20;
            int ladoPequeno = Math.Max(120, Math.Min(220, area.Width / 4));    // lenço
            int ladoGrande = Math.Max(100, Math.Min(area.Height - altTitulo - 90,
                                                    area.Width - ladoPequeno - 3 * margem));   // QR Code
            int topo = area.Y + altTitulo;
            int totalLargura = ladoGrande + margem + ladoPequeno;
            int xInicio = area.X + Math.Max(0, (area.Width - totalLargura) / 2);

            int yGrande = topo + Math.Max(0, (area.Height - altTitulo - ladoGrande - 60) / 2);

            // Título centrado por cima do QR Code (mesma largura e logo acima dele)
            lblExportar.SetBounds(xInicio, Math.Max(area.Y, yGrande - altTitulo), ladoGrande, altTitulo);
            _pictureBoxQrcode.SetBounds(xInicio, yGrande, ladoGrande, ladoGrande);

            // Coluna da direita: lenço pequeno e, por baixo, os botões
            int xDireita = xInicio + ladoGrande + margem;
            _lencoExportar.SetBounds(xDireita, yGrande, ladoPequeno, ladoPequeno);
            // Botão mais alto: o texto cabe em 2 linhas nos idiomas com palavras compridas
            _btnGerarQrcode.SetBounds(xDireita - 10, yGrande + ladoPequeno + 20, ladoPequeno + 20, 84);
        }

        // ============================================================
        //  NAVEGAÇÃO: cada passo está concluído?
        // ============================================================

        // A seta direita só aparece quando o passo atual já está feito.
        // (Nos passos 1 e 2 o avanço é automático ao tocar; a seta serve
        //  para quem voltou atrás e quer seguir sem mudar a escolha.)
        private bool PassoConcluido(int passo)
        {
            switch (passo)
            {
                case PASSO_IDIOMA: return _idiomaTocado;
                case PASSO_MODELO: return _postal.ModeloEscolhido;
                case PASSO_MENSAGEM: return _postal.FraseIndice >= 0;   // já escolheu uma frase
                case PASSO_ASSINATURA: return _postal.AssinaturaFeita;
                case PASSO_PREVISUALIZACAO: return true;
                case PASSO_EMAIL: return _postal.Email.Length > 0;   // email OBRIGATÓRIO (confirmado com Enviar)
                default: return false;              // Exportar é o último
            }
        }

        // ============================================================
        //  TRADUÇÕES dos textos novos (chamado pelo AplicarIdioma)
        // ============================================================
        private void AplicarIdiomaPassos()
        {
            if (_cartoesModelo == null) return;   // ainda não foi tudo criado

            _postal.Idioma = Idioma.Atual;
            AplicarIdiomaFrase();   // título e frases do passo 3
            AplicarIdiomaEmail();   // textos do passo Email
            AplicarIdiomaFim();     // botão Terminar e ecrã final
            PedirAjusteTitulos();   // os títulos mudaram de texto: ajustar a letra

            tabAssinatura.Text = Idioma.T("aba_assinatura");
            lblAssinatura.Text = Idioma.T("lbl_assinatura");

            // Legendas dos 4 modelos: formato + posição da figura
            for (int i = 0; i < _cartoesModelo.Length; i++)
            {
                string formato = Idioma.T(i >= 2 ? "formato_losango" : "formato_quadrado");
                string figura = Idioma.T(i % 2 == 1 ? "figura_baixo" : "figura_cima");
                _cartoesModelo[i].Legenda = formato + "\n" + figura;
            }

            _btnTeclado.Text = Idioma.T("assin_teclado");
            _btnDedo.Text = Idioma.T("assin_dedo");
            _btnReta.Text = Idioma.T("assin_reta");
            _btnInclinada.Text = Idioma.T("assin_inclinada");
            _btnLimpar.Text = Idioma.T("btn_limpar");
            _btnConcluir.Text = Idioma.T("btn_concluir");
            _btnGerarQrcode.Text = Idioma.T("btn_gerar_qr");
            _areaDesenho.Dica = Idioma.T("assin_dica_dedo");
            _teclado.AtualizarTextos(Idioma.T("tecla_espaco"), Idioma.T("tecla_apagar"));
            if (_lblAviso.Visible) _lblAviso.Text = Idioma.T("assin_vazia");
        }
    }
}
