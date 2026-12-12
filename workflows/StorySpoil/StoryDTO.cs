using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace StorySpoilTests
{
    public class StoryDTO
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = null!;

        [JsonPropertyName("description")]
        public string Description { get; set; } = null!;

        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
