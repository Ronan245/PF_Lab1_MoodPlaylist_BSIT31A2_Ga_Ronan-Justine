using Microsoft.EntityFrameworkCore;
using MoodPlaylistGenerator.Data;
using MoodPlaylistGenerator.Data.Entities;

namespace MoodPlaylistGenerator.Services
{
    public class PlaylistService
    {
        private readonly ApplicationDbContext _context;

        public PlaylistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Playlist>> GetUserPlaylistsAsync(int userId)
        {
            return await _context.Playlists
                .Include(p => p.Mood)
                .Include(p => p.PlaylistSongs)
                    .ThenInclude(ps => ps.Song)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistByIdAsync(int playlistId, int userId)
        {
            return await _context.Playlists
                .Include(p => p.Mood)
                .Include(p => p.PlaylistSongs)
                    .ThenInclude(ps => ps.Song)
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);
        }

        public async Task<Playlist> CreatePlaylistAsync(string name, string? description, int userId, int moodId)
        {
            var playlist = new Playlist
            {
                Name = name,
                Description = description,
                UserId = userId,
                MoodId = moodId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Playlists.Add(playlist);
            await _context.SaveChangesAsync();

            return playlist;
        }

        public async Task<bool> UpdatePlaylistAsync(int playlistId, int userId, string name, string? description, int moodId)
        {
            var playlist = await _context.Playlists
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                return false;

            playlist.Name = name;
            playlist.Description = description;
            playlist.MoodId = moodId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePlaylistAsync(int playlistId, int userId)
        {
            var playlist = await _context.Playlists
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                return false;

            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddSongToPlaylistAsync(int playlistId, int songId, int userId)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistSongs)
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                return false;

            var song = await _context.Songs.FindAsync(songId);
            if (song == null)
                return false;

            // Check if song is already in playlist
            if (playlist.PlaylistSongs.Any(ps => ps.SongId == songId))
                return false;

            var nextOrder = playlist.PlaylistSongs.Count > 0 
                ? playlist.PlaylistSongs.Max(ps => ps.Order) + 1 
                : 1;

            var playlistSong = new PlaylistSong
            {
                PlaylistId = playlistId,
                SongId = songId,
                Order = nextOrder
            };

            _context.PlaylistSongs.Add(playlistSong);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveSongFromPlaylistAsync(int playlistId, int songId, int userId)
        {
            var playlist = await _context.Playlists
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                return false;

            var playlistSong = await _context.PlaylistSongs
                .FirstOrDefaultAsync(ps => ps.PlaylistId == playlistId && ps.SongId == songId);

            if (playlistSong == null)
                return false;

            _context.PlaylistSongs.Remove(playlistSong);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReorderPlaylistSongsAsync(int playlistId, int userId, Dictionary<int, int> songOrderMap)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistSongs)
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.UserId == userId);

            if (playlist == null)
                return false;

            foreach (var playlistSong in playlist.PlaylistSongs)
            {
                if (songOrderMap.ContainsKey(playlistSong.SongId))
                {
                    playlistSong.Order = songOrderMap[playlistSong.SongId];
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}