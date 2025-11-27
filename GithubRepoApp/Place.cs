using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GithubRepoApp
{
    //Representerar en plats från zippopotam API
    public class Place
    {
        [JsonPropertyName("place name")]
        public string PlaceName { get; set; }

        [JsonPropertyName("longitude")]
        public string Longitude { get; set; }

        [JsonPropertyName("latitude")]
        public string Latitude { get; set; }

        [JsonPropertyName("post code")]
        public string PostCode { get; set; }
    }
}
