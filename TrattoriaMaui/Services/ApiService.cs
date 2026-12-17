using System.Net.Http.Json;
using TrattoriaMaui.Models;

namespace TrattoriaMaui.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;


        #if ANDROID
        private const string BaseUrl = "http://10.0.2.2:5044/api";
        #else
        private const string BaseUrl = "https://localhost:7006/api";
        #endif



        public ApiService()
        {
           
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (sender, cert, chain, errors) => true
            };
            _http = new HttpClient(handler);
        }

        
        public async Task<List<Category>> GetMenuAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync < List < Category>>($"{BaseUrl}/Menu") ?? new();
            }
            catch
            {
                return new();
            }
        }

        
        public async Task<List<Models.Guest>> GetGuestsAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync <List<Models.Guest>>($"{BaseUrl}/Guests") ?? new();
            }
            catch
            {
                return new();
            }
        }

        
        public async Task<List<Order>> GetOrdersAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync < List < Order>>($"{BaseUrl}/Orders") ?? new();
            }
            catch
            {
                return new();
            }
        }

        // УПРАВЛЕНИЕ ГОСТЯМИ 
        public async Task<bool> DeleteGuestAsync(int guestId)
        {
            var response = await _http.DeleteAsync($"{BaseUrl}/Guests/{guestId}");
            return response.IsSuccessStatusCode;
        }

        // УПРАВЛЕНИЕ БЛЮДАМИ 
        public async Task<bool> UpdateDishPriceAsync(int dishId, decimal newPrice)
        {
            var response = await _http.PatchAsJsonAsync($"{BaseUrl}/Menu/dishes/{dishId}/price", newPrice);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteDishAsync(int dishId)
        {
            var response = await _http.DeleteAsync($"{BaseUrl}/Menu/dishes/{dishId}");
            return response.IsSuccessStatusCode;
        }

        // УПРАВЛЕНИЕ ЗАКАЗАМИ 
        public async Task<bool> CloseOrderAsync(int orderId)
        {
            var response = await _http.PatchAsync($"{BaseUrl}/Orders/{orderId}/close", null);
            return response.IsSuccessStatusCode;
        }

        internal async Task<List<Guest>> GetGuestAsync()
        {
            throw new NotImplementedException();
        }


        // РЕГИСТРАЦИЯ АДМИНИСТРАТОРА
        public async Task<HttpResponseMessage> RegisterAdminAsync(
            RegisterEmployeeRequest request)
        {
            return await _http.PostAsJsonAsync(
                $"{BaseUrl}/Auth/register-admin", request);
        }

        // РЕГИСТРАЦИЯ ОФИЦИАНТА
        public async Task<HttpResponseMessage> RegisterWaiterAsync(
            RegisterEmployeeRequest request)
        {
            return await _http.PostAsJsonAsync(
                $"{BaseUrl}/Auth/register-waiter", request);
        }

        // ВХОД АДМИНИСТРАТОРА
        public async Task<HttpResponseMessage> LoginAdminAsync(
            LoginEmployeeRequest request)
        {
            return await _http.PostAsJsonAsync(
                $"{BaseUrl}/Auth/login-admin", request);
        }

        // ВХОД ОФИЦИАНТА
        public async Task<HttpResponseMessage> LoginWaiterAsync(
            LoginEmployeeRequest request)
        {
            return await _http.PostAsJsonAsync(
                $"{BaseUrl}/Auth/login-waiter", request);
        }



    }


}