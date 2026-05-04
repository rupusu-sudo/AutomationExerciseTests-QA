using Microsoft.Playwright;
using AutomationExerciseTests.Base;

namespace AutomationExerciseTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public class CheckoutTests : BaseTest
{
    private const string NumeTest   = "Falcoi Ionut";
    private const string ParolaTest = "Test1234!";

    private string GenerateUniqueEmail(string prefix) =>
        $"{prefix}.{DateTime.Now.Ticks}@mailinator.com";

    private async Task AdaugaUnProdusInCos()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("button:has-text('Continue Shopping')").ClickAsync();
    }

    private async Task CompleteazaPlata()
    {
        await Page.FillAsync("[data-qa='name-on-card']", "Falcoi Ionut");
        await Page.FillAsync("[data-qa='card-number']", "4111111111111111");
        await Page.FillAsync("[data-qa='cvc']", "123");
        await Page.FillAsync("[data-qa='expiry-month']", "12");
        await Page.FillAsync("[data-qa='expiry-year']", "2027");
        var payBtn = Page.Locator("[data-qa='pay-button']");
        await payBtn.ScrollIntoViewIfNeededAsync();
        await payBtn.ClickAsync();
        await Page.WaitForURLAsync("**/payment_done/**", new() { Timeout = 30000 });
    }

    [Test]
    public async Task TC14_RegisterInTimpulCheckout()
    {
        await AdaugaUnProdusInCos();
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Page.ClickAsync("text=Register / Login");

        var email = GenerateUniqueEmail("falcoi.tc14");
        await CreeazaCont(NumeTest, email, ParolaTest);
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Expect(Page.Locator("#address_delivery")).ToBeVisibleAsync();
        await Page.FillAsync("textarea[name='message']", "Test TC14");
        await Page.ClickAsync("text=Place Order");
        await CompleteazaPlata();
        await VerificaComandaPlasata();
        await StergemContul();
    }

    [Test]
    public async Task TC15_RegisterInainteDeCheckout()
    {
        var email = GenerateUniqueEmail("falcoi.tc15");
        await CreeazaCont(NumeTest, email, ParolaTest);
        await AdaugaUnProdusInCos();
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Expect(Page.Locator("#address_delivery")).ToBeVisibleAsync();
        await Page.FillAsync("textarea[name='message']", "Test TC15");
        await Page.ClickAsync("text=Place Order");
        await CompleteazaPlata();
        await VerificaComandaPlasata();
        await StergemContul();
    }

    [Test]
    public async Task TC16_LoginInainteDeCheckout()
    {
        var email = GenerateUniqueEmail("falcoi.tc16");
        await CreeazaCont(NumeTest, email, ParolaTest);
        await Page.ClickAsync("text=Logout");
        await Logheaza(email, ParolaTest);
        await Expect(Page.Locator("li:has-text('Logged in as')")).ToBeVisibleAsync();
        await AdaugaUnProdusInCos();
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Page.FillAsync("textarea[name='message']", "Test TC16");
        await Page.ClickAsync("text=Place Order");
        await CompleteazaPlata();
        await VerificaComandaPlasata();
        await StergemContul();
    }

    [Test]
    public async Task TC23_AdresaLaCheckout()
    {
        var email = GenerateUniqueEmail("falcoi.tc23");
        await CreeazaCont(NumeTest, email, ParolaTest);
        await AdaugaUnProdusInCos();
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Expect(Page.Locator("#address_delivery")).ToContainTextAsync("Ionut");
        await Expect(Page.Locator("#address_invoice")).ToContainTextAsync("Ionut");
        await StergemContul();
    }

    [Test]
    public async Task TC24_DownloadInvoice()
    {
        var email = GenerateUniqueEmail("falcoi.tc24");
        await CreeazaCont(NumeTest, email, ParolaTest);
        await AdaugaUnProdusInCos();
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.ClickAsync("text=Proceed To Checkout");
        await Page.FillAsync("textarea[name='message']", "Test TC24");
        await Page.ClickAsync("text=Place Order");
        await CompleteazaPlata();
        await VerificaComandaPlasata();

        var downloadTask = Page.WaitForDownloadAsync();
        await Page.ClickAsync("text=Download Invoice");
        var download = await downloadTask;
        Assert.That(download.SuggestedFilename, Is.Not.Empty);

        await Page.ClickAsync("[data-qa='continue-button']");
        await StergemContul();
    }
}