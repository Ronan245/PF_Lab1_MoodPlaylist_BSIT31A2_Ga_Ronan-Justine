using System.ComponentModel.DataAnnotations;
using MoodPlaylistGenerator.Data.Entities;

namespace MoodPlaylistGenerator.ViewModels
{
    public class CreatePlaylistViewModel
    {
        [Required]
        [StringLength(200)]
        [Display(Name = "Playlist Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Mood")]
        public int MoodId { get; set; }

        public List<Mood> AvailableMoods { get; set; } = new();
    }

    public class EditPlaylistViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Playlist Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Mood")]
        public int MoodId { get; set; }

        public List<Mood> AvailableMoods { get; set; } = new();
    }

    public class PlaylistDetailsViewModel
    {
        public Playlist Playlist { get; set; } = null!;
        public List<Song> AvailableSongs { get; set; } = new();
        public int? SongToAdd { get; set; }
    }

    public class PlaylistListViewModel
    {
        public List<Playlist> Playlists { get; set; } = new();
        public List<Mood> Moods { get; set; } = new();
        public int? FilterByMood { get; set; }
        public string? SearchTerm { get; set; }
    }
}