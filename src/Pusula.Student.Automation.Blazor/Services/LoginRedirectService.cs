using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Blazor.Services
{
    public class LoginRedirectService
    {
        private readonly NavigationManager _navigation;
        private readonly AuthenticationStateProvider _authProvider;

        public LoginRedirectService(NavigationManager navigation, AuthenticationStateProvider authProvider)
        {
            _navigation = navigation;
            _authProvider = authProvider;
        }

        public async Task RedirectAfterLoginAsync()
        {
            var state = await _authProvider.GetAuthenticationStateAsync();
            var user = state.User;

            if (user.Identity?.IsAuthenticated != true)
                return;

            if (user.IsInRole("Admin"))
            {
                _navigation.NavigateTo("/admin-dashboard");
            }
            else if (user.IsInRole("Teacher"))
            {
                _navigation.NavigateTo("/teacher-dashboard");
            }
            else
            {
                _navigation.NavigateTo("/student-dashboard");
            }
        }
    }
}
