using GitHubOSINTScraper.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GitHubOSINTScraper.Services
{
    public class GitHubCollector
    {
        private readonly HttpClient _httpClient;

        public GitHubCollector()
        {
            _httpClient = new HttpClient();
            // get User-Agent header (required by GitHub API)
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "GitHubOSINTScraper");
        }

        public async Task<GitHubUser?> GetUserProfile(string username)
        {
            try
            {
                string url = $"https://api.github.com/users/{username}";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: Unable to fetch user '{username}' (Status: {response.StatusCode})");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<GitHubUser>(json);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<GitHubRepo>> GetUserRepositories(string username)
        {
            try
            {
                string url = $"https://api.github.com/users/{username}/repos?per_page=100";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: Unable to fetch repositories (Status: {response.StatusCode})");
                    return new List<GitHubRepo>();
                }

                string json = await response.Content.ReadAsStringAsync();
                var repos = JsonConvert.DeserializeObject<List<GitHubRepo>>(json);
                return repos ?? new List<GitHubRepo>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching repositories: {ex.Message}");
                return new List<GitHubRepo>();
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}