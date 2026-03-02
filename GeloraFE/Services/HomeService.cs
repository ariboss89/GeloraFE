using System;
using System.Net.Http;
using GeloraFE.Models;
using Newtonsoft.Json;
using static System.Net.Mime.MediaTypeNames;

namespace GeloraFE.Services
{
	public class HomeService
	{
        private string _secretKey;
        HttpClient httpClient = new HttpClient();
        HttpResponseMessage response;

        public HomeService(IConfiguration configuration)
        {
            _secretKey = configuration.GetValue<string>("ApiSettings:ApiUrl");
        }

        public List<VenueResponse> GetVenuesById(int? Id)
        {
            VenueResponse venueResponse = new VenueResponse();
            List<VenueResponse> listVenueResponse = new List<VenueResponse>();
            string getVenuesUrl = $"{_secretKey}/{Id}";

            try
            {
                httpClient = new HttpClient();
                response = httpClient.GetAsync(getVenuesUrl).GetAwaiter().GetResult();
                string result = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                listVenueResponse = JsonConvert.DeserializeObject<List<VenueResponse>>(result);
                return listVenueResponse;

            }
            catch (Exception ex)
            {
                if (response != null)
                {
                    var statusCode = response.StatusCode;
                    var errorContent = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    Console.WriteLine($"Error {statusCode}: {errorContent}, Message: {ex}");
                }

                throw;
            }
        }

    }
}

