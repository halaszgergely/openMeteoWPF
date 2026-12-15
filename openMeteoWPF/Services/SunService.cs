using openMeteoWPF.Model;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace openMeteoWPF.Services
{
    internal class SunService
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<sun> GetSun(string url)
        {
            sun data = await client.GetFromJsonAsync<sun>(url);
            return data;
        }
    }
}