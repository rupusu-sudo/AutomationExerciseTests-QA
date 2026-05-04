using AutomationExerciseTests.Base;

namespace AutomationExerciseTests.Tests;

[TestFixture]
[Parallelizable(ParallelScope.None)]
public class AuthTests : BaseTest
{
    private const string NumeTest   = "Falcoi Ionut";
    private const string ParolaTest = "Test1234!";

    private string GenerateUniqueEmail(string prefix) => $"{prefix}.{DateTime.Now.Ticks}@mailinator.com";

    [Test]
    public async Task TC01_InregistrareUserNou_TrebuieSaCreezeCont()
    {
        string emailTest = GenerateUniqueEmail("falcoi.tc01");
        await CreeazaCont(NumeTest, emailTest, ParolaTest);

        await Expect(Page.Locator("li:has-text('Logged in as')")).ToBeVisibleAsync();
        await StergemContul();
    }

    [Test]
    public async Task TC02_LoginCuDateCorecte_ArTrebuiSaMearga()
    {
        string emailTest = GenerateUniqueEmail("falcoi.tc02");
        await CreeazaCont(NumeTest, emailTest, ParolaTest);
        await Page.ClickAsync("text=Logout");

        await Logheaza(emailTest, ParolaTest);
        await Expect(Page.Locator("li:has-text('Logged in as')")).ToBeVisibleAsync();

        await StergemContul();
    }

    [Test]
    public async Task TC03_LoginCuDateGresite_ArTrebuiSaArateEroare()
    {
        await Logheaza("emailcarenuexista@test.com", "parolacompletgresita");

        await Expect(Page.Locator("p:has-text('Your email or password is incorrect!')"))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task TC04_Logout_ArTrebuiSaNeMuteLaPaginaDeLogin()
    {
        string emailTest = GenerateUniqueEmail("falcoi.tc04");
        await CreeazaCont(NumeTest, emailTest, ParolaTest);

        await Page.ClickAsync("text=Logout");
        await Expect(Page.Locator("text=Login to your account")).ToBeVisibleAsync();

        await Logheaza(emailTest, ParolaTest);
        await StergemContul();
    }

    [Test]
    public async Task TC05_InregistrareEmailExistent_ArTrebuiSaArateEroare()
    {
        string emailTest = GenerateUniqueEmail("falcoi.tc05");
        await CreeazaCont(NumeTest, emailTest, ParolaTest);
        await Page.ClickAsync("text=Logout");

        await Page.ClickAsync("text=Signup / Login");
        await Page.FillAsync("[data-qa='signup-name']", NumeTest);
        await Page.FillAsync("[data-qa='signup-email']", emailTest);
        await Page.ClickAsync("[data-qa='signup-button']");

        await Expect(Page.Locator("p:has-text('Email Address already exist!')"))
            .ToBeVisibleAsync();

        await Page.GotoAsync(BaseUrl);
        await Logheaza(emailTest, ParolaTest);
        await StergemContul();
    }
}