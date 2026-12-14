using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace LencoDosNamorados
{
    // Envia o postal (imagem do lenço) para o email do visitante.
    //
    // Os dados da conta que ENVIA os emails ficam no App.config (secção appSettings)
    // e a conta/senha num ficheiro à parte, "Email.secreto.config", que o Git ignora.
    // Assim a senha nunca vai parar ao GitHub.
    //   EmailServidor  -> ex.: smtp.gmail.com
    //   EmailPorta     -> ex.: 587
    //   EmailUtilizador-> conta que envia (ex.: lencodosnamorados.feira@gmail.com)
    //   EmailSenha     -> no Gmail é uma "palavra-passe de aplicação", não a senha normal
    //
    // Enquanto EmailUtilizador e EmailSenha estiverem vazios, o envio está "desligado"
    // e o passo Email mostra um aviso (a aplicação não rebenta).
    //
    // Nota: é a ÚNICA parte da aplicação (junto com o QR Code) que precisa de internet.
    public static class EmailPostal
    {
        // Tamanho da imagem do lenço que vai em anexo (em píxeis)
        private const int TAMANHO_IMAGEM = 1200;

        private static string Config(string chave)
        {
            string valor = ConfigurationManager.AppSettings[chave];
            return valor == null ? "" : valor.Trim();
        }

        // O envio só funciona se a conta estiver preenchida no App.config
        public static bool Configurado()
        {
            return Config("EmailServidor").Length > 0
                && Config("EmailUtilizador").Length > 0
                && Config("EmailSenha").Length > 0;
        }

        // Verificação simples do email: tem texto, um @ e um ponto depois do @.
        // (Não é perfeita, mas apanha os enganos mais comuns.)
        public static bool EmailValido(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Contains(" ")) return false;

            int arroba = email.IndexOf('@');
            if (arroba <= 0 || arroba != email.LastIndexOf('@')) return false;   // um só @, não no início

            int ponto = email.LastIndexOf('.');
            return ponto > arroba + 1 && ponto < email.Length - 2;             // ex.: nome@site.de
        }

        // Desenha o lenço numa imagem PNG (em memória)
        private static MemoryStream ImagemDoPostal(Postal postal)
        {
            MemoryStream memoria = new MemoryStream();

            using (Bitmap imagem = new Bitmap(TAMANHO_IMAGEM, TAMANHO_IMAGEM))
            using (Graphics g = Graphics.FromImage(imagem))
            {
                g.Clear(Estilo.Linho);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                // o mesmo desenho da miniatura e da pré-visualização, só que maior
                DesenhoLenco.Desenhar(g, new RectangleF(40, 40, TAMANHO_IMAGEM - 80, TAMANHO_IMAGEM - 80), postal);
                imagem.Save(memoria, ImageFormat.Png);
            }

            memoria.Position = 0;   // volta ao início para o anexo ler desde o princípio
            return memoria;
        }

        // ------------------------------------------------------------
        //  ENVIAR. É "async": o envio corre em segundo plano e a janela
        //  não congela enquanto espera pela internet.
        //  Se falhar (sem internet, senha errada...), lança uma exceção
        //  que é apanhada no FormAssistente.Email.cs.
        // ------------------------------------------------------------
        public static async Task Enviar(string destino, Postal postal)
        {
            // Os servidores de email atuais exigem TLS 1.2 (ligação segura)
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            int porta;
            if (!int.TryParse(Config("EmailPorta"), out porta)) porta = 587;

            using (MemoryStream imagem = ImagemDoPostal(postal))
            using (MailMessage mensagem = new MailMessage())
            using (SmtpClient servidor = new SmtpClient(Config("EmailServidor"), porta))
            {
                mensagem.From = new MailAddress(Config("EmailUtilizador"),
                    Configuracao.Texto("EmailNomeRemetente", Idioma.T("titulo_janela")));
                mensagem.To.Add(destino);
                mensagem.Subject = Idioma.T("email_assunto");   // no idioma do visitante
                mensagem.Body = Idioma.T("email_corpo");
                mensagem.Attachments.Add(new Attachment(imagem, "lenco-dos-namorados.png", "image/png"));

                servidor.EnableSsl = true;
                servidor.Credentials = new NetworkCredential(Config("EmailUtilizador"), Config("EmailSenha"));
                servidor.Timeout = 20000;   // desiste ao fim de 20 segundos

                await servidor.SendMailAsync(mensagem);
            }
        }

    }
}
