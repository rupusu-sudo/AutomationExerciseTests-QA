using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.IO;

namespace AutomationExerciseTests.Base;

public class BaseTest : PageTest
{
    protected string BaseUrl => "https://automationexercise.com";

    [SetUp]
    public async Task MergemLaHomepage()
    {
        await Page.RouteAsync("**/*google-analytics*", route => route.AbortAsync());
        await Page.RouteAsync("**/*doubleclick*", route => route.AbortAsync());

        await Page.GotoAsync(BaseUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });
        await InchidePopupCookies();
    }

    [TearDown]
    public async Task SalveazaScreenshotLaFail()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            var nume = TestContext.CurrentContext.Test.Name;
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var screenshotPath = Path.Combine(baseDir, $"failure_{nume}.png");
            try
            {
                await Page.ScreenshotAsync(new() { Path = screenshotPath });
                TestContext.AddTestAttachment(screenshotPath, "Screenshot la fail");
            }
            catch { }
        }
    }

    private async Task InchidePopupCookies()
    {
        try
        {
            var butonConsent = Page.Locator(".fc-button.fc-cta-consent");
            await butonConsent.WaitForAsync(new() { Timeout = 3000 });
            if (await butonConsent.IsVisibleAsync())
                await butonConsent.ClickAsync();
        }
        catch { }
    }

    protected async Task InchideAds()
    {
        try
        {
            var closeButton = Page.Locator("ins.adsbygoogle + div#dismiss-button, #dismiss-button");
            if (await closeButton.IsVisibleAsync())
                await closeButton.ClickAsync();
        }
        catch { }
    }

    protected async Task Logheaza(string email, string parola)
    {
        await Page.GotoAsync(BaseUrl + "/login");
        await Page.WaitForSelectorAsync("[data-qa='login-email']", new() { Timeout = 15000 });
        await Page.FillAsync("[data-qa='login-email']", email);
        await Page.FillAsync("[data-qa='login-password']", parola);

        var loginBtn = Page.Locator("[data-qa='login-button']");
        await loginBtn.ScrollIntoViewIfNeededAsync();
        await loginBtn.ClickAsync();
    }

    protected async Task CreeazaCont(string nume, string email, string parola)
    {
        if (!Page.Url.Contains("/login"))
            await Page.GotoAsync(BaseUrl + "/login");

        var nameInput = Page.Locator("[data-qa='signup-name']");
        await nameInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });

        await nameInput.FillAsync(nume);
        await Page.FillAsync("[data-qa='signup-email']", email);

        var signupBtn = Page.Locator("[data-qa='signup-button']");
        await signupBtn.ScrollIntoViewIfNeededAsync();
        await signupBtn.ClickAsync();

        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Expect(Page.Locator("text=Enter Account Information")).ToBeVisibleAsync(new() { Timeout = 15000 });

        await Page.CheckAsync("#id_gender1");
        await Page.FillAsync("[data-qa='password']", parola);
        await Page.SelectOptionAsync("[data-qa='days']", "10");
        await Page.SelectOptionAsync("[data-qa='months']", "5");
        await Page.SelectOptionAsync("[data-qa='years']", "1995");

        await Page.FillAsync("[data-qa='first_name']", "Ionut");
        await Page.FillAsync("[data-qa='last_name']", "Falcoi");
        await Page.FillAsync("[data-qa='address']", "Strada Libertatii nr 10");
        await Page.SelectOptionAsync("[data-qa='country']", "United States");
        await Page.FillAsync("[data-qa='state']", "California");
        await Page.FillAsync("[data-qa='city']", "Los Angeles");
        await Page.FillAsync("[data-qa='zipcode']", "90001");
        await Page.FillAsync("[data-qa='mobile_number']", "0740123456");

        var createBtn = Page.Locator("[data-qa='create-account']");
        await createBtn.ScrollIntoViewIfNeededAsync();
        await createBtn.ClickAsync();

        await Expect(Page.Locator("h2[data-qa='account-created']")).ToBeVisibleAsync(new() { Timeout = 10000 });
        await Page.ClickAsync("[data-qa='continue-button']");
    }

    protected async Task VerificaComandaPlasata()
    {
        var locatorSucces = Page.Locator("[data-qa='order-placed'], h2.title, p")
            .Filter(new() { HasText = "Order", Visible = true }).First;
        await Expect(locatorSucces).ToBeVisibleAsync(new() { Timeout = 30000 });
    }

    protected async Task StergemContul()
    {
        await Page.ClickAsync("text=Delete Account");
        await InchideAds();
        await Page.WaitForLoadStateAsync();

        await Expect(Page.Locator("h2[data-qa='account-deleted']")).ToBeVisibleAsync();

        await Page.ClickAsync("[data-qa='continue-button']");
        await Page.WaitForLoadStateAsync();
    }
}