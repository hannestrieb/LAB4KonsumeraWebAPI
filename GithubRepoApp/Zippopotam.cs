using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace GithubRepoApp
{
    //Representerar svar från zippopotam API
    public class Zippopotam
    {
        [JsonPropertyName("country")]
        public string Country { get; set; }

        [JsonPropertyName("country abbreviation")] //Används ej men har med ändå. USA = US
        public string CountryAbbreviation { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("state abbreviation")] //Används ej men har kvar ändå. New Jersey = NJ
        public string StateAbbreviation { get; set; }

        [JsonPropertyName("place name")]
        public string PlaceName { get; set; }

        [JsonPropertyName("places")]
        public List<Place> Places { get; set; }
    }
}
