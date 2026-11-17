using System.Drawing;
using QRCoder;

namespace LencoDosNamorados
{
    internal static class QRcode
    {
        // Gera a imagem do QR Code com o conteúdo recebido (nesta fase, um espaço em branco).
        internal static Bitmap Gerar(string mensagem)
        {
            using (QRCodeGenerator gerador = new QRCodeGenerator())
            using (QRCodeData dados = gerador.CreateQrCode(mensagem, QRCodeGenerator.ECCLevel.Q))
            using (QRCode codigo = new QRCode(dados))
            {
                return codigo.GetGraphic(12);
            }
        }
    }
}
