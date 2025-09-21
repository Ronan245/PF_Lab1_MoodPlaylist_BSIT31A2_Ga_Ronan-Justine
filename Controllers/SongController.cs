using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoodPlaylistGenerator.Services;
using MoodPlaylistGenerator.ViewModels;
using System.Security.Claims;

namespace MoodPlaylistGenerator.Controllers
{
    [Authorize]
    public class SongController : Controller
    {
        private readonly SongService _songService;
        private readonly MoodService _moodService;
        private readonly PlaylistService _playlistService;
        private readonly MediaService _mediaService;

        public SongController(SongService songService, MoodService moodService, PlaylistService playlistService, MediaService mediaService)
        {
            _songService = songService;
            _moodService = moodService;
            _playlistService = playlistService;
            _mediaService = mediaService;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userIdClaim) || !int.TryParse(userIdClaim, out int userId) || userId == 0)
            {
                throw new UnauthorizedAccessException("User is not properly authenticated or user ID is invalid.");
            }
            return userId;
        }

        public async Task<IActionResult> Index(int? filterByMood, string? searchTerm)
        {
            var userId = GetCurrentUserId();
            var songs = string.IsNullOrWhiteSpace(searchTerm) 
                ? await _songService.GetUserSongsAsync(userId)
                : await _songService.SearchSongsAsync(userId, searchTerm);

            if (filterByMood.HasValue)
            {
                songs = await _songService.GetSongsByMoodAsync(userId, filterByMood.Value);
            }

            var moods = await _moodService.GetAllMoodsAsync();

            var viewModel = new SongListViewModel
            {
                Songs = songs,
                Moods = moods,
                FilterByMood = filterByMood,
                SearchTerm = searchTerm
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = GetCurrentUserId();
            var song = await _songService.GetSongByIdAsync(id, userId);

            if (song == null)
                return NotFound();

            var userPlaylists = await _playlistService.GetUserPlaylistsAsync(userId);
            string? youTubeEmbedUrl = null;
            string? localMediaUrl = null;
            bool hasValidMedia = _songService.HasValidMediaSource(song);
            bool hasLocalMedia = !string.IsNullOrEmpty(song.LocalFilePath) && _mediaService.MediaFileExists(song.LocalFilePath);
            bool hasYouTubeUrl = !string.IsNullOrEmpty(song.YouTubeUrl);

            // Handle YouTube URL
            if (hasYouTubeUrl)
            {
                var videoId = await _songService.ExtractVideoIdFromUrl(song.YouTubeUrl);
                if (!string.IsNullOrEmpty(videoId))
                {
                    youTubeEmbedUrl = $"https://www.youtube.com/embed/{videoId}";
                }
            }

            // Handle local media file
            if (hasLocalMedia)
            {
                localMediaUrl = $"/{song.LocalFilePath}";
            }

            // If no valid media source, prepare Rick Roll fallback
            if (!hasValidMedia)
            {
                var rickRollVideoId = _songService.GetRickRollFallbackVideoId();
                youTubeEmbedUrl = $"https://www.youtube.com/embed/{rickRollVideoId}";
            }

            var viewModel = new SongDetailsViewModel
            {
                Song = song,
                UserPlaylists = userPlaylists,
                YouTubeEmbedUrl = youTubeEmbedUrl,
                LocalMediaUrl = localMediaUrl,
                HasLocalMedia = hasLocalMedia,
                HasYouTubeUrl = hasYouTubeUrl,
                MediaType = song.MediaType,
                RickRollVideoId = !hasValidMedia ? _songService.GetRickRollFallbackVideoId() : null
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var moods = await _moodService.GetAllMoodsAsync();

            var viewModel = new CreateSongViewModel
            {
                AvailableMoods = moods
            };

            ViewBag.SupportedFormats = _songService.GetSupportedMediaFormats();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSongViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Validate that either YouTube URL or media file is provided
                if (model.MediaSource == "youtube" && string.IsNullOrWhiteSpace(model.YouTubeUrl))
                {
                    ModelState.AddModelError(nameof(model.YouTubeUrl), "YouTube URL is required when YouTube is selected as media source.");
                }
                else if (model.MediaSource == "local" && (model.MediaFile == null || model.MediaFile.Length == 0))
                {
                    ModelState.AddModelError(nameof(model.MediaFile), "Media file is required when local media is selected as source.");
                }

                // Validate YouTube URL if provided
                if (!string.IsNullOrWhiteSpace(model.YouTubeUrl))
                {
                    var isValidUrl = await _songService.IsValidYouTubeUrl(model.YouTubeUrl);
                    if (!isValidUrl)
                    {
                        ModelState.AddModelError(nameof(model.YouTubeUrl), "Please enter a valid YouTube URL.");
                    }
                }

                // Validate media file if provided
                if (model.MediaFile != null)
                {
                    if (!_mediaService.IsValidMediaFile(model.MediaFile, out var mediaType, out var errorMessage))
                    {
                        ModelState.AddModelError(nameof(model.MediaFile), errorMessage);
                    }
                }

                if (ModelState.IsValid)
                {
                    var userId = GetCurrentUserId();
                    
                    try
                    {
                        var song = await _songService.CreateSongWithMediaAsync(
                            model.Title, 
                            model.Artist, 
                            model.Album, 
                            model.Year, 
                            model.MediaSource == "youtube" ? model.YouTubeUrl : null,
                            model.MediaSource == "local" ? model.MediaFile : null,
                            userId, 
                            model.SelectedMoodIds);
                        
                        TempData["Success"] = "Song created successfully!";
                        return RedirectToAction(nameof(Details), new { id = song.Id });
                    }
                    catch (InvalidOperationException ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                }
            }

            model.AvailableMoods = await _moodService.GetAllMoodsAsync();
            ViewBag.SupportedFormats = _songService.GetSupportedMediaFormats();
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var userId = GetCurrentUserId();
            var song = await _songService.GetSongByIdAsync(id, userId);

            if (song == null)
                return NotFound();

            var moods = await _moodService.GetAllMoodsAsync();
            var selectedMoodIds = song.SongMoods.Select(sm => sm.MoodId).ToList();

            var viewModel = new EditSongViewModel
            {
                Id = song.Id,
                Title = song.Title,
                Artist = song.Artist,
                Album = song.Album,
                Year = song.Year,
                YouTubeUrl = song.YouTubeUrl,
                SelectedMoodIds = selectedMoodIds,
                AvailableMoods = moods,
                MediaSource = !string.IsNullOrEmpty(song.LocalFilePath) ? "local" : "youtube",
                CurrentMediaType = song.MediaType,
                CurrentFileName = song.FileName,
                HasLocalMedia = !string.IsNullOrEmpty(song.LocalFilePath)
            };

            ViewBag.SupportedFormats = _songService.GetSupportedMediaFormats();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditSongViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Validate YouTube URL if provided
                if (!string.IsNullOrWhiteSpace(model.YouTubeUrl))
                {
                    var isValidUrl = await _songService.IsValidYouTubeUrl(model.YouTubeUrl);
                    if (!isValidUrl)
                    {
                        ModelState.AddModelError(nameof(model.YouTubeUrl), "Please enter a valid YouTube URL.");
                    }
                }

                // Validate media file if provided
                if (model.MediaFile != null)
                {
                    if (!_mediaService.IsValidMediaFile(model.MediaFile, out var mediaType, out var errorMessage))
                    {
                        ModelState.AddModelError(nameof(model.MediaFile), errorMessage);
                    }
                }

                if (ModelState.IsValid)
                {
                    var userId = GetCurrentUserId();
                    
                    try
                    {
                        bool success;
                        
                        if (model.MediaFile != null)
                        {
                            success = await _songService.UpdateSongWithMediaAsync(
                                model.Id, userId, model.Title, model.Artist, model.Album, 
                                model.Year, model.YouTubeUrl, model.MediaFile, model.SelectedMoodIds);
                        }
                        else
                        {
                            success = await _songService.UpdateSongAsync(
                                model.Id, userId, model.Title, model.Artist, model.Album, 
                                model.Year, model.YouTubeUrl, model.SelectedMoodIds);
                        }

                        if (success)
                        {
                            TempData["Success"] = "Song updated successfully!";
                            return RedirectToAction(nameof(Details), new { id = model.Id });
                        }

                        ModelState.AddModelError("", "Failed to update song.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                }
            }

            model.AvailableMoods = await _moodService.GetAllMoodsAsync();
            ViewBag.SupportedFormats = _songService.GetSupportedMediaFormats();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetCurrentUserId();
            var success = await _songService.DeleteSongWithMediaAsync(id, userId);

            if (success)
            {
                TempData["Success"] = "Song deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to delete song.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}