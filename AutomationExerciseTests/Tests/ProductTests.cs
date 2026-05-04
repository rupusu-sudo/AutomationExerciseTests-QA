using AutomationExerciseTests.Base;
using Microsoft.Playwright;

namespace AutomationExerciseTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public class ProductTests : BaseTest
{
    private string GenerateUniqueEmail(string prefix) => $"{prefix}.{DateTime.Now.Ticks}@mailinator.com";

    [Test]
    public async Task TC08_PaginaDetaliiProdus_ArTrebuiSaArateToteInformatiile()
    {
        await Page.ClickAsync("a[href='/products']");
        await Expect(Page.Locator("h2.title.text-center"))
            .ToContainTextAsync("All Products");

        await Page.Locator("a[href*='/product_details']").First.ClickAsync();

        await Expect(Page.Locator(".product-information h2")).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information p")
            .Filter(new() { HasText = "Category" })).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information span span"))
            .ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information p")
            .Filter(new() { HasText = "Availability" })).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information p")
            .Filter(new() { HasText = "Condition" })).ToBeVisibleAsync();
        await Expect(Page.Locator(".product-information p")
            .Filter(new() { HasText = "Brand" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC09_CautareProdus_ArTrebuiSaReturnezeProdusePotrivite()
    {
        await Page.ClickAsync("a[href='/products']");

        await Page.FillAsync("#search_product", "top");
        await Page.ClickAsync("#submit_search");

        await Expect(Page.Locator("h2.title.text-center"))
            .ToContainTextAsync("Searched Products");

        var rezultate = Page.Locator(".productinfo.text-center");
        Assert.That(await rezultate.CountAsync(), Is.GreaterThan(0),
            "Nu a gasit niciun produs");
    }

    [Test]
    public async Task TC18_FiltrareCategorie_ArTrebuiSaArateProduseleCorecte()
    {
        await Expect(Page.Locator(".left-sidebar")).ToBeVisibleAsync();

        await Page.ClickAsync("text=Women");
        await Page.ClickAsync("a[href='/category_products/1']");

        await Expect(Page.Locator(".title.text-center"))
            .ToContainTextAsync("Women - Dress Products");
    }

    [Test]
    public async Task TC19_FiltrareBrand_ArTrebuiSaArateProduseleCorecte()
    {
        await Page.ClickAsync("a[href='/products']");
        await Expect(Page.Locator(".brands-name")).ToBeVisibleAsync();

        var primulBrand = Page.Locator(".brands-name ul li a").First;
        await primulBrand.ClickAsync();

        await Expect(Page.Locator(".title.text-center"))
            .ToContainTextAsync("Brand");

        var aldoileaBrand = Page.Locator(".brands-name ul li a").Nth(1);
        await aldoileaBrand.ClickAsync();

        await Expect(Page.Locator(".features_items")).ToBeVisibleAsync();
    }

    [Test]
    public async Task TC21_AdaugaReview_TrebuieSaAparagMesajSucces()
    {
        await Page.ClickAsync("a[href='/products']");
        await Page.Locator("a[href*='/product_details']").First.ClickAsync();

        await Expect(Page.Locator("text=Write Your Review")).ToBeVisibleAsync();

        await Page.FillAsync("#name", "Falcoi Ionut");
        await Page.FillAsync("#email", GenerateUniqueEmail("review"));
        await Page.FillAsync("#review", "Produs foarte bun, recomandat! Calitate excelenta.");
        await Page.ClickAsync("#button-review");

        await Expect(Page.Locator("text=Thank you for your review."))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC22_AdaugaDinRecommended_TrebuieSaAparagInCos()
    {
        await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
        await Page.WaitForTimeoutAsync(1000);

        await Expect(Page.Locator("text=RECOMMENDED ITEMS")).ToBeVisibleAsync();

        await Page.Locator(".recommended_items .add-to-cart").First.ClickAsync();
        await Page.Locator("u:has-text('View Cart')").ClickAsync();

        var randuriCos = Page.Locator("tbody tr");
        Assert.That(await randuriCos.CountAsync(), Is.GreaterThan(0),
            "Produsul din Recommended Items nu s-a adaugat in cos");
    }

    [Test]
    public async Task Extra08_NavigareCategoriiMultiple_WomenSiMen()
    {
        // Women -> prima subcategorie
        // Dam click pe categoria principala sa se extinda (are un icon +)
        await Page.ClickAsync("a[href='#Women']");
        await Page.WaitForTimeoutAsync(500); // Asteptam sa se extinda animatia
        
        await Page.Locator("#Women a").First.ClickAsync();
        await Expect(Page.Locator(".title.text-center")).ToContainTextAsync("Women");

        var produseWomen = Page.Locator(".features_items .col-sm-4");
        Assert.That(await produseWomen.CountAsync(), Is.GreaterThan(0), "Nu sunt produse in categoria Women");

        // Men -> prima subcategorie
        await Page.ClickAsync("a[href='#Men']");
        await Page.WaitForTimeoutAsync(500);
        
        await Page.Locator("#Men a").First.ClickAsync();
        await Expect(Page.Locator(".title.text-center")).ToContainTextAsync("Men");

        var produseMen = Page.Locator(".features_items .col-sm-4");
        Assert.That(await produseMen.CountAsync(), Is.GreaterThan(0), "Nu sunt produse in categoria Men");
    }

    [Test]
    public async Task Extra09_DetaliiMultipleProduse_ToateTrebuieSaAibaInfoComplete()
    {
        await Page.ClickAsync("a[href='/products']");

        var viewButtons = Page.Locator("a[href*='/product_details']");
        var totalProduse = Math.Min(await viewButtons.CountAsync(), 3);

        for (int i = 0; i < totalProduse; i++)
        {
            await Page.ClickAsync("a[href='/products']");
            await Page.Locator("a[href*='/product_details']").Nth(i).ClickAsync();

            // Fiecare produs trebuie sa aiba nume, pret si disponibilitate
            await Expect(Page.Locator(".product-information h2")).ToBeVisibleAsync();
            await Expect(Page.Locator(".product-information span span")).ToBeVisibleAsync();
            await Expect(Page.Locator(".product-information p")
                .Filter(new() { HasText = "Availability" })).ToBeVisibleAsync();
        }
    }
}