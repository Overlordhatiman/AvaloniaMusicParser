using PlaylistParser.Core.Models;
using PlaylistParser.Core.Services;
using ReactiveUI;
using System.Reactive;
using System.Threading.Tasks;

namespace AvaloniaMusicParser.ViewModels
{
    public partial class MainWindowViewModel : ReactiveObject
    {
        private readonly PlaylistParserService _parser = new();
        private string? _url;
        private Playlist? _playlist;

        public string Url
        {
            get => _url;
            set => this.RaiseAndSetIfChanged(ref _url, value);
        }

        public Playlist Playlist
        {
            get => _playlist;
            set => this.RaiseAndSetIfChanged(ref _playlist, value);
        }
        public ReactiveCommand<Unit, Unit> ParseCommand { get; }

        public MainWindowViewModel()
        {
            ParseCommand = ReactiveCommand.CreateFromTask(ParseAsync);
        }

        private async Task ParseAsync()
        {
            if (!string.IsNullOrWhiteSpace(Url))
            {
                Playlist = await _parser.ParsePlaylistAsync(Url);
            }
        }
    }
}
