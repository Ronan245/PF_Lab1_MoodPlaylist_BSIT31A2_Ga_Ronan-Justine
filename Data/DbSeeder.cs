using MoodPlaylistGenerator.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MoodPlaylistGenerator.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed test user if no users exist
            if (!await context.Users.AnyAsync())
            {
                var testUser = new User
                {
                    Email = "demo@moodplaylist.com",
                    Username = "demo",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo123"),
                    CreatedAt = DateTime.UtcNow
                };

                context.Users.Add(testUser);
                await context.SaveChangesAsync();
            }

            // Seed some sample songs and playlists for demo user
            var demoUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "demo");
            if (demoUser != null && !await context.Songs.AnyAsync(s => s.UserId == demoUser.Id))
            {
                var happyMood = await context.Moods.FirstOrDefaultAsync(m => m.Name == "Happy");
                var sadMood = await context.Moods.FirstOrDefaultAsync(m => m.Name == "Sad");
                var relaxedMood = await context.Moods.FirstOrDefaultAsync(m => m.Name == "Relaxed");

                if (happyMood != null && sadMood != null && relaxedMood != null)
                {
                    var songs = new[]
                    {
                        new Song { Title = "Happy Song", Artist = "Demo Artist", Album = "Demo Album", Year = 2024, UserId = demoUser.Id, CreatedAt = DateTime.UtcNow },
                        new Song { Title = "Sad Ballad", Artist = "Demo Artist", Album = "Demo Album", Year = 2024, UserId = demoUser.Id, CreatedAt = DateTime.UtcNow },
                        new Song { Title = "Relaxing Tune", Artist = "Demo Artist", Album = "Demo Album", Year = 2024, UserId = demoUser.Id, CreatedAt = DateTime.UtcNow }
                    };

                    context.Songs.AddRange(songs);
                    await context.SaveChangesAsync();

                    // Add mood associations
                    var songMoods = new[]
                    {
                        new SongMood { SongId = songs[0].Id, MoodId = happyMood.Id },
                        new SongMood { SongId = songs[1].Id, MoodId = sadMood.Id },
                        new SongMood { SongId = songs[2].Id, MoodId = relaxedMood.Id }
                    };

                    context.SongMoods.AddRange(songMoods);
                    await context.SaveChangesAsync();

                    // Create sample playlists
                    var playlists = new[]
                    {
                        new Playlist { Name = "My Happy Songs", Description = "Upbeat tracks to boost mood", UserId = demoUser.Id, MoodId = happyMood.Id, CreatedAt = DateTime.UtcNow },
                        new Playlist { Name = "Chill Vibes", Description = "Relaxing music for unwinding", UserId = demoUser.Id, MoodId = relaxedMood.Id, CreatedAt = DateTime.UtcNow }
                    };

                    context.Playlists.AddRange(playlists);
                    await context.SaveChangesAsync();

                    // Add songs to playlists
                    var playlistSongs = new[]
                    {
                        new PlaylistSong { PlaylistId = playlists[0].Id, SongId = songs[0].Id, Order = 1 },
                        new PlaylistSong { PlaylistId = playlists[1].Id, SongId = songs[2].Id, Order = 1 }
                    };

                    context.PlaylistSongs.AddRange(playlistSongs);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}