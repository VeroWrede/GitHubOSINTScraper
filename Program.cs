using GitHubOSINTScraper.Services;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("=== GitHub OSINT Scraper - Quick Test ===\n");

// Create collector
var collector = new GitHubCollector();

// Test with a known user (myself)
Console.WriteLine("Testing with user: verowrede\n");

var user = await collector.GetUserProfile("verowrede");

if (user != null)
{
    Console.WriteLine("User Profile Retrieved Successfully!");
    Console.WriteLine($"Name: {user.Name}");
    Console.WriteLine($"Login: {user.Login}");
    Console.WriteLine($"Location: {user.Location}");
    Console.WriteLine($"Public Repos: {user.PublicRepos}");
    Console.WriteLine($"Followers: {user.Followers}");
}
else
{
    Console.WriteLine("Failed to retrieve user profile");
}

Console.WriteLine("\n--- Testing Repository Collection ---\n");

var repos = await collector.GetUserRepositories("verowrede");

Console.WriteLine($"Found {repos.Count} repositories");

if (repos.Count > 0)
{
    Console.WriteLine("\nFirst 3 repositories:");
    foreach (var repo in repos.Take(3))
    {
        Console.WriteLine($"  - {repo.Name} ({repo.Language ?? "N/A"}) - ⭐ {repo.Stars}");
    }
}

collector.Dispose();

Console.WriteLine("\nTest Complete! Press any key to exit...");
Console.ReadKey();
