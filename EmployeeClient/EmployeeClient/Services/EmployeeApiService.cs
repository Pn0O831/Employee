using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeClient.Models;
using System.Net.Http.Json;
using System.Net.Http;

namespace EmployeeClient.Services
{
    internal class EmployeeApiService
    {
        private readonly HttpClient _http;
        public EmployeeApiService()
        {
            _http = new HttpClient()
            {
                BaseAddress = new Uri("https://localhost:7178/") //APIに併せて変更
            };
        }

        //一覧取得
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<Employee>>("api/employee");
        }

        //追加
        public async Task AddAsync(Employee employee)
        {
            await _http.PostAsJsonAsync("api/employee", employee);
        }

        //更新
        public async Task UpdateAsync(Employee employee)
        {
            await _http.PutAsJsonAsync($"api/employee/{employee.Id}", employee);
        }

        //削除
        public async Task DeleteAsync(int id)
        {
            await _http.DeleteAsync($"api/employee/{id}");
        }
    }
}
