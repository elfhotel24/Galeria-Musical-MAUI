using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Maui.Views;
using Parcial3_GaleriaMusical_LeonardoVentura.Helpers;
using Parcial3_GaleriaMusical_LeonardoVentura.Models;
using Parcial3_GaleriaMusical_LeonardoVentura.Services;
using System.IO;

namespace Parcial3_GaleriaMusical_LeonardoVentura.ViewModels
{
    public class MusicPlayerViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private readonly DatabaseService _dbService;

        public ObservableCollection<Song> Songs { get; set; }

        private Song _currentSong;
        public Song CurrentSong
        {
            get => _currentSong;
            set { _currentSong = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentSongTitle)); }
        }

        public string CurrentSongTitle => CurrentSong != null ? $"{CurrentSong.Title} - {CurrentSong.Artist}" : "Ninguna canción seleccionada";

        private bool _isPlaying;
        public bool IsPlaying
        {
            get => _isPlaying;
            set { _isPlaying = value; OnPropertyChanged(); OnPropertyChanged(nameof(PlayPauseIcon)); }
        }

        public string PlayPauseIcon => IsPlaying ? "⏸" : "▶";
        public ICommand PlayPauseCommand { get; set; }
        public ICommand StopCommand { get; set; }
        public ICommand NextCommand { get; set; }
        public ICommand SelectSongCommand { get; set; }

        private MediaElement _mediaElement;

        public MusicPlayerViewModel()
        {
            _dbService = new DatabaseService();
            Songs = new ObservableCollection<Song>();

            PlayPauseCommand = new RelayCommand(PlayPause);
            StopCommand = new RelayCommand(Stop);
            NextCommand = new RelayCommand(Next);
            SelectSongCommand = new RelayCommand<Song>(SelectSong);

            LoadData();
        }

        private async void LoadData()
        {
            var list = await _dbService.GetSongsAsync();

            if (list.Count == 0)
            {
                await _dbService.SaveSongAsync(new Song { Title = "Canción 1", Artist = "Artista 1", FileName = "song1.mp3", DurationSeconds = 30 });
                await _dbService.SaveSongAsync(new Song { Title = "Canción 2", Artist = "Artista 2", FileName = "song2.mp3", DurationSeconds = 45 });
                await _dbService.SaveSongAsync(new Song { Title = "Canción 3", Artist = "Artista 3", FileName = "song3.mp3", DurationSeconds = 60 });
                list = await _dbService.GetSongsAsync();
            }

            Songs.Clear();
            foreach (var song in list)
                Songs.Add(song);
        }

        public void SetMediaElement(MediaElement element)
        {
            _mediaElement = element;
            _mediaElement.MediaEnded += OnMediaEnded;
        }

        private void PlayPause()
        {
            if (_mediaElement == null) return;
            if (IsPlaying) { _mediaElement.Pause(); IsPlaying = false; }
            else { _mediaElement.Play(); IsPlaying = true; }
        }

        private void Stop()
        {
            if (_mediaElement == null) return;
            _mediaElement.Stop();
            IsPlaying = false;
        }

        private void Next()
        {
            if (Songs.Count == 0 || CurrentSong == null) return;
            int currentIndex = Songs.IndexOf(CurrentSong);
            int nextIndex = (currentIndex + 1) % Songs.Count;
            SelectSong(Songs[nextIndex]);
        }

        private async void SelectSong(Song song)
        {
            if (song == null) return;
            CurrentSong = song;

            if (_mediaElement != null)
            {
                try
                {
                    
                    string localFilePath = Path.Combine(FileSystem.AppDataDirectory, song.FileName);

                 
                    if (!File.Exists(localFilePath))
                    {
                        using var stream = await FileSystem.OpenAppPackageFileAsync(song.FileName);
                        using var destStream = File.Create(localFilePath);
                        await stream.CopyToAsync(destStream);
                    }

                    _mediaElement.Source = MediaSource.FromFile(localFilePath);
                    _mediaElement.Play();
                    IsPlaying = true;
                }
                catch (Exception ex)
                {
                    
                    await Application.Current.MainPage.DisplayAlert("Error de Audio", $"No se pudo reproducir: {ex.Message}", "OK");
                }
            }
        }

        private void OnMediaEnded(object sender, EventArgs e)
        {
            Next();
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}