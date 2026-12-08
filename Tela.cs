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

        // MODO PRINTS (TirarPrints.bat): a janela fica com um tamanho fixo
        // (ex.: 1920 x 1080), mesmo num ecrã mais pequeno ou com zoom
        public static Size TamanhoPrints = Size.Empty;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetWindowPos(System.IntPtr janela, System.IntPtr depois,
                                                int x, int y, int largura, int altura, uint opcoes);
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        // O Windows Forms não deixa uma janela ser maior do que o ecrã.
        // Truque: aumentar o MaximumSize e pedir o tamanho DIRETAMENTE ao Windows
        // (SetWindowPos). A janela fica a "sair" do ecrã, mas o print (PrintWindow)
        // fotografa-a inteira na mesma.
        public static void ForcarTamanhoPrints(Form form)
        {
            if (TamanhoPrints.IsEmpty) return;
            form.MaximumSize = new Size(TamanhoPrints.Width + 100, TamanhoPrints.Height + 100);
            try
            {
                SetWindowPos(form.Handle, System.IntPtr.Zero, 0, 0,
                             TamanhoPrints.Width, TamanhoPrints.Height, SWP_NOZORDER | SWP_NOACTIVATE);
            }
            catch (System.Exception)
            {
                form.Bounds = new Rectangle(0, 0, TamanhoPrints.Width, TamanhoPrints.Height);   // plano B
            }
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
