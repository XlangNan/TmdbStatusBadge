using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TmdbStatusBadge.Tmdb
{
    public class TmdbTvDetail
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Returning Series / Ended / Canceled / In Production / Planned
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("number_of_episodes")]
        public int NumberOfEpisodes { get; set; }

        [JsonPropertyName("number_of_seasons")]
        public int NumberOfSeasons { get; set; }

        [JsonPropertyName("next_episode_to_air")]
        public TmdbEpisodeRef? NextEpisodeToAir { get; set; }

        [JsonPropertyName("seasons")]
        public List<TmdbSeasonRef> Seasons { get; set; } = new();

        /// <summary>出品国家的 ISO 3166-1 代码，比如 ["CN"]、["US"]、["KR"]</summary>
        [JsonPropertyName("origin_country")]
        public List<string> OriginCountry { get; set; } = new();

        /// <summary>原始语言的 ISO 639-1 代码，比如 "zh"、"en"、"ko"、"ja"</summary>
        [JsonPropertyName("original_language")]
        public string OriginalLanguage { get; set; } = string.Empty;

        public bool IsEnded => Status is "Ended" or "Canceled";
    }

    public class TmdbEpisodeRef
    {
        [JsonPropertyName("air_date")]
        public string? AirDate { get; set; }

        [JsonPropertyName("season_number")]
        public int SeasonNumber { get; set; }

        [JsonPropertyName("episode_number")]
        public int EpisodeNumber { get; set; }
    }

    public class TmdbSeasonRef
    {
        [JsonPropertyName("season_number")]
        public int SeasonNumber { get; set; }

        [JsonPropertyName("episode_count")]
        public int EpisodeCount { get; set; }
    }
}
