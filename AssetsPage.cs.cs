using Microsoft.Playwright;
using System.Threading.Tasks;
using System;

namespace SnipeIt.Playwright.Pages
{
    public class AssetsPage
    {
        private readonly IPage _page;
        public AssetsPage(IPage page) => _page = page;

        // Locators
        private ILocator CreateAssetButton => _page.Locator("a:has-text('New')");
        private ILocator NameInput => _page.Locator("#name");
        private ILocator ModelSelect => _page.Locator("select[name='model_id']");
        private ILocator StatusSelect => _page.Locator("select[name='status_id']");
        private ILocator AssignedToSelect => _page.Locator("select[name='assigned_to']");
        private ILocator SaveButton => _page.Locator("button[type='submit']");

        private ILocator SearchInput => _page.Locator("input[type='search']");

        // Actions
        public async Task NavigateAsync()
        {
            await _page.GotoAsync("https://demo.snipeitapp.com/hardware");
        }

        public async Task CreateAssetAsync(string assetName, string statusName)
        {
            await CreateAssetButton.ClickAsync();

            await NameInput.FillAsync(assetName);
            await ModelSelect.SelectOptionAsync(new SelectOptionValue { Label = "MacBook Pro 13\"" });
            await StatusSelect.SelectOptionAsync(new SelectOptionValue { Label = statusName });

            // Assign to random user
            var users = await AssignedToSelect.Locator("option").AllInnerTextsAsync();
            var random = new Random();
            if (users.Count > 1)
            {
                await AssignedToSelect.SelectOptionAsync(new SelectOptionValue { Label = users[random.Next(1, users.Count)] });
            }

            await SaveButton.ClickAsync();
            await _page.WaitForURLAsync("**/hardware/*");
        }

        public async Task SearchAssetAsync(string assetName)
        {
            await NavigateAsync();
            await SearchInput.FillAsync(assetName);
            await _page.Keyboard.PressAsync("Enter");
            await _page.WaitForSelectorAsync($"text={assetName}");
        }

        public async Task OpenAssetDetailsAsync(string assetName)
        {
            await _page.ClickAsync($"a:has-text('{assetName}')");
            await _page.WaitForSelectorAsync("text=Asset Details");
        }
    }
}
