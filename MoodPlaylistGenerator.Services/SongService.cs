using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using MoodPlaylistGenerator.Data;
using MoodPlaylistGenerator.Data.Entities;

namespace MoodPlaylistGenerator.Services
{
    public class SongService
    {
        private readonly ApplicationDbContext _context;
        private readonly MediaService _mediaService;

        public SongService(ApplicationDbContext context, MediaService mediaService)
        {
            _context = context;
            _mediaService = mediaService;
        }

        public async Task<List<Song>> GetUserSongsAsync(int userId)
        {
            return await _context.Songs
                .Include(s => s.SongMoods)
                    .ThenInclude(sm => sm.Mood)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<Song?> GetSongByIdAsync(int songId, int userId)
        {
            return await _context.Songs
                .Include(s => s.SongMoods)
                    .ThenInclude(sm => sm.Mood)
                .FirstOrDefaultAsync(s => s.Id == songId && s.UserId == userId);
        }

        public async Task<List<Song>> SearchSongsAsync(int userId, string searchTerm)
        {
            return await _context.Songs
                .Include(s => s.SongMoods)
                    .ThenInclude(sm => sm.Mood)
                .Where(s => s.UserId == userId && 
                           (s.Title.Contains(searchTerm) || 
                            s.Artist.Contains(searchTerm) || 
                            (s.Album != null && s.Album.Contains(searchTerm))))
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Song>> GetSongsByMoodAsync(int userId, int moodId)
        {
            return await _context.Songs
                .Include(s => s.SongMoods)
                    .ThenInclude(sm => sm.Mood)
                .Where(s => s.UserId == userId && s.SongMoods.Any(sm => sm.MoodId == moodId))
                .OrderByDescending(s => s.CreatedAt)
                .ToListAsync();
        }

        public async Task<Song> CreateSongAsync(string title, string artist, string? album, int? year, string? youTubeUrl, int userId, List<int> moodIds)
        {
            var song = new Song
            {
                Title = title,
                Artist = artist,
                Album = album,
                Year = year,
                YouTubeUrl = youTubeUrl,
                UserId = userId,
                MediaType = string.IsNullOrEmpty(youTubeUrl) ? null : "youtube",
                CreatedAt = DateTime.UtcNow
            };

            _context.Songs.Add(song);
            await _context.SaveChangesAsync();

            // Add mood associations
            foreach (var moodId in moodIds)
            {
                var songMood = new SongMood
                {
                    SongId = song.Id,
                    MoodId = moodId
                };
                _context.SongMoods.Add(songMood);
            }

            await _context.SaveChangesAsync();
            return song;
        }

        public async Task<Song> CreateSongWithMediaAsync(string title, string artist, string? album, int? year, string? youTubeUrl, IFormFile? mediaFile, int userId, List<int> moodIds)
        {
            var song = new Song
            {
                Title = title,
                Artist = artist,
                Album = album,
                Year = year,
                YouTubeUrl = youTubeUrl,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            // First save to get the song ID
            _context.Songs.Add(song);
            await _context.SaveChangesAsync();

            // Handle media file if provided
            if (mediaFile != null)
            {
                if (_mediaService.IsValidMediaFile(mediaFile, out var mediaType, out var errorMessage))
                {
                    var result = await _mediaService.SaveMediaFileAsync(mediaFile, userId, song.Id);
                    if (result.success)
                    {
                        song.LocalFilePath = result.filePath;
                        song.FileName = result.fileName;
                        song.MediaType = mediaType;
                        song.FileSizeBytes = mediaFile.Length;
                    }
                    else
                    {
                        throw new InvalidOperationException(result.errorMessage ?? "Failed to save media file");
                    }
                }
                else
                {
                    throw new InvalidOperationException(errorMessage);
                }
            }
            else if (!string.IsNullOrEmpty(youTubeUrl))
            {
                song.MediaType = "youtube";
            }

            // Add mood associations
            foreach (var moodId in moodIds)
            {
                var songMood = new SongMood
                {
                    SongId = song.Id,
                    MoodId = moodId
                };
                _context.SongMoods.Add(songMood);
            }

            await _context.SaveChangesAsync();
            return song;
        }

        public async Task<bool> UpdateSongAsync(int songId, int userId, string title, string artist, string? album, int? year, string? youTubeUrl, List<int> moodIds)
        {
            var song = await _context.Songs
                .Include(s => s.SongMoods)
                .FirstOrDefaultAsync(s => s.Id == songId && s.UserId == userId);

            if (song == null)
                return false;

            // Update song properties
            song.Title = title;
            song.Artist = artist;
            song.Album = album;
            song.Year = year;
            song.YouTubeUrl = youTubeUrl;

            // Update media type if YouTube URL changed
            if (!string.IsNullOrEmpty(youTubeUrl) && song.MediaType != "audio" && song.MediaType != "video")
            {
                song.MediaType = "youtube";
            }

            // Remove existing mood associations
            _context.SongMoods.RemoveRange(song.SongMoods);

            // Add new mood associations
            foreach (var moodId in moodIds)
            {
                var songMood = new SongMood
                {
                    SongId = song.Id,
                    MoodId = moodId
                };
                _context.SongMoods.Add(songMood);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateSongWithMediaAsync(int songId, int userId, string title, string artist, string? album, int? year, string? youTubeUrl, IFormFile? newMediaFile, List<int> moodIds)
        {
            var song = await _context.Songs
                .Include(s => s.SongMoods)
                .FirstOrDefaultAsync(s => s.Id == songId && s.UserId == userId);

            if (song == null)
                return false;

            // Update basic song properties
            song.Title = title;
            song.Artist = artist;
            song.Album = album;
            song.Year = year;
            song.YouTubeUrl = youTubeUrl;

            // Handle new media file if provided
            if (newMediaFile != null)
            {
                // Delete old local media file if exists
                if (!string.IsNullOrEmpty(song.LocalFilePath))
                {
                    _mediaService.DeleteMediaFile(song.LocalFilePath);
                }

                // Save new media file
                if (_mediaService.IsValidMediaFile(newMediaFile, out var mediaType, out var errorMessage))
                {
                    var result = await _mediaService.SaveMediaFileAsync(newMediaFile, userId, song.Id);
                    if (result.success)
                    {
                        song.LocalFilePath = result.filePath;
                        song.FileName = result.fileName;
                        song.MediaType = mediaType;
                        song.FileSizeBytes = newMediaFile.Length;
                    }
                    else
                    {
                        throw new InvalidOperationException(result.errorMessage ?? "Failed to save media file");
                    }
                }
                else
                {
                    throw new InvalidOperationException(errorMessage);
                }
            }
            else if (!string.IsNullOrEmpty(youTubeUrl) && song.MediaType != "audio" && song.MediaType != "video")
            {
                song.MediaType = "youtube";
            }

            // Remove existing mood associations
            _context.SongMoods.RemoveRange(song.SongMoods);

            // Add new mood associations
            foreach (var moodId in moodIds)
            {
                var songMood = new SongMood
                {
                    SongId = song.Id,
                    MoodId = moodId
                };
                _context.SongMoods.Add(songMood);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteSongAsync(int songId, int userId)
        {
            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == songId && s.UserId == userId);

            if (song == null)
                return false;

            _context.Songs.Remove(song);
            await _context.SaveChangesAsync();
            return true;
        }

        public Task<string?> ExtractVideoIdFromUrl(string youTubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youTubeUrl))
                return Task.FromResult<string?>(null);

            try
            {
                var uri = new Uri(youTubeUrl);
                
                // Handle different YouTube URL formats
                if (uri.Host.Contains("youtube.com") || uri.Host.Contains("www.youtube.com"))
                {
                    var query = uri.Query;
                    if (query.Contains("v="))
                    {
                        var start = query.IndexOf("v=") + 2;
                        var end = query.IndexOf("&", start);
                        var videoId = end == -1 ? query.Substring(start) : query.Substring(start, end - start);
                        return Task.FromResult<string?>(videoId);
                    }
                }
                else if (uri.Host.Contains("youtu.be"))
                {
                    return Task.FromResult<string?>(uri.AbsolutePath.TrimStart('/'));
                }
            }
            catch (UriFormatException)
            {
                return Task.FromResult<string?>(null);
            }

            return Task.FromResult<string?>(null);
        }

        public Task<bool> IsValidYouTubeUrl(string youTubeUrl)
        {
            if (string.IsNullOrWhiteSpace(youTubeUrl))
                return Task.FromResult(false);

            try
            {
                var uri = new Uri(youTubeUrl);
                return Task.FromResult(uri.Host.Contains("youtube.com") || 
                       uri.Host.Contains("www.youtube.com") || 
                       uri.Host.Contains("youtu.be"));
            }
            catch (UriFormatException)
            {
                return Task.FromResult(false);
            }
        }

        public bool HasValidMediaSource(Song song)
        {
            // Check if song has a valid YouTube URL
            if (!string.IsNullOrEmpty(song.YouTubeUrl))
            {
                return IsValidYouTubeUrl(song.YouTubeUrl).Result;
            }

            // Check if song has a valid local media file
            if (!string.IsNullOrEmpty(song.LocalFilePath))
            {
                return _mediaService.MediaFileExists(song.LocalFilePath);
            }

            return false;
        }

        public string GetRickRollFallbackVideoId()
        {
            return "dQw4w9WgXcQ"; // The classic Rick Roll video ID
        }

        public async Task<bool> DeleteSongWithMediaAsync(int songId, int userId)
        {
            var song = await _context.Songs
                .FirstOrDefaultAsync(s => s.Id == songId && s.UserId == userId);

            if (song == null)
                return false;

            // Delete local media file if exists
            if (!string.IsNullOrEmpty(song.LocalFilePath))
            {
                _mediaService.DeleteMediaFile(song.LocalFilePath);
            }

            _context.Songs.Remove(song);
            await _context.SaveChangesAsync();
            return true;
        }

        public List<string> GetSupportedMediaFormats()
        {
            return _mediaService.GetSupportedFormats();
        }
    }
}
