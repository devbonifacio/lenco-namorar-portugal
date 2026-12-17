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
        private const int PASSO_GRAFISMO = 2;       // aba criada em código (FormAssistente.Grafismo.cs)
        private const int PASSO_MENSAGEM = 3;
        private const int PASSO_ASSINATURA = 4;
        private const int PASSO_PREVISUALIZACAO = 5;
        private const int PASSO_EMAIL = 6;          // aba criada em código (FormAssistente.Email.cs)
        private const int PASSO_EXPORTAR = 7;

        // Tamanho dos títulos de TODOS os passos (aumentado a pedido do professor)
        private const int ALT_TITULO = 104;          // altura da "caixa" do título, em píxeis
        private const float TAM_LETRA_TITULO = 40F;  // tamanho MÁXIMO da letra do título

        // EM PÉ (totem) há muito mais altura: títulos MAIORES e mais afastados do conteúdo.
        // A "caixa" do título fica mais alta e o texto fica ao meio dela,
        // por isso sobra espaço por cima e por baixo (é esse o afastamento).
        // EM PÉ o título NÃO ocupa espaço no conteúdo: vai para a faixa de cima,
        // entre as figuras (ver ZonaTitulo). Por isso aqui é 0.
        private int AltTitulo()
        {
            return EmPe() ? 0 : ALT_TITULO;
        }

        // ============================================================
        //  EM PÉ: cada aba tem 3 faixas
        //    [pássaro]   TÍTULO   [flores ou miniatura]   <- faixa de cima
        //              conteúdo (centrado)                <- meio
        //    [coração]  (ex.: Choose your language) [pássaro] <- faixa de baixo
        //  Assim nem o título nem os botões ficam por cima das figuras.
        // ============================================================
        private int AltFaixaCima(TabPage aba, bool temMiniatura)
        {
            // TODAS as abas com a MESMA faixa (a da miniatura, que é a mais alta):
            // o título fica à mesma altura em todas as páginas e tem espaço para letra grande.
            // Mais a linha do subtítulo em inglês, que fica LOGO POR BAIXO do título (pedido das clientes)
            int fig = FigurasFundo.Tamanho(aba.ClientSize) + 2 * FigurasFundo.MARGEM;
            return Math.Max(fig, TamanhoMiniatura() + 10) + ALT_SUB_PE;
        }

        private int AltFaixaBaixo(TabPage aba)
        {
            return FigurasFundo.Tamanho(aba.ClientSize) + 2 * FigurasFundo.MARGEM;
        }

        // O espaço livre ENTRE as figuras de cima (ou de baixo, com emBaixo = true)
        private Rectangle ZonaEntreFiguras(TabPage aba, bool temMiniatura, bool emBaixo)
        {
            Rectangle r = aba.ClientRectangle;
            int fig = FigurasFundo.Tamanho(r.Size) + 2 * FigurasFundo.MARGEM;
            // à esquerda o pássaro; à direita as flores OU a miniatura (que é maior)
            int esquerda = fig;
            int direita = (temMiniatura && !emBaixo) ? Math.Max(fig, TamanhoMiniatura() + 16) : fig;
            int alt = emBaixo ? AltFaixaBaixo(aba) : AltFaixaCima(aba, temMiniatura);
            int y = emBaixo ? r.Bottom - alt : r.Top;
            return new Rectangle(r.X + esquerda, y, Math.Max(100, r.Width - esquerda - direita), alt);
        }

        // Põe o título no sítio certo: em pé, na faixa de cima; deitado, onde o passo calculou
        private void PosicionarTitulo(Label titulo, TabPage aba, bool temMiniatura, Rectangle deitado)
        {
            if (EmPe())
            {
                // EM PÉ: título vermelho na faixa de cima e, logo por baixo, o subtítulo azul em inglês
                PosicionarTituloComSubtitulo(titulo, ZonaEntreFiguras(aba, temMiniatura, false));
                // O subtítulo fica ABAIXO das figuras e da miniatura do canto:
                // pode usar a largura toda do ecrã (assim fica maior, pedido do professor)
                Label sub = Subtitulo(titulo);
                if (sub != null && (bool)sub.Tag)
                    sub.SetBounds(aba.ClientRectangle.X + 24, sub.Top, aba.ClientRectangle.Width - 48, sub.Height);
            }
            else
            {
                PosicionarTituloComSubtitulo(titulo, deitado);
            }
            PedirAjusteTitulos();
        }

        // ============================================================
        //  SUBTÍTULO EM INGLÊS por baixo de cada título (pedido das clientes):
        //
        //      Que nome quer bordar no seu Lenço Namorar Portugal?      <- vermelho, grande
        //   What name would you like to embroider on your Love handkerchief?  <- azul, pequeno
        //
        //  A frase PT destaca-se da EN pela COR e pelo TAMANHO (como elas pediram).
        //  Aparece em todas as línguas menos em inglês (aí o título já é em inglês).
        //  Os subtítulos são criados aqui, a primeira vez que o título é arrumado.
        // ============================================================
        private const int ALT_SUB_PE = 150;      // altura da linha do subtítulo, em pé (cabem 2 linhas de letra grande)
        private const int ALT_SUB_DEITADO = 34;  // e deitado
        private readonly System.Collections.Generic.Dictionary<Label, Label> _subtitulos =
            new System.Collections.Generic.Dictionary<Label, Label>();

        // Que texto (chave do Idioma) tem cada título?
        private string ChaveDoTitulo(Label t)
        {
            if (t == lblModelo) return "lbl_modelo";
            if (t == _lblGrafismo) return "lbl_grafismo";
            if (t == lblTexto) return "lbl_frase";
            if (t == lblAssinatura) return "lbl_assinatura";
            if (t == lblPrevisualizacao) return "lbl_previsualizacao";
            if (t == _lblEmailTitulo) return "lbl_email";
            if (t == lblExportar) return "lbl_exportar";
            if (t == _lblFimTitulo) return "fim_obrigado";
            if (t == _lblEquipaTitulo) return "equipa_titulo";
            return null;   // (o "Escolha o idioma" já tem o seu "Choose your language" em baixo)
        }

        private Label Subtitulo(Label titulo)
        {
            string chave = ChaveDoTitulo(titulo);
            if (chave == null || titulo.Parent == null) return null;

            Label sub;
            if (!_subtitulos.TryGetValue(titulo, out sub))
            {
                sub = new Label();
                sub.AutoSize = false;
                sub.TextAlign = ContentAlignment.MiddleCenter;
                sub.Font = Estilo.FonteTitulo(20F);
                sub.ForeColor = Estilo.AzulTexto;
                sub.BackColor = Color.Transparent;
                titulo.Parent.Controls.Add(sub);
                _subtitulos[titulo] = sub;
            }
            sub.Text = Idioma.TIngles(chave);
            sub.Tag = Idioma.MostrarIngles(chave);  // mostrar? (o Visible engana nas abas escondidas)
            sub.Visible = (bool)sub.Tag;
            return sub;
        }

        // Divide o espaço do título: em cima o título, em baixo o subtítulo (se houver)
        private void PosicionarTituloComSubtitulo(Label titulo, Rectangle r, int altSub = 0)
        {
            Label sub = Subtitulo(titulo);
            if (sub == null || !(bool)sub.Tag)
            {
                titulo.Bounds = r;
                return;
            }
            if (altSub <= 0) altSub = EmPe() ? ALT_SUB_PE : ALT_SUB_DEITADO;
            titulo.Bounds = new Rectangle(r.X, r.Y, r.Width, r.Height - altSub);
            sub.Bounds = new Rectangle(r.X, r.Bottom - altSub, r.Width, altSub);
            sub.BringToFront();
        }

        // Os subtítulos em 2 grupos, como os títulos: os das páginas com a miniatura no canto
        // (mais estreitos) e os outros. Dentro de cada grupo, TODOS com o mesmo tamanho:
        // o maior em que cada um cabe numa linha OU em 2 linhas equilibradas.
        private void AjustarSubtitulos()
        {
            var estreitos = new System.Collections.Generic.List<Label>();
            var largos = new System.Collections.Generic.List<Label>();
            foreach (var par in _subtitulos)
            {
                Label sub = par.Value;
                if (!(sub.Tag is bool) || !(bool)sub.Tag || sub.Width < 150 || sub.Height < 20) continue;
                string umaLinha = sub.Text.Replace("\r", "").Replace("\n", " ");
                if (sub.Text != umaLinha) sub.Text = umaLinha;
                Label t = par.Key;
                bool comMiniatura = !EmPe()   // em pé os subtítulos usam a largura toda: um grupo só
                                    && (t == _lblGrafismo || t == lblTexto || t == lblAssinatura || t == _lblEmailTitulo);
                (comMiniatura ? estreitos : largos).Add(sub);
            }
            // O azul pode ir até ao MESMO TAMANHO do título vermelho da página (pedido do professor).
            // Se for comprido, parte em 2 linhas e fica só o pequeno que for preciso para caber.
            float maximo = EmPe() ? Math.Max(32F, lblModelo.Font.Size) : 20F;
            if (EmPe())
            {
                // em pé: CADA subtítulo com o maior tamanho que lhe cabe,
                // mas NUNCA maior do que o título vermelho da mesma página
                foreach (var par in _subtitulos)
                {
                    if (!largos.Contains(par.Value)) continue;
                    float doTitulo = Math.Max(24F, par.Key.Font.Size);
                    AjustarGrupoSubtitulos(new System.Collections.Generic.List<Label> { par.Value }, Math.Min(maximo, doTitulo));
                }
                return;
            }
            float grande = AjustarGrupoSubtitulos(largos, maximo);
            float maxEstreitos = EmPe() ? Math.Min(grande, Math.Max(32F, lblTexto.Font.Size)) : grande;
            AjustarGrupoSubtitulos(estreitos, maxEstreitos);
        }

        private float AjustarGrupoSubtitulos(System.Collections.Generic.List<Label> grupo, float maximo)
        {
            // como nos títulos: um subtítulo muito comprido (abaixo do PISO) fica pequeno sozinho
            // e não encolhe os outros do grupo
            float piso = EmPe() ? 30F : 12F;
            var melhor = new System.Collections.Generic.Dictionary<Label, float>();
            float comum = maximo;
            foreach (Label sub in grupo)
            {
                melhor[sub] = MelhorLetraSubtitulo(sub, maximo);
                if (melhor[sub] >= piso) comum = Math.Min(comum, melhor[sub]);
            }

            foreach (Label sub in grupo)
            {
                float tam = Math.Min(comum, melhor[sub]);
                if (!CabeNaCaixa(sub.Text, sub, tam)) sub.Text = PartirAoMeio(sub.Text, tam);
                TrocarLetra(sub, tam);
            }
            return comum;
        }

        // Maior letra em que o subtítulo cabe: numa linha, ou partido em 2 (prefere 1 linha)
        private float MelhorLetraSubtitulo(Label sub, float maximo)
        {
            string chave = "S|" + sub.Text + "|" + sub.Width + "|" + sub.Height + "|" + maximo;
            float guardado;
            if (_cacheLetras.TryGetValue(chave, out guardado)) return guardado;
            float resultado = MelhorLetraSubtituloCalcular(sub, maximo);
            _cacheLetras[chave] = resultado;
            return resultado;
        }

        private float MelhorLetraSubtituloCalcular(Label sub, float maximo)
        {
            float umaLinha = MaiorLetraQueCabe(sub.Text, sub, maximo);
            float duas = 10F;
            for (float t = maximo; t > 10F; t -= 1F)
                if (CabeNaCaixa(PartirAoMeio(sub.Text, t), sub, t)) { duas = t; break; }
            return umaLinha >= duas * 0.8F ? umaLinha : duas;
        }

        private bool CabeNaCaixa(string texto, Label caixa, float tamanho)
        {
            using (Font letra = Estilo.FonteTitulo(tamanho))
            {
                Size m = TextRenderer.MeasureText(texto, letra);
                return m.Width <= caixa.Width - 16 && m.Height <= caixa.Height;
            }
        }

        private float MaiorLetraQueCabe(string texto, Label caixa, float maximo)
        {
            for (float t = maximo; t > 10F; t -= 1F)
                if (CabeNaCaixa(texto, caixa, t)) return t;
            return 10F;
        }

        private float TamLetraTitulo()
        {
            return EmPe() ? 50F : TAM_LETRA_TITULO;   // em pé: TODOS os títulos com 50
        }

        // EM PÉ (totem): os botões de ação ficam GRANDES, para se verem e tocarem
        // de pé, a um metro do ecrã, sem ter de procurar.
        private const int ALT_BOTAO_PE = 120;
        private const float LETRA_BOTAO_PE = 24F;
        private const float LETRA_BOTAO = 15F;   // a mesma do CriarBotaoGrande

        // Muda a letra de vários botões de uma vez (só se o tamanho mudou)
        private void LetraBotoes(float tamanho, params Button[] botoes)
        {
            foreach (Button b in botoes)
            {
                if (b == null || Math.Abs(b.Font.Size - tamanho) < 0.1f) continue;
                Font antiga = b.Font;
                b.Font = new Font("Segoe UI", tamanho, FontStyle.Bold);
                antiga.Dispose();
            }
        }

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

        // QR Code com o servidor CrisHome (ver CrisHome.cs)
        private Label _lblQrEstado;          // "A preparar o seu QR Code..." por cima do quadrado branco
        private Label _lblQrInstrucao, _lblQrInstrucaoEn;   // "Leia o código QR com a câmara..." (PT + EN)
        private string _linkDescarga = "";   // o link que o servidor devolveu (envia-se só UMA vez)
        private bool _qrAEnviar = false;     // evita enviar duas vezes ao mesmo tempo

        // ============================================================
        //  CRIAR TUDO (chamado uma vez, no construtor)
        // ============================================================
        private void CriarPassosNovos()
        {
            CriarPassoGrafismo(); // passo Grafismo (FormAssistente.Grafismo.cs) – antes do EsconderAbas
            CriarPassoEmail();   // passo Email (FormAssistente.Email.cs) – tem de ser antes do EsconderAbas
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
                int tamanho = _soIcone.Contains(botao) ? TAM_ICONE_GRANDE : TAM_ICONE_BOTAO;
                botao.Image = Icones.Criar(icone, tamanho, botao.ForeColor);
                if (antiga != null) antiga.Dispose();
            }
        }

        // ------------------------------------------------------------
        //  ÍCONES nos botões (Teclado, Dedo, Reta, Inclinada, Limpar, Concluir)
        //  O dicionário guarda: botão -> nome do ícone (ver a classe Icones)
        // ------------------------------------------------------------
        private const int TAM_ICONE_BOTAO = 30;

        // Botões SÓ COM ÍCONE (sem texto): Limpar (lixo) e Concluir (visto), com ícone grande.
        // Toda a gente percebe um caixote do lixo e um "certo", em qualquer língua.
        private const int TAM_ICONE_GRANDE = 64;
        private readonly System.Collections.Generic.HashSet<Button> _soIcone =
            new System.Collections.Generic.HashSet<Button>();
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

                // EM PÉ: todos os títulos com o MESMO tamanho (ver AjustarTitulosEmPe)
                if (EmPe())
                {
                    AjustarTitulosEmPe();
                    AjustarSubtitulos();
                    return;
                }

                Label[] titulos = { lblIdioma, lblModelo, lblTexto, lblAssinatura,
                                    lblPrevisualizacao, lblExportar, _lblEmailTitulo, _lblGrafismo };
                foreach (Label titulo in titulos)
                    if (titulo != null) AjustarLetraTitulo(titulo);

                // "Escolha o idioma" e "Choose your language": as DUAS numa linha só
                // e do MESMO tamanho (o da frase mais comprida que ainda cabe)
                if (_lblIdiomaIngles != null)
                {
                    float tamanho = Math.Min(TamanhoNumaLinha(lblIdioma), TamanhoNumaLinha(_lblIdiomaIngles));
                    TrocarLetra(lblIdioma, tamanho);
                    TrocarLetra(_lblIdiomaIngles, tamanho);
                }
                AjustarSubtitulos();
            }));
        }

        // ------------------------------------------------------------
        //  EM PÉ: os títulos em DOIS tamanhos, sempre os mesmos:
        //   GRANDE -> páginas com o espaço todo livre em cima
        //             (Escolha o idioma + Choose your language, Escolha o modelo,
        //              Veja como está o seu lenço, Guarde o seu lenço, Obrigado pela visita!)
        //   MÉDIO  -> páginas com a miniatura do lenço no canto (o título tem menos largura)
        //             (Escolha o desenho, Escolha uma frase, Assine o seu lenço, Email)
        //  Em cada grupo:
        //  1. tira as quebras de linha antigas (o texto pode ter mudado de língua)
        //  2. procura o MAIOR tamanho em que TODOS os do grupo cabem
        //     (numa linha, ou em 2 linhas equilibradas se for comprido)
        //  3. aplica esse tamanho; quem cabe numa linha fica numa linha.
        //  O médio nunca fica maior do que o grande (para a ordem não se trocar).
        // ------------------------------------------------------------
        private const float TAM_TITULO_PE_MAX = 66F;   // o maior que um título pode ter em pé
        private const float TAM_TITULO_PE_PISO = 44F;  // abaixo disto já não se lê bem no totem

        private void AjustarTitulosEmPe()
        {
            Label[] grandes = { lblIdioma, lblModelo, lblPrevisualizacao, lblExportar };
            Label[] medios = { _lblGrafismo, lblTexto, lblAssinatura, _lblEmailTitulo };

            // "Choose your language" faz par com "Escolha o idioma": mesmo tamanho, SEMPRE numa linha
            Label ingles = (_lblIdiomaIngles != null && Idioma.Atual != "en" && _lblIdiomaIngles.Width >= 200)
                           ? _lblIdiomaIngles : null;

            float grande = AjustarGrupoTitulos(grandes, ingles, TAM_TITULO_PE_MAX);
            AjustarGrupoTitulos(medios, null, grande);

            // O ecrã final tem um título comprido só para ele ("Obrigado/a por criar...")
            if (_painelFim != null && _painelFim.Visible)
                AjustarGrupoTitulos(new Label[] { _lblFimTitulo }, null, 54F);
            if (_painelEquipa != null && _painelEquipa.Visible)
                AjustarGrupoTitulos(new Label[] { _lblEquipaTitulo }, null, 60F);

            // O PAR "Escolha o idioma" + "Choose your language": os dois SEMPRE numa linha
            // e do mesmo tamanho (o maior em que os dois cabem, sem passar o "grande")
            if (_lblIdiomaIngles != null && _lblIdiomaIngles.Width >= 100 && lblIdioma.Width >= 100)
            {
                string titulo = lblIdioma.Text.Replace("\r", "").Replace("\n", " ");
                if (lblIdioma.Text != titulo) lblIdioma.Text = titulo;
                float par = Math.Min(TamanhoNumaLinha(lblIdioma, grande), TamanhoNumaLinha(_lblIdiomaIngles, grande));
                TrocarLetra(lblIdioma, par);
                TrocarLetra(_lblIdiomaIngles, par);
            }
        }

        // Dá a TODOS os títulos do grupo o mesmo tamanho (o maior em que todos cabem)
        private float AjustarGrupoTitulos(Label[] titulos, Label numaLinha, float maximo)
        {
            var validos = new System.Collections.Generic.List<Label>();
            foreach (Label t in titulos)
            {
                // (uma aba que ainda não foi arrumada tem o título com a caixa pequenina: não conta)
                if (t == null || t.Width < 200 || t.Height < 80 || string.IsNullOrEmpty(t.Text)) continue;
                string umaLinha = t.Text.Replace("\r", "").Replace("\n", " ");
                if (t.Text != umaLinha) t.Text = umaLinha;
                validos.Add(t);
            }

            // O melhor tamanho de cada um
            var melhor = new System.Collections.Generic.Dictionary<Label, float>();
            foreach (Label t in validos) melhor[t] = MelhorTamanho(t, maximo);

            // O tamanho do grupo = o MAIS PEQUENO dos melhores...
            // ...MAS um título "teimoso" que só cabe com letra muito pequena (abaixo do PISO)
            // não pode encolher os outros todos: esse fica com o seu próprio tamanho.
            float comum = maximo;
            foreach (Label t in validos)
                if (melhor[t] >= TAM_TITULO_PE_PISO) comum = Math.Min(comum, melhor[t]);
            if (numaLinha != null)
                comum = Math.Min(comum, Math.Max(TamanhoNumaLinha(numaLinha, comum), TAM_TITULO_PE_PISO));

            foreach (Label t in validos)
            {
                float tamanho = Math.Min(comum, melhor[t]);
                if (!CabeNumaLinha(t.Text, t, tamanho)) t.Text = PartirAoMeio(t.Text, tamanho);   // no máximo 2 linhas
                TrocarLetra(t, tamanho);
            }
            return comum;
        }

        // ------------------------------------------------------------
        //  MEMÓRIA (cache) das medidas de letra.
        //  Medir texto é lento; antes media-se TUDO outra vez a cada mudança de página
        //  (dava a sensação de o programa estar pesado). Agora a 1.ª medida fica guardada
        //  e é "static": serve para todos os visitantes seguintes.
        // ------------------------------------------------------------
        private static readonly System.Collections.Generic.Dictionary<string, float> _cacheLetras =
            new System.Collections.Generic.Dictionary<string, float>();

        // O texto cabe numa linha só, com esta letra, dentro do título?
        private bool CabeNumaLinha(string texto, Label titulo, float tamanho)
        {
            using (Font letra = Estilo.FonteTitulo(tamanho))
            {
                Size medida = TextRenderer.MeasureText(texto, letra);
                return medida.Width <= titulo.Width - 20 && medida.Height <= titulo.Height - 6;
            }
        }

        // Maior letra (até "maximo") em que o título cabe: numa linha OU em 2 equilibradas
        private float MelhorTamanho(Label titulo, float maximo)
        {
            string chave = "M|" + titulo.Text + "|" + titulo.Width + "|" + titulo.Height + "|" + maximo;
            float guardado;
            if (_cacheLetras.TryGetValue(chave, out guardado)) return guardado;
            float resultado = MelhorTamanhoCalcular(titulo, maximo);
            _cacheLetras[chave] = resultado;
            return resultado;
        }

        private float MelhorTamanhoCalcular(Label titulo, float maximo)
        {
            // maior letra numa linha e maior letra em 2 linhas
            float umaLinha = TamanhoNumaLinha(titulo, maximo);
            float duasLinhas = 18F;
            for (float tamanho = maximo; tamanho > 18F; tamanho -= 2F)
            {
                using (Font letra = Estilo.FonteTitulo(tamanho))
                {
                    Size duas = TextRenderer.MeasureText(PartirAoMeio(titulo.Text, tamanho), letra);
                    if (duas.Width <= titulo.Width - 20 && duas.Height <= titulo.Height - 6) { duasLinhas = tamanho; break; }
                }
            }
            // PREFERE uma linha: só parte em 2 se assim a letra ficar MUITO maior
            // ("Escolha o idioma" fica numa linha; "Escreva o seu email para receber o postal" parte)
            return (umaLinha >= duasLinhas * 0.8F) ? umaLinha : duasLinhas;
        }

        // Parte o texto em DUAS linhas no espaço entre palavras que deixa as duas
        // metades com a largura mais parecida (funciona em qualquer língua).
        // Ex.: "Escreva o seu email para receber o postal"
        //   -> "Escreva o seu email" + "para receber o postal"
        private string PartirAoMeio(string texto, float tamanho)
        {
            string[] palavras = texto.Split(' ');
            if (palavras.Length < 2) return texto;

            string melhor = texto;
            int menorDiferenca = int.MaxValue;
            using (Font letra = Estilo.FonteTitulo(tamanho))
            {
                for (int i = 1; i < palavras.Length; i++)
                {
                    string cima = string.Join(" ", palavras, 0, i);
                    string baixo = string.Join(" ", palavras, i, palavras.Length - i);
                    int diferenca = Math.Abs(TextRenderer.MeasureText(cima, letra).Width
                                           - TextRenderer.MeasureText(baixo, letra).Width);
                    if (diferenca < menorDiferenca)
                    {
                        menorDiferenca = diferenca;
                        melhor = cima + "\n" + baixo;
                    }
                }
            }
            return melhor;
        }

        // Maior tamanho de letra (até ao máximo dos títulos) em que o texto cabe numa linha
        private float TamanhoNumaLinha(Label titulo, float maximo = 0F)
        {
            if (maximo <= 0F) maximo = TamLetraTitulo();
            string chave = "1|" + titulo.Text + "|" + titulo.Width + "|" + titulo.Height + "|" + maximo;
            float guardado;
            if (_cacheLetras.TryGetValue(chave, out guardado)) return guardado;
            float resultado = TamanhoNumaLinhaCalcular(titulo, maximo);
            _cacheLetras[chave] = resultado;
            return resultado;
        }

        private float TamanhoNumaLinhaCalcular(Label titulo, float maximo)
        {
            float tamanho = maximo;
            while (tamanho > 18F)
            {
                using (Font teste = Estilo.FonteTitulo(tamanho))
                {
                    Size medida = TextRenderer.MeasureText(titulo.Text, teste);
                    if (medida.Width <= titulo.Width - 20 && medida.Height <= titulo.Height - 6) break;
                }
                tamanho -= 2F;
            }
            return tamanho;
        }

        private void TrocarLetra(Label titulo, float tamanho)
        {
            if (Math.Abs(titulo.Font.Size - tamanho) < 0.1f) return;
            Font antiga = titulo.Font;
            titulo.Font = Estilo.FonteTitulo(tamanho);
            antiga.Dispose();
        }

        // Títulos grandes, mas SEMPRE numa só linha:
        // começa no tamanho máximo e vai diminuindo até o texto caber na largura.
        // (Ex.: "Escolha o idioma" fica grande; "Quer receber o postal por email?" encolhe um pouco.)
        // "maximo" = tamanho de partida (sem valor: o dos títulos, ver TamLetraTitulo)
        private void AjustarLetraTitulo(Label titulo, float maximo = 0F)
        {
            // EM PÉ quem manda é o tamanho COMUM a todos os títulos
            if (EmPe())
            {
                PedirAjusteTitulos();
                return;
            }
            if (titulo.Width < 50 || string.IsNullOrEmpty(titulo.Text)) return;
            if (maximo <= 0F) maximo = TamLetraTitulo();

            // EM PÉ a faixa do título é estreita mas alta.
            // 1.º tenta numa LINHA SÓ (pode encolher até 10 pontos);
            // se mesmo assim não couber (títulos compridos), parte em 2 linhas EQUILIBRADAS:
            //     "Escreva o seu email"
            //     "para receber o postal"
            bool variasLinhas = false;
            if (EmPe())
            {
                // tira a quebra de uma vez anterior (o texto pode ter mudado de língua)
                string texto = titulo.Text.Replace("\r", "").Replace("\n", " ");
                if (titulo.Text != texto) titulo.Text = texto;

                float umaLinha = TamanhoNumaLinha(titulo, maximo);
                if (umaLinha >= maximo - 10F)
                {
                    TrocarLetra(titulo, umaLinha);
                    return;
                }

                titulo.Text = PartirAoMeio(texto, maximo);
                variasLinhas = true;
            }

            float tamanho = maximo;
            while (tamanho > 18F)
            {
                using (Font teste = Estilo.FonteTitulo(tamanho))
                {
                    if (variasLinhas)
                    {
                        // o texto já tem a quebra (\n): mede as 2 linhas tal como estão
                        Size medida = TextRenderer.MeasureText(titulo.Text, teste);
                        if (medida.Width <= titulo.Width - 20 && medida.Height <= titulo.Height - 6) break;
                    }
                    else
                    {
                        Size medida = TextRenderer.MeasureText(titulo.Text, teste);
                        if (medida.Width <= titulo.Width - 20 && medida.Height <= titulo.Height - 6) break;   // folga para as "pernas" das letras
                    }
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

        // ECRÃ EM PÉ (vertical, como o totem da feira) ou DEITADO (horizontal)?
        // O programa funciona nos dois: cada passo pergunta isto para se arrumar.
        private bool EmPe()
        {
            return ClientSize.Height > ClientSize.Width;
        }

        // Tamanho da miniatura do canto (acompanha o tamanho do ecrã)
        //   deitado 1920x1080 -> 270 px (um quarto da ALTURA)
        //   em pé   1080x1920 -> 270 px (um quarto da LARGURA)
        private int TamanhoMiniatura()
        {
            int menorLado = Math.Min(ClientSize.Width, ClientSize.Height);
            // em pé um pouco mais pequena, para o título ao lado ter mais largura
            return Math.Max(150, Math.Min(300, EmPe() ? menorLado / 5 : menorLado / 4));
        }

        // Devolve a área onde o conteúdo da aba pode ficar.
        //   DEITADO: a miniatura está no canto direito, por isso deixamos a mesma
        //            margem dos DOIS lados, para o conteúdo continuar centrado.
        //   EM PÉ:   a largura é pouca, por isso a miniatura fica numa faixa EM CIMA
        //            e o conteúdo usa a largura toda, por baixo dela.
        private Rectangle AreaUtil(TabPage aba, bool temMiniatura)
        {
            Rectangle r = aba.ClientRectangle;

            if (EmPe())
            {
                // o MEIO: entre a faixa do título (em cima) e a das figuras de baixo
                int topo = AltFaixaCima(aba, temMiniatura) + 10;
                int baixo = AltFaixaBaixo(aba) + 10;
                return new Rectangle(r.X + 20, r.Y + topo,
                                     Math.Max(50, r.Width - 40),
                                     Math.Max(50, r.Height - topo - baixo));
            }

            int lateral = temMiniatura ? TamanhoMiniatura() + 20 : 20;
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
                    // 3 x 3 (ver ArrumarGrelhaBandeiras)
                    ArrumarGrelhaBandeiras(grelha as TableLayoutPanel);

                    // Um BLOCO centrado na vertical, com o mesmo espaço dos dois lados:
                    //        Escolha o seu idioma      (vermelho)
                    //        Choose your language      (azul)
                    //        [ bandeiras 3 x 3 ]
                    int altTit = ALT_TITULO;
                    const int espaco = 4;
                    int bloco = altTit + espaco + grelha.Height + espaco + altTit;
                    int topo = Math.Max(0, (painel.ClientSize.Height - bloco) / 2);
                    int cima = topo + 2 * altTit + espaco;   // onde começam as bandeiras (por baixo dos 2 títulos)

                    // EM PÉ: título e, logo por baixo, "Choose your language" na faixa de cima;
                    // as bandeiras centradas no meio
                    Rectangle zonaCima = Rectangle.Empty, zonaBaixo = Rectangle.Empty;
                    if (EmPe())
                    {
                        zonaCima = ZonaEntreFiguras(tabIdioma, false, false);
                        zonaBaixo = ZonaEntreFiguras(tabIdioma, false, true);
                        int meioTopo = zonaCima.Bottom - painel.Top;
                        int meioAlt = (zonaBaixo.Top - painel.Top) - meioTopo;
                        cima = meioTopo + Math.Max(0, (meioAlt - grelha.Height) / 2);
                    }

                    // horizontal: se o ecrã for mais largo que o máximo,
                    // a sobra é dividida igualmente pelos dois lados
                    int sobraLargura = painel.ClientSize.Width - LARGURA_MAX_BANDEIRAS;
                    int lado = Math.Max(0, sobraLargura / 2);

                    painel.Padding = new Padding(lado, cima, lado, 0);

                    // Os dois títulos (posição dentro da aba, por cima do painel)
                    int x = painel.Left + lado;
                    int largura = painel.ClientSize.Width - 2 * lado;
                    // "Choose your language" fica LOGO POR BAIXO de "Escolha o seu idioma" (pedido das clientes)
                    if (EmPe())
                    {
                        lblIdioma.SetBounds(zonaCima.X, zonaCima.Y, zonaCima.Width, zonaCima.Height - ALT_SUB_PE);
                        _lblIdiomaIngles.SetBounds(zonaCima.X, zonaCima.Bottom - ALT_SUB_PE, zonaCima.Width, ALT_SUB_PE);
                    }
                    else
                    {
                        lblIdioma.SetBounds(x, painel.Top + topo, largura, altTit);
                        _lblIdiomaIngles.SetBounds(x, painel.Top + topo + altTit, largura, altTit);
                    }
                    PedirAjusteTitulos();
                };
            }
        }

        // Arruma a grelha das bandeiras: com 9 bandeiras fica 3 x 3 (deitado e em pé).
        // Regra geral: o número de colunas é a raiz quadrada arredondada para cima
        // (9 -> 3, 10 a 16 -> 4); em pé, no máximo 3 colunas (o ecrã é estreito).
        // Só mexe quando a forma muda (não a cada redimensionar).
        private void ArrumarGrelhaBandeiras(TableLayoutPanel grelha)
        {
            if (grelha == null || _botoesIdioma == null) return;

            int colunas = (int)Math.Ceiling(Math.Sqrt(_botoesIdioma.Length));
            if (EmPe()) colunas = Math.Min(colunas, 3);
            if (grelha.ColumnCount == colunas && grelha.ColumnStyles.Count == colunas) return;

            int linhas = (_botoesIdioma.Length + colunas - 1) / colunas;   // 10 bandeiras / 2 = 5 linhas

            grelha.SuspendLayout();
            grelha.Controls.Clear();
            grelha.ColumnStyles.Clear();
            grelha.RowStyles.Clear();
            grelha.ColumnCount = colunas;
            grelha.RowCount = linhas;

            for (int c = 0; c < colunas; c++)
                grelha.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / colunas));
            for (int l = 0; l < linhas; l++)
                grelha.RowStyles.Add(new RowStyle(SizeType.Absolute, AltFila));

            for (int i = 0; i < _botoesIdioma.Length; i++)
                grelha.Controls.Add(_botoesIdioma[i], i % colunas, i / colunas);

            grelha.Height = AltFila * linhas;
            grelha.ResumeLayout();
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

            // Aparece depois do Modelo, mas NÃO onde o lenço já está em grande
            // (Pré-visualização e Exportar): seria o mesmo lenço repetido.
            _miniatura.Visible = _postal.ModeloEscolhido
                                 && tabPassos.SelectedIndex > PASSO_MODELO
                                 && tabPassos.SelectedIndex != PASSO_PREVISUALIZACAO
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
            PosicionarPassoGrafismo();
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
                exemplo.RiscoIndice = i;   // cada modelo com um risco diferente (não 4 pássaros)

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
            int altTitulo = AltTitulo();
            const int espaco = 24;

            // o maior cartão quadrado que cabe 2 vezes na largura e na altura
            int lado = Math.Min((area.Width - espaco) / 2, (area.Height - altTitulo - espaco) / 2);
            lado = Math.Max(80, lado);

            int largBloco = 2 * lado + espaco;
            int altBloco = altTitulo + 2 * lado + espaco;
            int x0 = area.X + (area.Width - largBloco) / 2;
            int y0 = area.Y + Math.Max(0, (area.Height - altBloco) / 2);

            PosicionarTitulo(lblModelo, tabModelo, false, new Rectangle(area.X, y0, area.Width, altTitulo));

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
            RedesenharCartoesGrafismo();   // os grafismos aparecem no modelo escolhido

            // Avança sozinho para o passo seguinte: escolher o grafismo
            IrParaPasso(PASSO_GRAFISMO);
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
            _soIcone.Add(_btnLimpar);     // só o caixote do lixo, grande
            _soIcone.Add(_btnConcluir);   // só o visto, grande
            // Sem texto, o ícone fica no MEIO do botão
            // ("Overlay" = imagem e texto no mesmo sítio; o PorIcone punha o ícone à esquerda do texto)
            foreach (Button b in new[] { _btnLimpar, _btnConcluir })
            {
                b.TextImageRelation = TextImageRelation.Overlay;
                b.ImageAlign = ContentAlignment.MiddleCenter;
                b.Padding = Padding.Empty;
            }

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

            // Reta/Inclinada saíram (pedido do professor): a assinatura fica sempre reta.
            // Os botões continuam criados (o código ainda os usa), só não aparecem.
            _btnReta.Visible = false;
            _btnInclinada.Visible = false;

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

            int altTitulo = AltTitulo();
            int altBotao = EmPe() ? ALT_BOTAO_PE : 72;   // em pé: botões grandes
            const int altAviso = 32;
            // EM PÉ: o subtítulo azul (inglês) sai da faixa de cima e fica numa linha própria,
            // a toda a largura, por cima dos botões Teclado/Dedo (mais arrumado e com letra maior)
            const int altSubBaixo = 0;   // (o subtítulo azul está na faixa de baixo, como nas outras abas)
            LetraBotoes(EmPe() ? LETRA_BOTAO_PE : LETRA_BOTAO, _btnLimpar, _btnConcluir);
            // (Teclado, Dedo, Reta e Inclinada: a letra é acertada no fim, ver LetraQueCabe)
            const int espaco = 12;

            // a zona de escrita fica com o espaço que sobra
            int altEscrita = area.Height - altTitulo - altSubBaixo - 2 * altBotao - altAviso - 4 * espaco;
            // Em pé sobra muita altura: sem limite, as teclas ficavam compridas como palitos.
            // Limite: a zona de escrita nunca é mais alta do que 3/4 da largura.
            altEscrita = Math.Max(160, Math.Min(altEscrita, largura * 3 / 4));

            int altTotal = altTitulo + altSubBaixo + 2 * altBotao + altAviso + altEscrita + 4 * espaco;
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            // título
            PosicionarTitulo(lblAssinatura, tabAssinatura, true, new Rectangle(x, y, largura, altTitulo));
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

            // Limpar e Concluir: metade da largura cada (Reta/Inclinada saíram)
            int meiaLarg = (largura - espaco) / 2;
            _btnLimpar.SetBounds(x, y, meiaLarg, altBotao);
            _btnConcluir.SetBounds(x + meiaLarg + espaco, y, meiaLarg, altBotao);

            // "Escrever com o dedo" (ou "Mit dem Finger schreiben"...) tem de caber na largura
            // (com o inglês por baixo, são 2 linhas: conta a mais comprida)
            float letra = EmPe() ? LETRA_BOTAO_PE : LETRA_BOTAO;
            LetraBotoes(LetraQueCabe(letra, _btnTeclado, _btnDedo), _btnTeclado, _btnDedo);
        }

        // Maior letra (até "maximo") em que o texto de TODOS estes botões cabe numa linha,
        // contando com o ícone ao lado do texto
        private float LetraQueCabe(float maximo, params Button[] botoes)
        {
            float tamanho = maximo;
            foreach (Button b in botoes)
            {
                if (b.Width < 40 || string.IsNullOrEmpty(b.Text)) continue;
                int icone = b.Image != null ? b.Image.Width + 12 : 0;
                while (tamanho > 10F)
                {
                    using (Font f = new Font("Segoe UI", tamanho, FontStyle.Bold))
                    {
                        int largura = TextRenderer.MeasureText(b.Text, f).Width + icone + 28;
                        if (largura <= b.Width) break;
                    }
                    tamanho -= 1F;
                }
            }
            return tamanho;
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

            // Texto por cima do quadrado branco enquanto o QR não está pronto
            _lblQrEstado = new Label();
            _lblQrEstado.Dock = DockStyle.Fill;
            _lblQrEstado.TextAlign = ContentAlignment.MiddleCenter;
            _lblQrEstado.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _lblQrEstado.ForeColor = Estilo.Vermelho;
            _lblQrEstado.BackColor = Color.Transparent;
            _lblQrEstado.Padding = new Padding(20);
            _lblQrEstado.Visible = false;
            _pictureBoxQrcode.Controls.Add(_lblQrEstado);

            // se o envio falhar, tocar no quadrado branco tenta outra vez
            _pictureBoxQrcode.Click += TentarQrDeNovo;
            _lblQrEstado.Click += TentarQrDeNovo;

            // Instrução para quem não sabe o que fazer com um QR Code (PT em cima, EN em baixo, a azul)
            _lblQrInstrucao = new Label();
            _lblQrInstrucao.AutoSize = false;
            _lblQrInstrucao.TextAlign = ContentAlignment.MiddleCenter;
            _lblQrInstrucao.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _lblQrInstrucao.ForeColor = Estilo.Vermelho;
            _lblQrInstrucao.BackColor = Color.Transparent;
            _lblQrInstrucaoEn = new Label();
            _lblQrInstrucaoEn.AutoSize = false;
            _lblQrInstrucaoEn.TextAlign = ContentAlignment.TopCenter;
            _lblQrInstrucaoEn.Font = new Font("Segoe UI", 16F, FontStyle.Italic);
            _lblQrInstrucaoEn.ForeColor = Estilo.AzulTexto;
            _lblQrInstrucaoEn.BackColor = Color.Transparent;
            tabExportar.Controls.Add(_lblQrInstrucao);
            tabExportar.Controls.Add(_lblQrInstrucaoEn);

            // Botão para gerar o QR Code.
            // ESCONDIDO: o QR Code agora é gerado SOZINHO ao entrar neste passo
            // (ver IrParaPasso). O botão continua a existir só para guardar o lugar
            // onde fica o "Terminar" (ver PosicionarBotaoTerminar).
            _btnGerarQrcode = CriarBotaoGrande();
            // (o texto vem do Idioma.cs: "btn_gerar_qr", ver AplicarIdiomaPassos)
            _btnGerarQrcode.Click += BtnGerarQrcode_Click;
            _btnGerarQrcode.Visible = false;
            tabExportar.Controls.Add(_btnGerarQrcode);

            tabExportar.Resize += (s, e) => PosicionarPassoExportar();
        }
        private void PosicionarPassoPrevisualizacao()
        {
            if (_lencoPrevisualizacao == null) return;

            // Sem miniatura nesta aba: o lenço grande usa a página toda, centrado
            // (para avançar, a seta direita mostra "OK": ver DesenharSeta)
            Rectangle area = AreaUtil(tabPrevisualizacao, false);
            int altTitulo = AltTitulo();
            const int margemBaixo = 16;   // a sombra do lenço não encosta à borda

            // O botão OK (à direita) é maior do que a seta e entra um pouco na aba:
            // deixamos essa folga dos DOIS lados, para o lenço não ficar por baixo dele
            const int folgaOk = 70;
            area.Inflate(-folgaOk, 0);

            int lado = Math.Max(100, Math.Min(area.Width, area.Height - altTitulo - margemBaixo));
            int y = area.Y + Math.Max(0, (area.Height - altTitulo - lado) / 2);

            PosicionarTitulo(lblPrevisualizacao, tabPrevisualizacao, false, new Rectangle(area.X, y, area.Width, altTitulo));
            _lencoPrevisualizacao.SetBounds(area.X + (area.Width - lado) / 2, y + altTitulo, lado, lado);
        }

        private void BtnGerarQrcode_Click(object sender, EventArgs e)
        {
            GerarQrCode();
        }

        // Gera o QR Code. Chamado AUTOMATICAMENTE quando o visitante chega ao passo final.
        //
        // 1) Envia o postal para o servidor CrisHome (CrisHome.cs) e recebe o LINK de descarga
        // 2) Põe esse link dentro do QR Code -> o visitante lê com o telemóvel e descarrega o lenço
        //
        // "async void": o envio demora uns segundos; enquanto isso a janela continua a responder
        // e aparece "A preparar o seu QR Code...". O envio é feito só UMA vez por visitante.
        private async void GerarQrCode()
        {
            // Sem a chave no Email.secreto.config, ou no modo prints (TirarPrints.bat):
            // QR provisório, sem enviar nada para o servidor
            if (!CrisHome.Configurado() || _modoPrints)
            {
                MostrarQr(" ");
                return;
            }

            // Já temos o link (o visitante voltou atrás e veio outra vez): não se envia de novo
            if (_linkDescarga.Length > 0)
            {
                MostrarQr(_linkDescarga);
                return;
            }

            if (_qrAEnviar) return;   // já está a enviar
            _qrAEnviar = true;

            MostrarEstadoQr(Idioma.T("qr_a_preparar"));
            try
            {
                _linkDescarga = await CrisHome.Enviar(_postal);
                if (IsDisposed) return;   // o visitante saiu entretanto
                MostrarQr(_linkDescarga);
            }
            catch (Exception ex)
            {
                // Sem internet, servidor em baixo, chave errada... a aplicação NÃO rebenta:
                // mostra um aviso no sítio do QR e o motivo EXATO fica no ficheiro erros.log
                // (junto do programa), para a equipa perceber o que aconteceu.
                RegistarErro("CrisHome", ex);
                _qrFalhou = true;
                if (!IsDisposed) MostrarEstadoQr(Idioma.T("qr_erro") + "\n\n" + Idioma.T("qr_tentar"));
            }
            finally
            {
                _qrAEnviar = false;
            }
        }

        // Deu erro? Tocar no quadrado branco tenta outra vez (ex.: a internet voltou)
        private bool _qrFalhou = false;
        private void TentarQrDeNovo(object sender, EventArgs e)
        {
            if (!_qrFalhou || _qrAEnviar) return;
            _qrFalhou = false;
            GerarQrCode();
        }

        // Escreve o erro completo (com as causas "por dentro") no ficheiro erros.log
        public static void RegistarErro(string onde, Exception ex)
        {
            try
            {
                string texto = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  [" + onde + "]";
                for (Exception e = ex; e != null; e = e.InnerException)
                    texto += "\r\n    " + e.GetType().Name + ": " + e.Message;
                System.IO.File.AppendAllText(
                    System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "erros.log"),
                    texto + "\r\n");
            }
            catch (Exception) { }   // se nem o log der, paciência: o programa continua
        }

        // Põe o QR Code com este texto (o link) no quadrado branco
        private void MostrarQr(string texto)
        {
            try
            {
                Bitmap novoQr = QRcode.Gerar(texto);
                Image anterior = _pictureBoxQrcode.Image;
                _pictureBoxQrcode.Image = novoQr;
                _pictureBoxQrcode.Visible = true;
                _lblQrEstado.Visible = false;
                if (anterior != null) anterior.Dispose();
                PosicionarPassoExportar();
            }
            catch (Exception ex)
            {
                RegistarErro("QR Code", ex);
                MostrarEstadoQr(Idioma.T("qr_erro"));
            }
        }

        // Tira o QR e escreve uma mensagem no quadrado branco
        private void MostrarEstadoQr(string mensagem)
        {
            Image anterior = _pictureBoxQrcode.Image;
            _pictureBoxQrcode.Image = null;
            if (anterior != null) anterior.Dispose();
            _lblQrEstado.Text = mensagem;
            _lblQrEstado.Visible = true;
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

            if (EmPe())
            {
                PosicionarPassoExportarEmPe();
                return;
            }

            Rectangle area = AreaUtil(tabExportar, true);
            int altTitulo = AltTitulo();
            int margem = 20;
            int altInstr = AltInstrucaoQr(false);
            int ladoPequeno = Math.Max(120, Math.Min(220, area.Width / 4));    // lenço
            int ladoGrande = Math.Max(100, Math.Min(area.Height - altTitulo - altInstr - 90,
                                                    area.Width - ladoPequeno - 3 * margem));   // QR Code
            int topo = area.Y + altTitulo;
            int totalLargura = ladoGrande + margem + ladoPequeno;
            int xInicio = area.X + Math.Max(0, (area.Width - totalLargura) / 2);

            int yGrande = topo + Math.Max(0, (area.Height - altTitulo - ladoGrande - 60) / 2);

            // Título centrado por cima do QR Code (mesma largura e logo acima dele)
            PosicionarTituloComSubtitulo(lblExportar, new Rectangle(xInicio - 60, Math.Max(area.Y, yGrande - altTitulo), ladoGrande + 120, altTitulo));
            _pictureBoxQrcode.SetBounds(xInicio, yGrande, ladoGrande, ladoGrande);
            PosicionarInstrucaoQr(new Rectangle(xInicio - 60, yGrande + ladoGrande + 8, ladoGrande + 120, altInstr), false);

            // Coluna da direita: lenço pequeno e, por baixo, os botões
            int xDireita = xInicio + ladoGrande + margem;
            _lencoExportar.SetBounds(xDireita, yGrande, ladoPequeno, ladoPequeno);
            // Botão mais alto: o texto cabe em 2 linhas nos idiomas com palavras compridas
            _btnGerarQrcode.SetBounds(xDireita - 10, yGrande + ladoPequeno + 20, ladoPequeno + 20, 84);
        }

        // Altura da instrução do QR (PT + EN por baixo; só PT quando a língua é o inglês)
        private int AltInstrucaoQr(bool emPe)
        {
            bool comIngles = Idioma.MostrarIngles("qr_instrucao");
            if (emPe) return comIngles ? 190 : 90;   // com o inglês maior, cabem 2 linhas de cada
            return comIngles ? 74 : 44;
        }

        private void PosicionarInstrucaoQr(Rectangle r, bool emPe)
        {
            if (_lblQrInstrucao == null) return;
            bool comIngles = Idioma.MostrarIngles("qr_instrucao");
            _lblQrInstrucao.Text = Idioma.T("qr_instrucao");
            _lblQrInstrucaoEn.Text = Idioma.TIngles("qr_instrucao");
            _lblQrInstrucaoEn.Visible = comIngles;

            // letra: em pé maior (lê-se a 1 metro); a frase pode partir em 2 linhas
            float letraPt = emPe ? 22F : 13F, letraEn = emPe ? 21F : 12F;   // inglês quase do tamanho do PT
            if (Math.Abs(_lblQrInstrucao.Font.Size - letraPt) > 0.1f)
                _lblQrInstrucao.Font = new Font("Segoe UI", letraPt, FontStyle.Bold);
            if (Math.Abs(_lblQrInstrucaoEn.Font.Size - letraEn) > 0.1f)
                _lblQrInstrucaoEn.Font = new Font("Segoe UI", letraEn, FontStyle.Italic);

            int largura = Math.Min(r.Width, emPe ? 900 : r.Width);
            int x = r.X + (r.Width - largura) / 2;
            int altPt = comIngles ? r.Height * 52 / 100 : r.Height;
            _lblQrInstrucao.SetBounds(x, r.Y, largura, altPt);
            _lblQrInstrucaoEn.SetBounds(x, r.Y + altPt, largura, r.Height - altPt);
        }

        // Exportar EM PÉ: tudo empilhado e centrado
        //
        //              Título
        //        [                ]
        //        [    QR Code     ]
        //        [                ]
        //     [lenço]   [Gerar QR]
        //               [Terminar]
        private void PosicionarPassoExportarEmPe()
        {
            Rectangle area = AreaUtil(tabExportar, false);
            int altTitulo = AltTitulo();
            const int margem = 24;

            int ladoPequeno = Math.Max(160, Math.Min(280, area.Width / 3));   // lenço
            // Terminar visível, mas não exagerado (pedido na reunião: um pouco mais pequeno).
            // Fica ao lado do lenço, centrado na altura dele.
            int altBotao = ladoPequeno * 58 / 100;
            int largBotao = Math.Min(area.Width - ladoPequeno - margem, 400);
            LetraBotoes(26F, _btnTerminar);
            int altLinhaBaixo = Math.Max(ladoPequeno, altBotao);   // lenço ao lado do Terminar

            // Instrução "Leia o código QR..." por cima do QR Code
            int altInstr = AltInstrucaoQr(true);

            // QR Code: o maior quadrado que cabe, deixando espaço para a linha de baixo
            int ladoGrande = Math.Min(area.Width * 80 / 100,
                                      area.Height - altTitulo - altInstr - 2 * margem - altLinhaBaixo);
            ladoGrande = Math.Max(150, ladoGrande);

            int altTotal = altTitulo + altInstr + margem + ladoGrande + margem + altLinhaBaixo;
            int y = area.Y + Math.Max(0, (area.Height - altTotal) / 2);

            PosicionarTitulo(lblExportar, tabExportar, false, new Rectangle(area.X, y, area.Width, altTitulo));
            y += altTitulo;

            PosicionarInstrucaoQr(new Rectangle(area.X, y, area.Width, altInstr), true);
            y += altInstr + margem;

            _pictureBoxQrcode.SetBounds(area.X + (area.Width - ladoGrande) / 2, y, ladoGrande, ladoGrande);
            y += ladoGrande + margem;

            // Linha de baixo centrada: lenço à esquerda, botões à direita
            int largLinha = ladoPequeno + margem + largBotao;
            int x = area.X + (area.Width - largLinha) / 2;
            _lencoExportar.SetBounds(x, y, ladoPequeno, ladoPequeno);
            // (o botão Terminar fica no lugar deste: ver PosicionarBotaoTerminar)
            _btnGerarQrcode.SetBounds(x + ladoPequeno + margem, y + (ladoPequeno - altBotao) / 2, largBotao, altBotao);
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
                case PASSO_GRAFISMO: return _postal.GrafismoIndice >= 0 || Grafismos.QuantasOpcoes() == 0;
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
            AplicarIdiomaGrafismo(); // título do passo Grafismo
            AplicarIdiomaFim();     // botão Terminar e ecrã final
            PosicionarPassosNovos(); // títulos + subtítulos em inglês (em inglês não há subtítulo: muda o espaço)

            tabAssinatura.Text = Idioma.T("aba_assinatura");
            lblAssinatura.Text = Idioma.T("lbl_assinatura");

            // Os 4 modelos ficam SÓ com o lenço (sem "Quadrado / Figura em cima"):
            // o desenho já mostra a forma e onde fica a figura
            for (int i = 0; i < _cartoesModelo.Length; i++)
                _cartoesModelo[i].Legenda = "";

            _btnTeclado.Text = Idioma.Comando("assin_teclado", true);
            _btnDedo.Text = Idioma.Comando("assin_dedo", true);
            _btnReta.Text = Idioma.T("assin_reta");
            _btnInclinada.Text = Idioma.T("assin_inclinada");
            _btnLimpar.Text = "";      // só ícone (ver _soIcone)
            _btnConcluir.Text = "";
            _btnGerarQrcode.Text = Idioma.Comando("btn_gerar_qr");
            _areaDesenho.Dica = Idioma.T("assin_dica_dedo");
            _teclado.AtualizarTextos(Idioma.Comando("tecla_espaco"), Idioma.T("tecla_apagar"));
            if (_lblAviso.Visible) _lblAviso.Text = Idioma.T("assin_vazia");
        }
    }
}
