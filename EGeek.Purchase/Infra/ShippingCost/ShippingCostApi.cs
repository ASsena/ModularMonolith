using EGeek.Catalog.Contract;
using EGeek.Purchase.Checkout;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace EGeek.Purchase.Infra.ShippingCost
{

    internal class ShippingCostApi : IShippingCost
    {
        private HttpClient _client;
        private string? _url;

        public ShippingCostApi(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _client = httpClientFactory.CreateClient();
            _url = configuration.GetValue<string>("Purchase:ShippingCostApiUrl");
        }

        public async Task<decimal> GetCost(List<GetProductResponse> products, string zipCode)
        {
            var bodyItems =  new List<BodyItem>();

            foreach (var product in products) 
            {
                var bodyItem = new BodyItem(
                    WeightInGrams: product.WeightInGrams,
                    HeightInCm: product.HeightInCentimeters,
                    WidthInCm: product.WidthInCentimeters
                );
                
                bodyItems.Add(bodyItem);
        
            }


            var body = new BodyShippingCost(zipCode, bodyItems);

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync($"{_url}/calculate-shipping", content);

            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadFromJsonAsync<ResponseShippingCost>();

            return responseContent.Cost;

        }
    }
}
