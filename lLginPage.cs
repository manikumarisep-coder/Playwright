using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SnipeIt.Playwright.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        public LoginPage(IPage page) => _page = page;

        // Locators
        private ILocator UsernameInput => _page.Locator("input[name='username']");
        private ILocator PasswordInput => _page.Locator("input[name='password']");
        private ILocator SubmitButton => _page.Locator("button[type='submit']");

        // Actions
        public async Task NavigateAsync() =>
            await _page.GotoAsync("https://demo.snipeitapp.com/login");

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await SubmitButton.ClickAsync();
            await _page.WaitForURLAsync("**/dashboard");
        }
    }
}