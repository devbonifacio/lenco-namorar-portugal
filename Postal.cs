using System.Collections.Generic;
using System.Drawing;

namespace LencoDosNamorados
{
    // Formato do lenço
    public enum FormatoLenco
    {
        Quadrado,
        Losango
    }

    // Onde fica a figura (coração e flores) dentro do lenço
    public enum PosicaoFigura
    {
        Cima,
        Baixo
    }

    // Guarda TODAS as escolhas do visitante, passo a passo.
    // Há só um Postal por visita (fica dentro do FormAssistente).
    public class Postal
    {
        // ---------- Passo 1: idioma ----------
        public string Idioma { get; set; } = "pt";

        // ---------- Passo 2: modelo ----------
        // Os 4 modelos são as combinações de Formato x PosicaoFigura
        public bool ModeloEscolhido { get; set; } = false;
        public FormatoLenco Formato { get; set; } = FormatoLenco.Quadrado;
        public PosicaoFigura Figura { get; set; } = PosicaoFigura.Cima;

        // Número do modelo (0 a 3), útil para guardar ou enviar:
        // 0 = Quadrado/cima, 1 = Quadrado/baixo, 2 = Losango/cima, 3 = Losango/baixo
        public int Modelo
        {
            get
            {
                int numero = (Formato == FormatoLenco.Losango) ? 2 : 0;
                if (Figura == PosicaoFigura.Baixo) numero += 1;
                return numero;
            }
        }

        // ---------- Passo 3: frase ----------
        public string Frase { get; set; } = "";

        // Autor da frase escolhida (só aparece no botão de escolha; no lenço vai apenas a frase)
        public string Autor { get; set; } = "";

        // Número da frase escolhida (-1 = nenhuma ainda).
        // Serve para traduzir a frase se o visitante mudar de idioma.
        public int FraseIndice { get; set; } = -1;

        // ---------- Passo 4: assinatura ----------
        // A assinatura pode vir do teclado (texto) OU do dedo (traços).
        public bool AssinaturaFeita { get; set; } = false;
        public bool AssinaturaComDedo { get; set; } = false;

        // Texto escrito no teclado virtual
        public string AssinaturaTexto { get; set; } = "";

        // Traços desenhados com o dedo. Cada traço é uma lista de pontos.
        // Os pontos estão "normalizados": X e Y entre 0 e 1,
        // assim a assinatura cabe em qualquer tamanho de lenço.
        public List<List<PointF>> AssinaturaTracos { get; set; } = new List<List<PointF>>();

        // false = reta, true = inclinada
        public bool AssinaturaInclinada { get; set; } = false;

        // Há alguma coisa escrita/desenhada? (usado para mostrar a assinatura
        // no lenço AO VIVO, enquanto o visitante ainda está a escrever)
        public bool TemAssinatura
        {
            get
            {
                if (AssinaturaComDedo) return AssinaturaTracos.Count > 0;
                return AssinaturaTexto.Trim().Length > 0;
            }
        }

        // ---------- Passo Email (obrigatório) ----------
        // Email do visitante, guardado quando toca em "Enviar" com um email válido.
        // Vazio = ainda não confirmou o email (a seta direita não aparece).
        public string Email { get; set; } = "";

        // ---------- Passo Grafismo ----------
        // Número do grafismo escolhido (imagem da pasta Grafismos\Opcoes).
        // -1 = ainda não escolheu (o lenço mostra a figura de origem, o coração com flores).
        public int GrafismoIndice { get; set; } = -1;

        // Antes de escolher o grafismo, o lenço mostra o "risco" clarinho de uma figura.
        // Qual? A opção com este número (nos cartões dos Modelos cada um usa uma diferente).
        public int RiscoIndice { get; set; } = 0;
    }
}
