using System.Text.Json;

namespace GithubRepoApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("Välj ett alternativ\n");
                Console.WriteLine("1. Github repos");
                Console.WriteLine("2. Zippopotam");
                Console.WriteLine("3. Avsluta programmet");

                ConsoleKeyInfo key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.D1:
                        Console.Clear();
                        await GitHub();
                        Console.WriteLine("\n\nTryck på valrfri knapp för att återgå till menyn.");
                        Console.ReadKey(true);
                        break;

                    case ConsoleKey.D2:
                        Console.Clear();
                        await Zippopotam();
                        Console.WriteLine("\n\nTryck på valrfri knapp för att återgå till menyn.");
                        Console.ReadKey(true);
                        break;

                    case ConsoleKey.D3:
                        Console.Clear();
                        Console.WriteLine("Programmet avslutas...");
                        running = false;
                        break;

                    default:
                        Console.Clear();
                        Console.WriteLine("Felaktig input!");
                        Console.WriteLine("\n\nTryck på valrfri knapp för att återgå till menyn.");
                        Console.ReadKey(true);
                        break;
                }
            }
        }
        static async Task<List<Repo>> GetRepositoriesAsync(HttpClient client)
        {
            //Hämtar data som stream från API:et
            await using Stream stream =
                await client.GetStreamAsync("/orgs/dotnet/repos");

            //Deserializerar JSON till lista av Repo-objekt
            var repos = await JsonSerializer.DeserializeAsync<List<Repo>>(stream);
            return repos ?? new();
        }

        static async Task<Zippopotam> GetZippopotamLocationAsync(HttpClient zippopotamClient)
        {
            //Hämtar data som stream från API:et
            await using Stream stream =
                await zippopotamClient.GetStreamAsync("/us/nj/montvale");
            //Deserializerar JSON till Zippopotam-objekt
            var zippo = await JsonSerializer.DeserializeAsync<Zippopotam>(stream);
            return zippo ?? new();
        }

        static async Task GitHub()
        {
            //Skapar HttpClient med github som baseadress
            HttpClient client = new()
            {
                BaseAddress = new Uri("https://api.github.com"),
                Timeout = TimeSpan.FromSeconds(30)
            };

            client.DefaultRequestHeaders.Add("User-Agent", "GithubRepoApp"); //Behövs för åtkomst

            //Hämtar github repositories
            var repos = await GetRepositoriesAsync(client);

            for (int i = 0; i < repos.Count; i++)
            {
                Console.WriteLine($"Name: {repos[i].Name}");
                Console.WriteLine($"Homepage: {repos[i].Homepage}");
                Console.WriteLine($"GitHub: {repos[i].HtmlUrl}");
                Console.WriteLine($"Description: {repos[i].Description}");
                Console.WriteLine($"Watchers: {repos[i].Watchers}");
                Console.WriteLine($"Last push: {repos[i].PushedAt}\n");
            }
        }
        static async Task Zippopotam()
        {
            //Skapar HttpClient med zippopotam som baseadress
            HttpClient zippopotamClient = new()
            {
                BaseAddress = new Uri("https://api.zippopotam.us"),
                Timeout = TimeSpan.FromSeconds(30)
            };

            //Hämtar zippopotam platsinfo
            var location = await GetZippopotamLocationAsync(zippopotamClient);
            Console.WriteLine($"Country: {location.Country}");
            Console.WriteLine($"State: {location.State}");
            Console.WriteLine($"Place: {location.PlaceName}"); //Printar ut country, state och place med för mer info
            Console.WriteLine($"Post Code: {location.Places[0].PostCode}"); //Postnummer
            Console.WriteLine($"Latitude: {location.Places[0].Latitude}"); //Latitud
            Console.WriteLine($"Longitude: {location.Places[0].Longitude}"); //Longitud
        }
    }
}
