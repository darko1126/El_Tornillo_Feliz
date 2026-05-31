using El_Tornillo_Feliz.Forms;

namespace El_Tornillo_Feliz
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Login());
        }
    }
}