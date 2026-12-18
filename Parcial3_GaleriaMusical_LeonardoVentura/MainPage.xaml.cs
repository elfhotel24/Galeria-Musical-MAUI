using CommunityToolkit.Maui.Views;
using Parcial3_GaleriaMusical_LeonardoVentura.Drawables;

namespace Parcial3_GaleriaMusical_LeonardoVentura;

public partial class MainPage : ContentPage
{
    private VisualizerDrawable _visualizer;
    private IDispatcherTimer _timer;

    public MainPage()
    {
        InitializeComponent();

        // Conectar el MediaElement del XAML con el ViewModel
        ViewModel.SetMediaElement(MediaPlayer);

        _visualizer = new VisualizerDrawable();
        VisualizerCanvas.Drawable = _visualizer;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(500);
        _timer.Tick += UpdateVisualizer;
        _timer.Start();
    }

    private void UpdateVisualizer(object sender, EventArgs e)
    {
        // Protegemos el código por si MediaPlayer aún no tiene duración asignada
        if (MediaPlayer != null && MediaPlayer.Duration.TotalSeconds > 0)
        {
            _visualizer.Progress = (float)(MediaPlayer.Position.TotalSeconds / MediaPlayer.Duration.TotalSeconds);
        }
        else
        {
            _visualizer.Progress = 0;
        }

        _visualizer.CurrentTitle = ViewModel.CurrentSongTitle;
        _visualizer.Volume = 0.8f;

        VisualizerCanvas.Invalidate();
    }
}