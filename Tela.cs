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
            form.Bounds = Screen.FromControl(form).Bounds;
        }
    }
}
