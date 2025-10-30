using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

//example: browse to https://api.github.com/users/verowrede/repos

namespace GitHubOSINTScraper.Models
{
    public class GitHubRepo
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("html_url")]
        public string HtmlUrl { get; set; }

        [JsonProperty("language")]
        public string Language { get; set; }

        [JsonProperty("stargazers_count")]
        public int Stars { get; set; }

        [JsonProperty("forks_count")]
        public int Forks { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("updated_at")]
        public string UpdatedAt { get; set; }

        [JsonProperty("pushed_at")]
        public string PushedAt { get; set; }
    }
}