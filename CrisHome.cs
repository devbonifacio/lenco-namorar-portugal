using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LencoDosNamorados
{
    // Envia o postal para o servidor CrisHome (do Professor Ricardo) e recebe
    // o LINK de descarga. Esse link é o que vai dentro do QR Code: o visitante
    // lê o QR com o telemóvel e descarrega o seu lenço.
    //
    // É a "tradução" para .NET Framework 4.7.2 do CrisHomeClient.cs do professor
    // (o original é .NET 8 e usa coisas que o nosso C# 7.3 não tem).
    //
    // O que vai para o servidor (um formulário "multipart", como num site com upload):
    //   dados  -> ficheiro .txt com "Nome;email;lenco.png"
    //   pdf    -> o lenço num PDF (OBRIGATÓRIO)
    //   imagem -> o lenço em PNG (opcional, mas mandamos)
    // e no cabeçalho a chave secreta "X-API-Key".
    //
    // A resposta (HTTP 201) é um JSON:  { "ok": true, "download_url": "https://.../download.php?t=..." }
    //
    // A CHAVE fica no Email.secreto.config (que o Git ignora), com o nome "CrisHomeChave".
    // NUNCA pôr a chave no código nem no App.config.
    public static class CrisHome
    {
        // Endereço por omissão; pode ser trocado no App.config ("CrisHomeEndereco")
        private const string ENDERECO_PADRAO = "https://crishome.probool.ddns.net/upload.php";

        // Tamanho da imagem do lenço (em píxeis)
        private const int TAMANHO_IMAGEM = 1200;

        // Email "marcador" quando o visitante não deu email (ver LinhaDados)
        private const string EMAIL_SEM_EMAIL = "sem-email@exemplo.pt";

        // Um só HttpClient para a aplicação toda (é o recomendado).
        // AllowAutoRedirect = false: a chave nunca é enviada para outro servidor.
        private static readonly HttpClient Cliente = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false
        })
        {
            Timeout = TimeSpan.FromSeconds(60)
        };

        private static string Config(string chave)
        {
            string valor = ConfigurationManager.AppSettings[chave];
            return valor == null ? "" : valor.Trim();
        }

        private static string Endereco()
        {
            string endereco = Config("CrisHomeEndereco");
            return endereco.Length > 0 ? endereco : ENDERECO_PADRAO;
        }

        // Só funciona se a chave estiver no Email.secreto.config
        public static bool Configurado()
        {
            return Config("CrisHomeChave").Length > 0;
        }

        // ------------------------------------------------------------
        //  ENVIAR o postal e devolver o link de descarga.
        //  "async": corre em segundo plano, a janela não congela.
        //  Se algo falhar, lança uma exceção com a explicação.
        // ------------------------------------------------------------
        public static async Task<string> Enviar(Postal postal)
        {
            // Ligação segura moderna (o servidor usa HTTPS)
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            byte[] png, jpeg;
            DesenharLenco(postal, out png, out jpeg);
            byte[] pdf = PdfSimples.PaginaComImagem(jpeg, TAMANHO_IMAGEM, TAMANHO_IMAGEM);
            byte[] dados = Encoding.UTF8.GetBytes(LinhaDados(postal));

            using (HttpRequestMessage pedido = new HttpRequestMessage(HttpMethod.Post, Endereco()))
            using (MultipartFormDataContent formulario = new MultipartFormDataContent())
            {
                pedido.Headers.Add("X-API-Key", Config("CrisHomeChave"));
                Juntar(formulario, "dados", "dados.txt", "text/plain", dados);
                Juntar(formulario, "pdf", "lenco.pdf", "application/pdf", pdf);
                Juntar(formulario, "imagem", "lenco.png", "image/png", png);
                pedido.Content = formulario;

                using (HttpResponseMessage resposta = await Cliente.SendAsync(pedido))
                {
                    string corpo = await resposta.Content.ReadAsStringAsync();

                    bool ok = Regex.IsMatch(corpo, "\"ok\"\\s*:\\s*true");
                    string link = LerTexto(corpo, "download_url");

                    if (resposta.StatusCode != HttpStatusCode.Created || !ok)
                    {
                        string erro = LerTexto(corpo, "error");
                        throw new InvalidOperationException(erro.Length > 0
                            ? erro
                            : "O CrisHome devolveu HTTP " + (int)resposta.StatusCode + ".");
                    }

                    if (!LinkValido(link))
                        throw new InvalidOperationException("O envio foi registado, mas o endereço de descarga recebido é inválido.");

                    return link;   // é ESTE texto que vai para dentro do QR Code
                }
            }
        }

        // "Nome;email;lenco.png" — o nome é a assinatura escrita no teclado
        // (se assinou com o dedo, não há texto: fica "Visitante").
        private static string LinhaDados(Postal postal)
        {
            string nome = postal.AssinaturaComDedo ? "" : postal.AssinaturaTexto;
            if (string.IsNullOrWhiteSpace(nome)) nome = "Visitante";

            // O servidor RECUSA a entrega sem email. Quando o passo do email está desligado
            // (ou o visitante não deu email), vai este "marcador": é claramente falso e,
            // na lista de entregas, vê-se logo que este visitante não deixou email.
            string email = string.IsNullOrWhiteSpace(postal.Email) ? EMAIL_SEM_EMAIL : postal.Email;
            return Limpar(nome) + ";" + Limpar(email) + ";lenco.png";
        }

        // Tira o ";" e as mudanças de linha (iam estragar o formato do .txt)
        private static string Limpar(string texto)
        {
            if (texto == null) return "";
            return texto.Replace(";", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // Desenha o lenço uma vez e guarda-o em PNG (para o servidor) e em JPEG (para o PDF)
        private static void DesenharLenco(Postal postal, out byte[] png, out byte[] jpeg)
        {
            using (Bitmap imagem = new Bitmap(TAMANHO_IMAGEM, TAMANHO_IMAGEM))
            {
                using (Graphics g = Graphics.FromImage(imagem))
                {
                    g.Clear(Estilo.Linho);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    DesenhoLenco.Desenhar(g, new RectangleF(40, 40, TAMANHO_IMAGEM - 80, TAMANHO_IMAGEM - 80), postal);
                }

                using (MemoryStream m = new MemoryStream())
                {
                    imagem.Save(m, ImageFormat.Png);
                    png = m.ToArray();
                }
                using (MemoryStream m = new MemoryStream())
                {
                    imagem.Save(m, ImageFormat.Jpeg);
                    jpeg = m.ToArray();
                }
            }
        }

        // Junta um ficheiro ao formulário, com os nomes entre aspas
        // (o .NET Framework não as põe sozinho e alguns servidores PHP precisam delas)
        private static void Juntar(MultipartFormDataContent formulario, string campo, string ficheiro,
                                   string tipo, byte[] conteudo)
        {
            ByteArrayContent parte = new ByteArrayContent(conteudo);
            parte.Headers.ContentType = new MediaTypeHeaderValue(tipo);
            parte.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
            {
                Name = "\"" + campo + "\"",
                FileName = "\"" + ficheiro + "\""
            };
            formulario.Add(parte);
        }

        // Lê um texto do JSON, ex.: "download_url":"https:\/\/..."  (sem bibliotecas extra)
        private static string LerTexto(string json, string chave)
        {
            Match m = Regex.Match(json ?? "", "\"" + chave + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
            if (!m.Success) return "";
            return Regex.Unescape(m.Groups[1].Value);   // "\/" -> "/"
        }

        // Mesmas verificações do programa do professor: só aceitamos um link
        // HTTPS do MESMO servidor, para download.php?t=...
        private static bool LinkValido(string link)
        {
            Uri uri, envio;
            if (!Uri.TryCreate(link, UriKind.Absolute, out uri)) return false;
            if (!Uri.TryCreate(Endereco(), UriKind.Absolute, out envio)) return false;

            return uri.Scheme == envio.Scheme
                && uri.Host.Equals(envio.Host, StringComparison.OrdinalIgnoreCase)
                && uri.Port == envio.Port
                && uri.UserInfo.Length == 0
                && uri.AbsolutePath.EndsWith("/download.php")
                && uri.Query.StartsWith("?t=")
                && uri.Query.Length > 3;
        }
    }
}
