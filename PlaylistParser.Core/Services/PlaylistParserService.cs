using HtmlAgilityPack;
using PlaylistParser.Core.Models;
using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PlaylistParser.Core.Services
{
    public class PlaylistParserService
    {

        public async Task<Playlist> ParsePlaylistAsync(string url)
        {
            var browserFetcher = new BrowserFetcher();
            await browserFetcher.DownloadAsync();

            var launchOptions = new LaunchOptions
            {
                Headless = true,
                Args = new[] { "--no-sandbox", "--disable-setuid-sandbox" }
            };

            await using var browser = await Puppeteer.LaunchAsync(launchOptions);
            await using var page = await browser.NewPageAsync();

            await page.SetUserAgentAsync("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
            await page.SetViewportAsync(new ViewPortOptions { Width = 1920, Height = 1080 });

            await page.GoToAsync(url, WaitUntilNavigation.Networkidle2);

            await page.WaitForSelectorAsync("music-image-row", new WaitForSelectorOptions { Timeout = 10000 });
            await Task.Delay(3000);

            var html = await page.GetContentAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            if (url.Contains("/playlists/"))
            {
                return ParsePlaylistPage(doc);
            }
            else if (url.Contains("/albums/"))
            {
                return ParseAlbumPage(doc);
            }
            else
            {
                return AutoDetectAndParse(doc, url);
            }
        }
        private Playlist ParseAlbumPage(HtmlDocument doc)
        {
            var headerNode = doc.DocumentNode.SelectSingleNode("//music-detail-header");

            var playlist = new Playlist
            {
                Name = ExtractPlaylistName(doc),
                AvatarUrl = ExtractPlaylistAvatar(doc),
                Description = ExtractPlaylistDescription(doc),
                Songs = ExtractAlbumSongs(doc)
            };

            playlist.Name = System.Net.WebUtility.HtmlDecode(playlist.Name);
            playlist.Description = System.Net.WebUtility.HtmlDecode(playlist.Description);

            return playlist;
        }

        private ObservableCollection<Song> ExtractAlbumSongs(HtmlDocument doc)
        {
            var songs = new ObservableCollection<Song>();

            var songNodes = doc.DocumentNode.SelectNodes("//music-text-row") ??
                           doc.DocumentNode.SelectNodes("//music-track-row") ??
                           doc.DocumentNode.SelectNodes("//*[contains(@class, 'track')]") ??
                           doc.DocumentNode.SelectNodes("//*[@data-test='track-row']");

            if (songNodes != null)
            {
                foreach (var node in songNodes)
                {
                    var song = ExtractSongFromAlbumRow(node);
                    if (song != null && !string.IsNullOrEmpty(song.Title))
                    {
                        songs.Add(song);
                    }
                }
            }

            return songs;
        }

        private Song ExtractSongFromAlbumRow(HtmlNode rowNode)
        {
            var song = new Song();

            song.Title = ExtractAlbumSongTitle(rowNode);
            song.Artist = ExtractAlbumSongArtist(rowNode);
            song.Duration = ExtractAlbumSongDuration(rowNode);

            return song;
        }

        private string ExtractAlbumSongTitle(HtmlNode rowNode)
        {
            return rowNode.SelectSingleNode(".//music-link[1]")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//*[contains(@class, 'title')]")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//*[@data-test='track-title']")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//span[contains(@class, 'title')]")?.InnerText?.Trim();
        }

        private string ExtractAlbumSongArtist(HtmlNode rowNode)
        {
            return rowNode.SelectSingleNode(".//music-link[2]")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//*[contains(@class, 'artist')]")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//*[@data-test='track-artist']")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//span[contains(@class, 'artist')]")?.InnerText?.Trim();
        }

        private string ExtractAlbumSongDuration(HtmlNode rowNode)
        {
            var duration = rowNode.SelectSingleNode(".//div[contains(@class, 'col4')]//music-link[@kind='secondary']//span")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//div[contains(@class, 'col4')]//music-link//span")?.InnerText?.Trim()
                   ?? rowNode.SelectSingleNode(".//div[contains(@class, 'col4')]")?.InnerText?.Trim();

            if (string.IsNullOrEmpty(duration))
            {
                var timeMatch = System.Text.RegularExpressions.Regex.Match(
                    rowNode.InnerText, @"\b\d+:\d+\b"
                );
                duration = timeMatch.Success ? timeMatch.Value : null;
            }

            return duration;
        }

        private Playlist AutoDetectAndParse(HtmlDocument doc, string url)
        {
            var headerNode = doc.DocumentNode.SelectSingleNode("//music-detail-header");

            var hasAlbumElements = doc.DocumentNode.SelectSingleNode("//music-track-row") != null ||
                                  doc.DocumentNode.SelectSingleNode("//*[contains(@class, 'album')]") != null;

            if (hasAlbumElements)
            {
                return ParseAlbumPage(doc);
            }
            else
            {
                return ParsePlaylistPage(doc);
            }
        }
        private Playlist ParsePlaylistPage(HtmlDocument doc)
        {
            var playlist = new Playlist
            {
                Name = ExtractPlaylistName(doc),
                AvatarUrl = ExtractPlaylistAvatar(doc),
                Description = ExtractPlaylistDescription(doc),
                Songs = ExtractSongs(doc)
            };

            return playlist;
        }

        private string ExtractPlaylistName(HtmlDocument doc)
        {
            var name = doc.DocumentNode.SelectSingleNode("//music-detail-header/@headline")?.GetAttributeValue("headline", "")
                       ?? doc.DocumentNode.SelectSingleNode("//music-detail-header/@primary-text")?.GetAttributeValue("primary-text", "")
                       ?? doc.DocumentNode.SelectSingleNode("//h1")?.InnerText?.Trim();

            return System.Net.WebUtility.HtmlDecode(name);
        }

        private string ExtractPlaylistAvatar(HtmlDocument doc)
        {
            var avatar = doc.DocumentNode.SelectSingleNode("//music-detail-header/@image-src")?.GetAttributeValue("image-src", "");

            return avatar;
        }

        private string ExtractPlaylistDescription(HtmlDocument doc)
        {
            var description = doc.DocumentNode.SelectSingleNode("//music-detail-header/@secondary-text")?.GetAttributeValue("secondary-text", "")
                              ?? doc.DocumentNode.SelectSingleNode("//music-detail-header/@primary-text")?.GetAttributeValue("primary-text", "");

            return System.Net.WebUtility.HtmlDecode(description);
        }

        private ObservableCollection<Song> ExtractSongs(HtmlDocument doc)
        {
            var songs = new ObservableCollection<Song>();
            var songNodes = doc.DocumentNode.SelectNodes("//music-image-row");

            if (songNodes != null)
            {
                foreach (var node in songNodes)
                {
                    var song = ExtractSongFromRow(node);
                    if (song != null && !string.IsNullOrEmpty(song.Title))
                    {
                        songs.Add(song);
                    }
                }
            }

            return songs;
        }

        private Song ExtractSongFromRow(HtmlNode rowNode)
        {
            var musicLinks = rowNode.SelectNodes(".//music-link")?.ToList();

            var spans = rowNode.SelectNodes(".//span")?.ToList();

            var song = new Song
            {
                Title = ExtractTitle(rowNode, musicLinks),
                Artist = ExtractArtist(rowNode, musicLinks),
                Album = ExtractAlbum(rowNode, musicLinks),
                Duration = ExtractDuration(rowNode, spans)
            };

            return song;
        }

        private string ExtractTitle(HtmlNode rowNode, List<HtmlNode> musicLinks)
        {
            var title = musicLinks?.FirstOrDefault()?.InnerText?.Trim();

            if (string.IsNullOrEmpty(title))
            {
                title = rowNode.SelectSingleNode(".//div[contains(@class, 'column')][1]")?.InnerText?.Trim();
            }

            return System.Net.WebUtility.HtmlDecode(title);
        }

        private string ExtractArtist(HtmlNode rowNode, List<HtmlNode> musicLinks)
        {
            var artist = musicLinks?.Count > 1 ? musicLinks[1]?.InnerText?.Trim() : null;

            if (string.IsNullOrEmpty(artist))
            {
                artist = rowNode.SelectSingleNode(".//div[contains(@class, 'column')][2]")?.InnerText?.Trim();
            }

            return System.Net.WebUtility.HtmlDecode(artist);
        }

        private string ExtractAlbum(HtmlNode rowNode, List<HtmlNode> musicLinks)
        {
            var album = musicLinks?.Count > 2 ? musicLinks[2]?.InnerText?.Trim() : null;

            if (string.IsNullOrEmpty(album))
            {
                album = rowNode.SelectSingleNode(".//music-link[contains(@class, 'album')]")?.InnerText?.Trim();
            }

            return System.Net.WebUtility.HtmlDecode(album);
        }

        private string ExtractDuration(HtmlNode rowNode, List<HtmlNode> spans)
        {
            var duration = spans?.FirstOrDefault(span =>
                System.Text.RegularExpressions.Regex.IsMatch(span.InnerText?.Trim() ?? "", @"^\d+:\d+$")
            )?.InnerText?.Trim();

            if (string.IsNullOrEmpty(duration))
            {
                var timeMatch = System.Text.RegularExpressions.Regex.Match(
                    rowNode.InnerText, @"\b\d+:\d+\b"
                );
                duration = timeMatch.Success ? timeMatch.Value : null;
            }

            return duration;
        }
    }
}
