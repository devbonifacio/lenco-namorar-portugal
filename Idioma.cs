using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LencoDosNamorados
{
    // Guarda o idioma atual e devolve os textos traduzidos.
    // Uso: Idioma.T("aba_idioma")  ->  "Idioma" (pt), "Sprache" (de), ...
    // Os textos estão nos ficheiros da pasta Idiomas (pt.txt, en.txt, ...).
    public static class Idioma
    {
        // Código do idioma ativo ("pt", "de", "fr", ...). Começa em português.
        public static string Atual { get; set; } = "pt";

        // Dicionário: idioma -> (chave -> texto)
        // Os textos já NÃO estão escritos aqui: vêm dos ficheiros de texto da pasta Idiomas
        // (pt.txt, en.txt, de.txt, ...). Assim as traduções e as frases mudam-se sem mexer no código.
        private static readonly Dictionary<string, Dictionary<string, string>> _textos = Carregar();

        // ============================================================
        //  LER OS FICHEIROS Idiomas\*.txt
        //  Cada linha:  chave = texto     (# no início = comentário)
        //  O nome do ficheiro é o código do idioma (pt.txt -> "pt").
        // ============================================================
        private static Dictionary<string, Dictionary<string, string>> Carregar()
        {
            var textos = new Dictionary<string, Dictionary<string, string>>();
            string pasta = PastaIdiomas();
            if (pasta != null)
            {
                foreach (string ficheiro in Directory.GetFiles(pasta, "*.txt"))
                {
                    string codigo = Path.GetFileNameWithoutExtension(ficheiro).ToLowerInvariant();
                    var tabela = new Dictionary<string, string>();

                    foreach (string linhaLida in File.ReadAllLines(ficheiro, Encoding.UTF8))
                    {
                        string linha = linhaLida.Trim();
                        if (linha.Length == 0 || linha.StartsWith("#")) continue;

                        int igual = linha.IndexOf('=');
                        if (igual <= 0) continue;   // linha sem "=": ignora

                        string chave = linha.Substring(0, igual).Trim();
                        string texto = linha.Substring(igual + 1).Trim().Replace("\\n", "\n");
                        tabela[chave] = texto;
                    }
                    textos[codigo] = tabela;
                }
            }

            // Garante que o pt e o en existem (mesmo vazios), para o T() nunca dar erro
            if (!textos.ContainsKey("pt")) textos["pt"] = new Dictionary<string, string>();
            if (!textos.ContainsKey("en")) textos["en"] = new Dictionary<string, string>();
            return textos;
        }

        // A pasta Idiomas ao lado do .exe (o Visual Studio copia-a para o bin\Debug).
        // Se não estiver lá, procura na pasta do projeto (2 níveis acima do bin\Debug).
        private static string PastaIdiomas()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidatas =
            {
                Path.Combine(baseDir, "Idiomas"),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "Idiomas")),
            };
            foreach (string p in candidatas)
                if (Directory.Exists(p)) return p;
            return null;
        }

        // Existe esta chave (no idioma atual ou em inglês)? Serve, por exemplo,
        // para saber quantas frases há nos ficheiros (frase_1, frase_2, ...).
        public static bool Existe(string chave)
        {
            return (_textos.TryGetValue(Atual, out var t) && t.ContainsKey(chave))
                || _textos["en"].ContainsKey(chave)
                || _textos["pt"].ContainsKey(chave);
        }

        // Texto de um BOTÃO de comando: na língua escolhida e, se não for inglês,
        // com o inglês ao lado (pedido das clientes), por exemplo "Teclado / Keyboard".
        // emDuasLinhas = true põe o inglês por baixo (para botões compridos):
        //     Escrever com o dedo
        //     Write with your finger
        public static string Comando(string chave, bool emDuasLinhas = false)
        {
            if (!MostrarIngles(chave)) return T(chave);
            return T(chave) + (emDuasLinhas ? "\n" : " / ") + TIngles(chave);
        }

        // Devolve o texto da chave no idioma atual.
        // Se faltar a tradução, usa o inglês (ou o português); se nem isso existir, mostra a própria chave
        // (assim nunca dá erro e vês logo qual o texto que falta).
        public static string T(string chave)
        {
            if (_textos.TryGetValue(Atual, out var tabela) && tabela.TryGetValue(chave, out var texto))
                return texto;

            // Texto novo ainda sem tradução: em inglês um turista percebe (melhor do que em português)
            if (Atual != "pt" && _textos["en"].TryGetValue(chave, out var textoEn))
                return textoEn;

            if (_textos["pt"].TryGetValue(chave, out var textoPt))
                return textoPt;

            return chave;
        }

        // Vale a pena mostrar a linha em inglês por baixo? Só se o texto de cima não for já inglês
        // (em inglês, ou numa língua em que este texto ainda não foi traduzido).
        public static bool MostrarIngles(string chave)
        {
            return Atual != "en" && T(chave) != TIngles(chave);
        }

        // O texto SEMPRE em inglês (para o subtítulo azul por baixo de cada título)
        public static string TIngles(string chave)
        {
            if (_textos["en"].TryGetValue(chave, out var texto)) return texto;
            return T(chave);
        }
    }
}
