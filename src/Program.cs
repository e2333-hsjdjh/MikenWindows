using System.Drawing;
using System.Windows.Forms;

namespace MikanWindows;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var atlasPath = Path.Combine(AppContext.BaseDirectory, "assets", "mikan-spritesheet.png");
        if (!File.Exists(atlasPath))
        {
            MessageBox.Show("缺少 Mikan 精灵图，请重新解压完整发布包。", "Mikan", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        using var atlas = new Bitmap(atlasPath);
        Application.Run(new PetForm(new Bitmap(atlas), PetSettings.Load()));
    }
}
