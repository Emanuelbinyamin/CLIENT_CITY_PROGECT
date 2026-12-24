using Clients.Model;
using System.Text.Json;
using System.Text;

namespace Clients.Blazor.Services
{
    public class ClientService
    {
        //attribute type of HttpClient,
        private readonly HttpClient _httpClient;

        //constructor action that accepts a parameter of this type and places it in an attribute
        public ClientService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // כתובת השירות אליו פונים
        const string URL = "https://localhost:7160/api/Clients";

        // כל הפניות שלנו מול ה-היי.פי.איי צריכות להיות אסינכרוניות - TASK

        // #####################################################################################################################################################################
        public async Task<bool> Create(Client curClient)
        {
            var content = new StringContent(JsonSerializer.Serialize(curClient),
            Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(URL, content);
            return response.IsSuccessStatusCode;
        }

        // #####################################################################################################################################################################
        public async Task<List<Client>?> Read()
        {
            //An asynchronous operation that /addresses\ the API service,
            //+ /receives\ a JSON string from it
            //+ /returns\ a list of client.


            // כתובת השירות אליו פונים
            //כדי שיהיה יותר נוח לשנות ערך פרמטר זה, נפריד את הערך שלו למשתנה נפרד
            var response = await _httpClient.GetAsync(URL);

            // קבלת תשובה משירות זה ושמירה שלה
            response.EnsureSuccessStatusCode();

            // Reading the response as a JSON string,
            // adding a custom changing to a list of Country objects
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, };

            return JsonSerializer.Deserialize<List<Client>>(jsonString, options);
        }

        // #####################################################################################################################################################################
        public async Task<bool> Update(Client curClient)// עדכון משימה // The reference will be to an API of type Put - the information should be sent to it in content. and send him an ID.
        {
            var content = new StringContent(JsonSerializer.Serialize(curClient), Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{URL}/{curClient.Id}", content);
            return response.IsSuccessStatusCode;
        }
        

        // #####################################################################################################################################################################
        public async Task<bool> Delete(int id)// מחיקת משימה // The reference will be to the Delete type API - only an identifier (id) is sent to it.
        {
            var response = await _httpClient.DeleteAsync($"{URL}/{id}");
            return response.IsSuccessStatusCode;
        }

        // #####################################################################################################################################################################
        // #####################################################################################################################################################################
    }
}
