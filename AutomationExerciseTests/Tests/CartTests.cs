using AutomationExerciseTests.Base;

namespace AutomationExerciseTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public class CartTests : BaseTest
{
    private string GenerateUniqueEmail(string prefix) => $"{prefix}.{DateTime.Now.Ticks}@mailinator.com";

    [Test]
    public async Task TC10_SubscriptionHomepage_TrebuieSaConfirmeAbonarea()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("text=SUBSCRIPTION")).ToBeVisibleAsync();

        await Page.FillAsync("#susbscribe_email", GenerateUniqueEmail("subscribe"));
        await Page.ClickAsync("#subscribe");

        await Expect(Page.Locator("text=You have been successfully subscribed!"))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC11_SubscriptionCartPage_TrebuieSaConfirmeAbonarea()
    {
        await Page.ClickAsync("a[href='/view_cart']");
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("text=SUBSCRIPTION")).ToBeVisibleAsync();

        await Page.FillAsync("#susbscribe_email", GenerateUniqueEmail("subscribe.cart"));
        await Page.ClickAsync("#subscribe");

        await Expect(Page.Locator("text=You have been successfully subscribed!"))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC12_AdaugaDouaProduse_AmbeleTrebuieSaApara()
    {
        await Page.ClickAsync("a[href='/products']");

        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("button:has-text('Continue Shopping')").ClickAsync();

        await Page.Locator(".product-image-wrapper").Nth(1).HoverAsync();
        await Page.Locator(".product-image-wrapper").Nth(1)
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        var randuriCos = Page.Locator("tbody tr");
        Assert.That(await randuriCos.CountAsync(), Is.EqualTo(2),
            "In cos ar trebui sa fie 2 produse");
    }

    [Test]
    public async Task TC13_AdaugaProdusCantitate4_CosulTrebuieSaArate4()
    {
        await Page.Locator("a[href*='/product_details']").First.ClickAsync();

        await Page.FillAsync("#quantity", "4");
        await Page.ClickAsync("button:has-text('Add to cart')");
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        await Expect(Page.Locator(".cart_quantity button")).ToHaveTextAsync("4");
    }

    [Test]
    public async Task TC17_StergeProdusulDinCos_CosTrebuieSaFieGol()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        await Page.Locator("a.cart_quantity_delete").First.ClickAsync();

        await Expect(Page.Locator("b:has-text('Cart is empty!')")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC20_ProduseInCosRamanDupaLogin()
    {
        string emailTest = GenerateUniqueEmail("falcoi.tc20");
        await CreeazaCont("Falcoi Ionut", emailTest, "Test1234!");
        await Page.ClickAsync("text=Logout");

        // Adaugam produs fara login
        await Page.ClickAsync("a[href='/products']");
        await Page.FillAsync("#search_product", "top");
        await Page.ClickAsync("#submit_search");
        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("button:has-text('Continue Shopping')").ClickAsync();

        await Logheaza(emailTest, "Test1234!");

        await Page.ClickAsync("a[href='/view_cart']");
        var randuriCos = Page.Locator("tbody tr");
        Assert.That(await randuriCos.CountAsync(), Is.GreaterThan(0),
            "Cosul e gol dupa login - produsul s-a pierdut");

        await StergemContul();
    }

    [Test]
    public async Task Extra10_AdaugaAcelasProdusDe2Ori_CantitateTrebuieSaCresca()
    {
        await Page.ClickAsync("a[href='/products']");

        // Adaugam acelasi produs de 2 ori
        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("button:has-text('Continue Shopping')").ClickAsync();

        await Page.Locator(".product-image-wrapper").First.HoverAsync();
        await Page.Locator(".product-image-wrapper").First
            .Locator(".add-to-cart").First.ClickAsync();
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        // Verificam ca avem un singur rand in cos cu cantitate 2
        var randuriCos = Page.Locator("tbody tr");
        var count = await randuriCos.CountAsync();
        Assert.That(count, Is.EqualTo(1), "Ar trebui sa fie un singur produs in cos");

        var cantitate = await Page.Locator(".cart_quantity button").First.InnerTextAsync();
        Assert.That(cantitate, Is.EqualTo("2"), "Cantitatea ar trebui sa fie 2");
    }
}