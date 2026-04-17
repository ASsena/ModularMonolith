using EGeek.Purchase.Checkout;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace EGeek.Purchase.Infra.Payment
{

    internal class PaymentApi : IPayment
    {
        private HttpClient _client;
        private string? _url;

        public PaymentApi(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _client = httpClientFactory.CreateClient();
            _url = configuration.GetValue<string>("Purchase:PaymentApiUrl");
        }

        public async Task<(bool, string)> Process(
            decimal amount,
            string cardNumber,
            string cardHolderName,
            DateTime expirationDate,
            string cvv)
        {
            var body = new
            {
                amount,
                cardNumber,
                cardHolderName,
                expirationDate,
                cvv
            };

            var json = JsonSerializer.Serialize(body);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync($"{_url}/process-payment", content);
            response.EnsureSuccessStatusCode();
            var responsePayment = await response.Content.ReadFromJsonAsync<ResponsePayment>();
            return (responsePayment?.Approved ?? false, responsePayment?.Message ?? "Unknown error");   
        }
    }
}
