# AutomationExercise - Teste Automate cu Playwright

Proiect de automatizare a testelor UI pentru [automationexercise.com](https://automationexercise.com/) folosind **Playwright** si **C# / .NET 8 / NUnit**.

## Tehnologii folosite

- **.NET 8** — runtime si SDK
- **Playwright for .NET** — framework de automatizare browser
- **NUnit** — framework de testare
- **C#** — limbaj de programare

## Prerequisite

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Playwright browsers (se instaleaza automat, vezi mai jos)

## Instalare

```bash
# Cloneaza repository-ul
git clone <repo-url>
cd AutomationExerciseTests

# Restaureaza pachetele NuGet
dotnet restore AutomationExerciseTests/AutomationExerciseTests.csproj

# Instaleaza browserele Playwright
pwsh AutomationExerciseTests/bin/Debug/net8.0/playwright.ps1 install
```

## Rulare teste

```bash
# Toate testele
dotnet test AutomationExerciseTests

# Doar o anumita clasa de teste
dotnet test AutomationExerciseTests --filter AuthTests
dotnet test AutomationExerciseTests --filter CartTests
dotnet test AutomationExerciseTests --filter ProductTests
dotnet test AutomationExerciseTests --filter CheckoutTests
dotnet test AutomationExerciseTests --filter NavigationTests

# Un singur test
dotnet test AutomationExerciseTests --filter TC01_InregistrareUserNou_TrebuieSaCreezeCont
```

## Structura proiect

```
AutomationExerciseTests/
├── Base/
│   └── BaseTest.cs              # Clasa de baza cu setup, teardown si metode comune
├── Tests/
│   ├── AuthTests.cs             # Autentificare: register, login, logout
│   ├── CartTests.cs             # Cos de cumparaturi: adaugare, stergere, cantitate
│   ├── CheckoutTests.cs         # Checkout: plata, adrese, invoice
│   ├── NavigationTests.cs       # Navigare: contact, scroll, search, homepage
│   └── ProductTests.cs          # Produse: detalii, filtrare, review, categorii
├── TestFiles/
│   └── test_upload.txt          # Fisier folosit in testul Contact Us
└── AutomationExerciseTests.csproj
```

## Inventar teste

### Test cases de pe site (23 din 26 acoperite)

| # | Test Case | Fisier |
|---|-----------|--------|
| TC01 | Register User | AuthTests |
| TC02 | Login cu date corecte | AuthTests |
| TC03 | Login cu date gresite | AuthTests |
| TC04 | Logout | AuthTests |
| TC05 | Register cu email existent | AuthTests |
| TC06 | Contact Us Form | NavigationTests |
| TC07 | Pagina Test Cases | NavigationTests |
| TC08 | Detalii produs | ProductTests |
| TC09 | Search produs | ProductTests |
| TC10 | Subscription pe homepage | CartTests |
| TC11 | Subscription pe pagina Cart | CartTests |
| TC12 | Adauga 2 produse in cos | CartTests |
| TC13 | Cantitate produs in cos | CartTests |
| TC14 | Checkout cu register in timpul procesului | CheckoutTests |
| TC15 | Checkout cu register inainte | CheckoutTests |
| TC16 | Checkout cu login inainte | CheckoutTests |
| TC17 | Stergere produs din cos | CartTests |
| TC18 | Filtrare pe categorie | ProductTests |
| TC19 | Filtrare pe brand | ProductTests |
| TC20 | Produse in cos raman dupa login | CartTests |
| TC21 | Adauga review pe produs | ProductTests |
| TC22 | Adauga din Recommended Items | ProductTests |
| TC23 | Verificare adrese la checkout | CheckoutTests |
| TC24 | Download invoice | CheckoutTests |
| TC25 | Scroll up cu buton | NavigationTests |
| TC26 | Scroll up fara buton | NavigationTests |

### Teste custom (nu sunt pe site)

| # | Test Case | Fisier | De ce e relevant |
|---|-----------|--------|------------------|
| Extra01 | Homepage - nav items complet | NavigationTests | Smoke test de baza |
| Extra02 | Search fara rezultate | NavigationTests | Edge case: termen inexistent |
| Extra03 | Adauga din search in cos | NavigationTests | Integrare search + cos |
| Extra04 | Pret total calculat corect | NavigationTests | Validare calcule |
| Extra05 | Checkout fara login | NavigationTests | Securitate: acces neautorizat |
| Extra06 | Contact Us - validare campuri goale | NavigationTests | Negative test: form validation |
| Extra07 | Contact Us - navigare la Home | NavigationTests | Continuitate navigare |
| Extra08 | Categorii multiple Women + Men | ProductTests | Cross-category navigation |
| Extra09 | Detalii pe mai multe produse | ProductTests | Consistenta date |
| Extra10 | Acelasi produs adaugat de 2 ori | CartTests | Comportament duplicate-add |

## Decizii tehnice

- **Executie secventiala** — testele ruleaza unul dupa altul (`[Parallelizable(ParallelScope.None)]`) pentru a evita coliziuni de sesiune pe site
- **Email-uri unice** — fiecare test genereaza email cu `DateTime.Now.Ticks` pentru a evita conflicte cu conturi existente
- **Ad blocking** — `google-analytics` si `doubleclick` sunt blocate prin `Page.RouteAsync` pentru stabilitate
- **Screenshot la fail** — la fiecare test picat se salveaza un screenshot automat in `bin/Debug/`
- **Cookie consent** — popup-ul de cookies e inchis automat in `[SetUp]`

## Autor

**Falcoi Ionut**
