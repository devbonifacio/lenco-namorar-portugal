using System.Collections.Generic;

namespace LencoDosNamorados
{
    // Guarda o idioma atual e devolve os textos traduzidos.
    // Uso: Idioma.T("aba_idioma")  ->  "Idioma" (pt), "Sprache" (de), ...
    public static class Idioma
    {
        // Código do idioma ativo ("pt", "de", "fr", ...). Começa em português.
        public static string Atual { get; set; } = "pt";

        // Dicionário: idioma -> (chave -> texto)
        private static readonly Dictionary<string, Dictionary<string, string>> _textos =
            new Dictionary<string, Dictionary<string, string>>
        {
            { "pt", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Idioma" },
                    { "aba_modelo", "Modelo" },
                    { "aba_mensagem", "Mensagem" },
                    { "aba_previsualizacao", "Pré-visualização" },
                    { "aba_exportar", "Exportar" },
                    { "lbl_idioma", "Escolha o idioma" },
                    { "lbl_modelo", "Escolha o modelo do lenço" },
                    { "lbl_previsualizacao", "Veja como fica o seu lenço" },
                    { "lbl_exportar", "Guarde o seu lenço" },
                    { "para", "Para:" },
                    { "de", "De:" },
                    { "mensagem", "Mensagem:" }
                }
            },
            { "de", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Sprache" },
                    { "aba_modelo", "Vorlage" },
                    { "aba_mensagem", "Nachricht" },
                    { "aba_previsualizacao", "Vorschau" },
                    { "aba_exportar", "Exportieren" },
                    { "lbl_idioma", "Wähle die Sprache" },
                    { "lbl_modelo", "Wähle die Vorlage des Tuchs" },
                    { "lbl_previsualizacao", "So sieht dein Tuch aus" },
                    { "lbl_exportar", "Speichere dein Tuch" },
                    { "para", "An:" },
                    { "de", "Von:" },
                    { "mensagem", "Nachricht:" }
                }
            },
            { "fr", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Langue" },
                    { "aba_modelo", "Modèle" },
                    { "aba_mensagem", "Message" },
                    { "aba_previsualizacao", "Aperçu" },
                    { "aba_exportar", "Exporter" },
                    { "lbl_idioma", "Choisissez la langue" },
                    { "lbl_modelo", "Choisissez le modèle du mouchoir" },
                    { "lbl_previsualizacao", "Voici votre mouchoir" },
                    { "lbl_exportar", "Enregistrez votre mouchoir" },
                    { "para", "Pour :" },
                    { "de", "De :" },
                    { "mensagem", "Message :" }
                }
            },
            { "it", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Lingua" },
                    { "aba_modelo", "Modello" },
                    { "aba_mensagem", "Messaggio" },
                    { "aba_previsualizacao", "Anteprima" },
                    { "aba_exportar", "Esporta" },
                    { "lbl_idioma", "Scegli la lingua" },
                    { "lbl_modelo", "Scegli il modello del fazzoletto" },
                    { "lbl_previsualizacao", "Ecco il tuo fazzoletto" },
                    { "lbl_exportar", "Salva il tuo fazzoletto" },
                    { "para", "Per:" },
                    { "de", "Da:" },
                    { "mensagem", "Messaggio:" }
                }
            },
            { "nl", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Taal" },
                    { "aba_modelo", "Model" },
                    { "aba_mensagem", "Bericht" },
                    { "aba_previsualizacao", "Voorbeeld" },
                    { "aba_exportar", "Exporteren" },
                    { "lbl_idioma", "Kies de taal" },
                    { "lbl_modelo", "Kies het model van de zakdoek" },
                    { "lbl_previsualizacao", "Zo ziet je zakdoek eruit" },
                    { "lbl_exportar", "Sla je zakdoek op" },
                    { "para", "Aan:" },
                    { "de", "Van:" },
                    { "mensagem", "Bericht:" }
                }
            },
            { "es", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Idioma" },
                    { "aba_modelo", "Modelo" },
                    { "aba_mensagem", "Mensaje" },
                    { "aba_previsualizacao", "Vista previa" },
                    { "aba_exportar", "Exportar" },
                    { "lbl_idioma", "Elige el idioma" },
                    { "lbl_modelo", "Elige el modelo del pañuelo" },
                    { "lbl_previsualizacao", "Así queda tu pañuelo" },
                    { "lbl_exportar", "Guarda tu pañuelo" },
                    { "para", "Para:" },
                    { "de", "De:" },
                    { "mensagem", "Mensaje:" }
                }
            },
            { "en", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Language" },
                    { "aba_modelo", "Design" },
                    { "aba_mensagem", "Message" },
                    { "aba_previsualizacao", "Preview" },
                    { "aba_exportar", "Export" },
                    { "lbl_idioma", "Choose the language" },
                    { "lbl_modelo", "Choose the handkerchief design" },
                    { "lbl_previsualizacao", "This is how your handkerchief looks" },
                    { "lbl_exportar", "Save your handkerchief" },
                    { "para", "To:" },
                    { "de", "From:" },
                    { "mensagem", "Message:" }
                }
            },
            { "et", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "Keel" },
                    { "aba_modelo", "Muster" },
                    { "aba_mensagem", "Sõnum" },
                    { "aba_previsualizacao", "Eelvaade" },
                    { "aba_exportar", "Ekspordi" },
                    { "lbl_idioma", "Vali keel" },
                    { "lbl_modelo", "Vali taskurätiku muster" },
                    { "lbl_previsualizacao", "Nii näeb su taskurätik välja" },
                    { "lbl_exportar", "Salvesta oma taskurätik" },
                    { "para", "Kellele:" },
                    { "de", "Kellelt:" },
                    { "mensagem", "Sõnum:" }
                }
            },
            { "hi", new Dictionary<string, string>
                {
                    { "titulo_janela", "Lenço dos Namorados" },
                    { "aba_idioma", "भाषा" },
                    { "aba_modelo", "डिज़ाइन" },
                    { "aba_mensagem", "संदेश" },
                    { "aba_previsualizacao", "पूर्वावलोकन" },
                    { "aba_exportar", "निर्यात" },
                    { "lbl_idioma", "भाषा चुनें" },
                    { "lbl_modelo", "रूमाल का डिज़ाइन चुनें" },
                    { "lbl_previsualizacao", "आपका रूमाल ऐसा दिखेगा" },
                    { "lbl_exportar", "अपना रूमाल सहेजें" },
                    { "para", "किसके लिए:" },
                    { "de", "किसकी ओर से:" },
                    { "mensagem", "संदेश:" }
                }
            }
        };

        // Devolve o texto da chave no idioma atual.
        // Se faltar a tradução, usa o português; se nem isso existir, mostra a própria chave
        // (assim nunca dá erro e vês logo qual o texto que falta).
        public static string T(string chave)
        {
            if (_textos.TryGetValue(Atual, out var tabela) && tabela.TryGetValue(chave, out var texto))
                return texto;

            if (_textos["pt"].TryGetValue(chave, out var textoPt))
                return textoPt;

            return chave;
        }
    }
}
