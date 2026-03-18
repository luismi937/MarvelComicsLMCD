using MarvelComicsLMCD.Models;
using Newtonsoft.Json;
using System.Net;

namespace MarvelComicsLMCD.Services
{
    public class ServicesComics
    {
        public async Task<ComicList> GetComicsAsync(string query)
        {
            WebClient client = new WebClient();
            client.Headers["content-type"] = "application/json";
            string url = "https://marvel.emreparker.com/v1/search/issues?q=" + query + "&limit=10";
            string data = await client.DownloadStringTaskAsync(url);
            ComicList comics = JsonConvert.DeserializeObject<ComicList>(data);
            return comics;
        }
    }
}
