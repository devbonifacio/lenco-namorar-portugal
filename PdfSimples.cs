using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LencoDosNamorados
{
    // Cria um PDF muito simples: UMA página A4 com UMA imagem (JPEG) ao centro.
    //
    // Porquê à mão? O .NET Framework não sabe criar PDF e não quisemos juntar
    // mais uma biblioteca ao projeto. Um PDF é, no fundo, um ficheiro de texto
    // com "objetos" numerados (catálogo, páginas, página, imagem, desenho)
    // e, no fim, uma tabela que diz onde começa cada objeto (a "xref").
    public static class PdfSimples
    {
        // Página A4 em pontos (1 ponto = 1/72 de polegada)
        private const int LARGURA_A4 = 595;
        private const int ALTURA_A4 = 842;
        private const int MARGEM = 40;

        public static byte[] PaginaComImagem(byte[] jpeg, int larguraImagem, int alturaImagem)
        {
            // Tamanho da imagem na página: o maior que cabe dentro das margens
            float escala = System.Math.Min((LARGURA_A4 - 2f * MARGEM) / larguraImagem,
                                           (ALTURA_A4 - 2f * MARGEM) / alturaImagem);
            int w = (int)(larguraImagem * escala);
            int h = (int)(alturaImagem * escala);
            int x = (LARGURA_A4 - w) / 2;
            int y = (ALTURA_A4 - h) / 2;

            // O "desenho" da página: guarda o estado, posiciona a imagem e desenha-a
            string desenho = "q " + w + " 0 0 " + h + " " + x + " " + y + " cm /Img Do Q";

            MemoryStream pdf = new MemoryStream();
            List<long> inicios = new List<long>();   // onde começa cada objeto (para a xref)

            Escrever(pdf, "%PDF-1.4\n");

            inicios.Add(pdf.Position);
            Escrever(pdf, "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

            inicios.Add(pdf.Position);
            Escrever(pdf, "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n");

            inicios.Add(pdf.Position);
            Escrever(pdf, "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 " + LARGURA_A4 + " " + ALTURA_A4 + "]"
                        + " /Resources << /XObject << /Img 4 0 R >> >> /Contents 5 0 R >>\nendobj\n");

            // A imagem: o JPEG vai tal e qual (o PDF sabe ler JPEG: "DCTDecode")
            inicios.Add(pdf.Position);
            Escrever(pdf, "4 0 obj\n<< /Type /XObject /Subtype /Image /Width " + larguraImagem + " /Height " + alturaImagem
                        + " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " + jpeg.Length + " >>\nstream\n");
            pdf.Write(jpeg, 0, jpeg.Length);
            Escrever(pdf, "\nendstream\nendobj\n");

            inicios.Add(pdf.Position);
            Escrever(pdf, "5 0 obj\n<< /Length " + desenho.Length + " >>\nstream\n" + desenho + "\nendstream\nendobj\n");

            // Tabela xref: cada linha tem exatamente 20 caracteres
            long inicioXref = pdf.Position;
            Escrever(pdf, "xref\n0 " + (inicios.Count + 1) + "\n0000000000 65535 f \n");
            foreach (long inicio in inicios)
                Escrever(pdf, inicio.ToString("0000000000") + " 00000 n \n");

            Escrever(pdf, "trailer\n<< /Size " + (inicios.Count + 1) + " /Root 1 0 R >>\nstartxref\n" + inicioXref + "\n%%EOF\n");
            return pdf.ToArray();
        }

        private static void Escrever(Stream destino, string texto)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(texto);
            destino.Write(bytes, 0, bytes.Length);
        }
    }
}
