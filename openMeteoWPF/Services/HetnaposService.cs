using openMeteoWPF.Model;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace openmeteowpf.Services
{
    internal class HetnaposService
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<Hetnapos> GetHetnapos(string url)
        {
            Hetnapos data = await client.GetFromJsonAsync<Hetnapos>(url);
            return data;
        }
    }
}