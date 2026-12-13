using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace EquipTrack
{
    /// <summary>Draws the placeholder picture attached to the sample damaged return.</summary>
    internal static class DemoPhoto
    {
        public static string Create()
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EquipTrack", "Photos");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "demo-damage.png");

            using (var image = new Bitmap(480, 320))
            using (Graphics canvas = Graphics.FromImage(image))
            using (var font = new Font("Segoe UI", 18F, FontStyle.Bold))
            using (var crack = new Pen(Color.Firebrick, 4F))
            {
                canvas.Clear(Color.Gainsboro);
                canvas.DrawString("SAMPLE DAMAGE PHOTO", font, Brushes.Black, 90, 30);
                canvas.DrawRectangle(Pens.Black, 110, 100, 260, 160);
                canvas.DrawLines(crack, new[] { new Point(150, 100), new Point(210, 170), new Point(190, 200), new Point(260, 260) });
                image.Save(path, ImageFormat.Png);
            }
            return path;
        }
    }
}
