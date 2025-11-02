using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using SnipeIt.Playwright.Pages;

namespace SnipeIt.Playwright.Tests
{
    [TestFixture]
    public class CreateAndVerifyMacbookAssetTest
    {
        private IPlaywright _playwright = null!;
        private IBrowser _browser = null!;
        private IPage _page = null!;

        [SetUp]
        public async Task Setup()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new() { Headless = true });
            var context = await _browser.NewContextAsync();
            _page = await context.NewPageAsync();
        }

        [TearDown]
        public async Task Teardown()
        {
            await _browser.CloseAsync();
            _playwright.Dispose();
        }

        [Test]
        public async Task CreateAndVerifyMacbookAsset()
        {
            var loginPage = new LoginPage(_page);
            await loginPage.NavigateAsync();
            await loginPage.LoginAsync("admin", "password");

            var assetsPage = new AssetsPage(_page);
            await assetsPage.NavigateAsync();

            var assetName = $"MacBook Pro 13\" {System.DateTime.Now:HHmmss}";
            await assetsPage.CreateAssetAsync(assetName, "Ready to Deploy");
            await assetsPage.SearchAssetAsync(assetName);
            await assetsPage.OpenAssetDetailsAsync(assetName);

            var detailsPage = new AssetDetailsPage(_page);
            await detailsPage.ValidateAssetDetailsAsync(assetName, "Ready to Deploy");
            await detailsPage.ValidateHistoryAsync("Created asset");
        }
    }
}
