using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        await GetAdvice();
    }

    static async Task GetAdvice()
    {
        string url = "https://api.adviceslip.com/advice";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);

                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();

                var adviceResponse = JsonSerializer.Deserialize<AdviceResponse>(json);

                Console.WriteLine("Conselho de Hoje:");
                Console.WriteLine(adviceResponse.slip.advice);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao consumir a API:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}

public class AdviceResponse
{
    public Slip slip { get; set; }
}

public class Slip
{
    public int id { get; set; }
    public string advice { get; set; }
}