using System.Drawing;
using System.Windows.Forms;

namespace LencoDosNamorados
{
    public static class Tela
    {
        // Coloca o formulário em TELA CHEIA: sem barra de título, sem bordas,
        // ocupando o monitor inteiro (por cima da barra de tarefas do Windows).
        public static void TelaCheia(Form form)
        {
            form.FormBorderStyle = FormBorderStyle.None;
            form.WindowState = FormWindowState.Normal;

            if (SimularVertical)
            {
                // MODO DE TESTE: uma janela "em pé" (9:16) no meio do ecrã,
                // como se fosse o totem da feira, sem ter de rodar o monitor
                Rectangle ecra = Screen.FromControl(form).WorkingArea;
                int altura = ecra.Height;
                int largura = altura * 9 / 16;
                form.Bounds = new Rectangle(ecra.X + (ecra.Width - largura) / 2, ecra.Y, largura, altura);
                return;
            }

            form.Bounds = Screen.FromControl(form).Bounds;
        }

        // Liga-se ao abrir o programa com "--vertical" (ver TestarVertical.bat)
        public static bool SimularVertical = false;

        // O ecrã está EM PÉ? (totem vertical, ou o modo de teste)
        public static bool EmPe()
        {
            if (SimularVertical) return true;
            Rectangle ecra = Screen.PrimaryScreen.Bounds;
            return ecra.Height > ecra.Width;
        }
    }
}
