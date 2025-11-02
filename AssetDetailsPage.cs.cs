using Microsoft.Playwright;
using System.Threading.Tasks;

namespace SnipeIt.Playwright.Pages
{
    public class AssetDetailsPage
    {
        private readonly IPage _page;
        public AssetDetailsPage(IPage page) => _page = page;

        // Locators
        private ILocator AssetName => _page.Locator(".page-title");
        private ILocator StatusField => _page.Locator("text=Status").Locator("xpath=../following-sibling::td");
        private ILocator HistoryTab => _page.Locator("a:has-text('History')");
        private ILocator HistoryTable => _page.Locator("#history");

        // Actions
        public async Task ValidateAssetDetailsAsync(string expectedName, string expectedStatus)
        {
            var nameText = await AssetName.InnerTextAsync();
            var statusText = await StatusField.InnerTextAsync();

            NUnit.Framework.Assert.That(nameText, Does.Contain(expectedName));
            NUnit.Framework.Assert.That(statusText, Does.Contain(expectedStatus));
        }

        public async Task ValidateHistoryAsync(string expectedEntry)
        {
            await HistoryTab.ClickAsync();
            await _page.WaitForSelectorAsync("#history");
            var historyContent = await HistoryTable.InnerTextAsync();
            NUnit.Framework.Assert.That(historyContent, Does.Contain(expectedEntry));
        }
    }
}
