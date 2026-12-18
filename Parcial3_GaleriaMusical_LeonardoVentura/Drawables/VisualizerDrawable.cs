using Microsoft.Maui.Graphics;

namespace Parcial3_GaleriaMusical_LeonardoVentura.Drawables
{
    public class VisualizerDrawable : IDrawable
    {
        public float Progress { get; set; } = 0f;
        public float Volume { get; set; } = 0.5f;
        public string CurrentTitle { get; set; } = "Ninguna canción";

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Color.FromArgb("#121212");
            canvas.FillRectangle(dirtyRect);

            
            PathF path = new PathF();
            path.MoveTo(20, 30);
            path.LineTo(20, 10);
            path.LineTo(40, 10);
            path.LineTo(40, 30);
            path.LineTo(35, 25);
            path.LineTo(25, 25);
            path.Close();

            canvas.FillColor = Color.FromArgb("#1DB954");
            canvas.FillPath(path);

            canvas.FontColor = Colors.White;
            canvas.FontSize = 14;
            canvas.DrawString(CurrentTitle, 50, 15, 200, 20, HorizontalAlignment.Left, VerticalAlignment.Top);

            
            float progressWidth = (dirtyRect.Width - 40) * Progress;
            canvas.FillColor = Color.FromArgb("#282828");
            canvas.FillRoundedRectangle(20, dirtyRect.Height - 30, dirtyRect.Width - 40, 10, 5);

            canvas.FillColor = Color.FromArgb("#1DB954");
            canvas.FillRoundedRectangle(20, dirtyRect.Height - 30, progressWidth, 10, 5);

           
            float centerY = dirtyRect.Height / 2;
            float volRadius = 40 * Volume;

            canvas.FillColor = Color.FromArgb("#1DB954").WithAlpha(0.3f);
            canvas.FillCircle(dirtyRect.Width - 100, centerY, volRadius);

            canvas.FillColor = Color.FromArgb("#1DB954").WithAlpha(0.6f);
            canvas.FillCircle(dirtyRect.Width - 80, centerY, volRadius * 0.7f);

            canvas.FillColor = Color.FromArgb("#1DB954");
            canvas.FillCircle(dirtyRect.Width - 60, centerY, volRadius * 0.4f);
        }
    }
}