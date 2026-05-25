using System.Text.Json;

await FetchData();

static async Task FetchData()
    {
        using (HttpClient client = new HttpClient())
        {
            try
            {
                string url = "https://pokeapi.co/api/v2/region/kanto/";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();

                var region = JsonSerializer.Deserialize<Region>(responseBody);

                foreach (Location loc in region.locations)
                {
                    Console.WriteLine(loc.name);
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request error: {e.Message}");
            }
        }
    }

public class Location
{
    public int id { get; set; }
    public string? name {get; set; }
    public Region? region {get; set; }
}


public class Region
{
    public int id { get; set; }
    public Location[]? locations {get; set; }
    public string? name { get; set; }
}