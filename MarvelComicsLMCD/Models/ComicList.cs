using Newtonsoft.Json;

namespace MarvelComicsLMCD.Models
{
    public class ComicList
    {
        [JsonProperty("Items")]
        public List<Comic> Comics { get; set; }
    }
}
