namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormStores_ZIM());
    }
}
