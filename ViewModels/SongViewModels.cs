using System.ComponentModel.DataAnnotations;
using MoodPlaylistGenerator.Data.Entities;

namespace MoodPlaylistGenerator.ViewModels
{
    public class CreateSongViewModel
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Artist { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Album { get; set; }

        [Range(1900, 2100)]
        public int? Year { get; set; }

        [Url]
        [StringLength(500)]
        [Display(Name = "YouTube URL")]
        public string? YouTubeUrl { get; set; }

        [Display(Name = "Upload Local Media File")]
        public IFormFile? MediaFile { get; set; }

        [Display(Name = "Media Source")]
        public string MediaSource { get; set; } = "youtube"; // "youtube" or "local"

        [Required]
        [Display(Name = "Moods")]
        public List<int> SelectedMoodIds { get; set; } = new();

        public List<Mood> AvailableMoods { get; set; } = new();
    }

    public class EditSongViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Artist { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Album { get; set; }

        [Range(1900, 2100)]
        public int? Year { get; set; }

        [Url]
        [StringLength(500)]
        [Display(Name = "YouTube URL")]
        public string? YouTubeUrl { get; set; }

        [Display(Name = "Upload New Media File")]
        public IFormFile? MediaFile { get; set; }

        [Display(Name = "Media Source")]
        public string MediaSource { get; set; } = "youtube"; // "youtube" or "local"

        // Current media info (for display)
        public string? CurrentMediaType { get; set; }
        public string? CurrentFileName { get; set; }
        public bool HasLocalMedia { get; set; }

        [Required]
        [Display(Name = "Moods")]
        public List<int> SelectedMoodIds { get; set; } = new();

        public List<Mood> AvailableMoods { get; set; } = new();
    }

    public class SongListViewModel
    {
        public List<Song> Songs { get; set; } = new();
        public List<Mood> Moods { get; set; } = new();
        public int? FilterByMood { get; set; }
        public string? SearchTerm { get; set; }
    }

    public class SongDetailsViewModel
    {
        public Song Song { get; set; } = null!;
        public List<Playlist> UserPlaylists { get; set; } = new();
        public string? YouTubeEmbedUrl { get; set; }
        public string? LocalMediaUrl { get; set; }
        public bool HasLocalMedia { get; set; }
        public bool HasYouTubeUrl { get; set; }
        public string? MediaType { get; set; }
        public string? RickRollVideoId { get; set; } = "dQw4w9WgXcQ"; // Rick Roll video ID as fallback
    }
}