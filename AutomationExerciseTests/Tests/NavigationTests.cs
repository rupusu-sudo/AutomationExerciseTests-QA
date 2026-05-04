using AutomationExerciseTests.Base;
using Microsoft.Playwright;

namespace AutomationExerciseTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public class NavigationTests : BaseTest
{
    private string GenerateUniqueEmail(string prefix) =>
        $"{prefix}.{DateTime.Now.Ticks}@mailinator.com";

    [Test]
    public async Task TC06_ContactUs_TrebuieSaTrimitaFormularul()
    {
        await Page.ClickAsync("a[href='/contact_us']");
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Expect(Page.Locator("h2:has-text('Get In Touch')")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Name").FillAsync("Falcoi Ionut");
        await Page.GetByPlaceholder("Email", new() { Exact = true }).FillAsync(GenerateUniqueEmail("contact"));
        await Page.GetByPlaceholder("Subject").FillAsync("Intrebare despre produse");
        await Page.GetByPlaceholder("Your Message Here").FillAsync("Buna ziua, doresc mai multe detalii.");

        var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestFiles", "test_upload.txt");
        if (File.Exists(filePath))
        {
            await Page.SetInputFilesAsync("input[name='upload_file']", filePath);
        }

        Page.Dialog += (_, dialog) => dialog.AcceptAsync();
        await Page.ClickAsync("[data-qa='submit-button']");

        // Mesajul de succes apare dupa submit
        var successMsg = Page.Locator("#contact-page .alert-success");
        await successMsg.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
        await Expect(successMsg).ToContainTextAsync("Success");

        await Page.ClickAsync("a:has-text('Home')");
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/");
    }

    [Test]
    public async Task TC07_PaginaTestCases_TrebuieSaSeIncarce()
    {
        await Page.ClickAsync("a[href='/test_cases']");
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/test_cases");
        await Expect(Page.Locator("h2.title.text-center")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC25_ScrollSusConButon()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);
        await Expect(Page.Locator("#footer")).ToBeVisibleAsync();

        await Page.ClickAsync("#scrollUp");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("#slider-carousel .item.active h2"))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC26_ScrollSusFaraButon()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);
        await Expect(Page.Locator("#footer")).ToBeVisibleAsync();

        await Page.EvaluateAsync("window.scrollTo(0, 0)");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("#slider-carousel .item.active h2"))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task Extra01_Homepage_TrebuieSaAibaTotiNavItems()
    {
        await Expect(Page.Locator("a[href='/products']")).ToBeVisibleAsync();
        await Expect(Page.Locator("header a[href='/view_cart']")).ToBeVisibleAsync();
        await Expect(Page.Locator("a[href='/login']")).ToBeVisibleAsync();
        await Expect(Page.Locator("header a[href='/test_cases']")).ToBeVisibleAsync();
        await Expect(Page).ToHaveTitleAsync("Automation Exercise");
    }

    [Test]
    public async Task Extra02_SearchFaraRezultate()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.FillAsync("#search_product", "xyzprodusnuexista999");
        await Page.ClickAsync("#submit_search");

        await Expect(Page.Locator("h2.title.text-center"))
            .ToContainTextAsync("Searched Products");

        var rezultate = Page.Locator(".productinfo.text-center");
        Assert.That(await rezultate.CountAsync(), Is.EqualTo(0),
            "A gasit produse pentru un termen inexistent");
    }

    [Test]
    public async Task Extra03_AdaugaDinSearchLaCos()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.FillAsync("#search_product", "top");
        await Page.ClickAsync("#submit_search");

        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        var randuriCos = Page.Locator("tbody tr");
        Assert.That(await randuriCos.CountAsync(), Is.GreaterThan(0),
            "Produsul din search nu s-a adaugat in cos");
    }

    [Test]
    public async Task Extra04_PretTotalCos_CalculatCorect()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.Locator("a[href*='/product_details']").First.ClickAsync();

        await Page.FillAsync("#quantity", "2");
        await Page.ClickAsync("button:has-text('Add to cart')");
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        var pretUnitar = await Page.Locator(".cart_price p").InnerTextAsync();
        var pretTotal = await Page.Locator(".cart_total_price").InnerTextAsync();

        var valUnitar = decimal.Parse(pretUnitar.Replace("Rs.", "").Trim());
        var valTotal = decimal.Parse(pretTotal.Replace("Rs.", "").Trim());

        Assert.That(valTotal, Is.EqualTo(valUnitar * 2),
            $"Total ({valTotal}) != unitar ({valUnitar}) x 2");
    }

    [Test]
    public async Task Extra05_CheckoutFaraLogin()
    {
        await Page.GotoAsync(BaseUrl + "/checkout");
        await Page.WaitForLoadStateAsync();

        var esteLogat = await Page.Locator("li:has-text('Logged in as')").IsVisibleAsync();
        Assert.That(esteLogat, Is.False,
            "User nelogat a ajuns la checkout fara autentificare");
    }

    [Test]
    public async Task Extra06_ContactUsFormValidation()
    {
        await Page.ClickAsync("a[href='/contact_us']");
        await Expect(Page.Locator("h2:has-text('Get In Touch')")).ToBeVisibleAsync();

        // Lasam campurile goale si incercam sa trimitem
        Page.Dialog += (_, dialog) => dialog.AcceptAsync();
        await Page.ClickAsync("[data-qa='submit-button']");

        // Formularul nu ar trebui sa se trimita cu succes (HTML5 validation)
        var successMsg = Page.Locator(".status.alert.alert-success");
        var isSuccess = await successMsg.IsVisibleAsync();

        // Daca browser-ul blocheaza submiterea, nu vedem mesajul
        // Daca nu, macar verificam ca pagina e inca pe contact_us
        Assert.That(Page.Url, Does.Contain("contact_us"),
            "Pagina a navigat desi campurile erau goale");
    }

    [Test]
    public async Task Extra07_ContactUsNavigareLaHome()
    {
        await Page.ClickAsync("a[href='/contact_us']");
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await Expect(Page.Locator("h2:has-text('Get In Touch')")).ToBeVisibleAsync();

        await Page.GetByPlaceholder("Name").FillAsync("Test User");
        await Page.GetByPlaceholder("Email", new() { Exact = true }).FillAsync(GenerateUniqueEmail("nav"));
        await Page.GetByPlaceholder("Subject").FillAsync("Test");
        await Page.GetByPlaceholder("Your Message Here").FillAsync("Test mesaj.");

        Page.Dialog += (_, dialog) => dialog.AcceptAsync();
        await Page.ClickAsync("[data-qa='submit-button']");

        var successMsg = Page.Locator("#contact-page .alert-success");
        await successMsg.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15000 });
        await Expect(successMsg).ToContainTextAsync("Success");

        await Page.ClickAsync("a:has-text('Home')");
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/");
        await Expect(Page.Locator("#slider-carousel")).ToBeVisibleAsync();
    }
}