using Microsoft.EntityFrameworkCore;
using MoodPlaylistGenerator.Data;
using MoodPlaylistGenerator.Data.Entities;

namespace MoodPlaylistGenerator.Services
{
    public class MoodService
    {
        private readonly ApplicationDbContext _context;

        public MoodService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Mood>> GetAllMoodsAsync()
        {
            return await _context.Moods
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Mood?> GetMoodByIdAsync(int moodId)
        {
            return await _context.Moods.FindAsync(moodId);
        }
    }
}