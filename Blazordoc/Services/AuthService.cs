using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace blazordoc.Services
{
    public class AuthService
    {
        private readonly IJSRuntime _js;

        public string Token { get; set; } = "";
        public string Role { get; set; } = "";
        public string Name { get; set; } = "";
        public int UserId { get; set; } = 0;

        // Event to notify components when auth state changes
        public event Action? OnAuthStateChanged;

        public AuthService(IJSRuntime js)
        {
            _js = js;
        }

        private void NotifyStateChanged() => OnAuthStateChanged?.Invoke();

        public async Task SaveLogin(string token,
            string role, string name, int id)
        {
            Token = token;
            Role = role;
            Name = name;
            UserId = id;

            try
            {
                await _js.InvokeVoidAsync("localStorage.setItem", "token", token);
                await _js.InvokeVoidAsync("localStorage.setItem", "role", role);
                await _js.InvokeVoidAsync("localStorage.setItem", "name", name);
                await _js.InvokeVoidAsync("localStorage.setItem", "userId", id.ToString());
            }
            catch
            {
                // Fallback in environments where JSRuntime might not be ready yet
            }

            NotifyStateChanged();
        }

        public async Task<int> GetUserId()
        {
            if (UserId == 0)
            {
                try
                {
                    var storedId = await _js.InvokeAsync<string>("localStorage.getItem", "userId");
                    if (int.TryParse(storedId, out int parsedId))
                    {
                        UserId = parsedId;
                    }
                }
                catch
                {
                    // Fallback
                }
            }
            return UserId;
        }

        public async Task<string> GetRole()
        {
            if (string.IsNullOrEmpty(Role))
            {
                try
                {
                    Role = await _js.InvokeAsync<string>("localStorage.getItem", "role") ?? "";
                }
                catch
                {
                    // Fallback
                }
            }
            return Role;
        }

        public async Task<string> GetName()
        {
            if (string.IsNullOrEmpty(Name))
            {
                try
                {
                    Name = await _js.InvokeAsync<string>("localStorage.getItem", "name") ?? "";
                }
                catch
                {
                    // Fallback
                }
            }
            return Name;
        }

        public async Task<bool> IsLoggedIn()
        {
            if (string.IsNullOrEmpty(Token))
            {
                try
                {
                    Token = await _js.InvokeAsync<string>("localStorage.getItem", "token") ?? "";
                }
                catch
                {
                    // Fallback
                }
            }
            return !string.IsNullOrEmpty(Token);
        }

        public async Task Logout()
        {
            Token = "";
            Role = "";
            Name = "";
            UserId = 0;

            try
            {
                await _js.InvokeVoidAsync("localStorage.removeItem", "token");
                await _js.InvokeVoidAsync("localStorage.removeItem", "role");
                await _js.InvokeVoidAsync("localStorage.removeItem", "name");
                await _js.InvokeVoidAsync("localStorage.removeItem", "userId");
            }
            catch
            {
                // Fallback
            }

            NotifyStateChanged();
        }
    }
}