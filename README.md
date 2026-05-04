![Automation Banner](file:///C:/Users/ruppz/.gemini/antigravity/brain/3016dfa3-41d5-4fb7-a678-6b37c7d1bce2/automation_banner_1777904832313.png)

<div align="center">

# 🧪 QA Internship Technical Test - Automation Exercise

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512bd4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/download/dotnet/8.0)
[![Playwright](https://img.shields.io/badge/Playwright-Automation-2EAD33?style=for-the-badge&logo=playwright)](https://playwright.dev/dotnet/)
[![NUnit](https://img.shields.io/badge/NUnit-Testing-C21324?style=for-the-badge&logo=nunit)](https://nunit.org/)
[![QA Skill](https://img.shields.io/badge/Skill-Manual%20%2B%20Automation-orange?style=for-the-badge)](https://github.com/rupusu-sudo/AutomationExerciseTests-QA)

**O abordare hibridă (Manual + Automatizat) pentru testarea platformei [automationexercise.com](https://automationexercise.com/). Acest proiect demonstrează competențe în scrierea de scenarii de test, identificarea bug-urilor și implementarea soluțiilor de automatizare scalabile.**

[Strategie QA](#-strategia-de-testare) • [Plan de Test (PDF)](./AutomationExerciseTests/Falcoi_Ionut_Marian-TEST_PLAN.pdf) • [Funcționalități](#-funcționalități-cheie) • [Arhitectură](#-arhitectura-sistemului) • [Ghid de Utilizare](#-ghid-de-utilizare)

</div>

---

## 🎯 Obiectivul Proiectului

Acest repository a fost creat ca parte a unui **Technical Test pentru un Internship de QA (Manual & Automation)**. Proiectul nu se rezumă doar la cod, ci reflectă un proces complet de Quality Assurance:
1.  **Analiza Cerințelor**: Identificarea celor mai critice fluxuri de utilizator (Happy Path & Edge Cases).
2.  **Testare Manuală**: Validarea inițială a scenariilor pentru a asigura corectitudinea platformei.
3.  **Automatizare**: Transpunerea scenariilor manuale în scripturi Playwright pentru execuție rapidă și regresie.

---

## 🧠 Strategia de Testare

### 1. Selecția Scenariilor (Prioritizare)
Am ales să automatizez fluxurile cu cel mai mare impact asupra afacerii (Critical Path):
*   **Cont Utilizator**: Înregistrare și Autentificare (baza oricărei tranzacții).
*   **E-commerce**: Căutare, adăugare în coș și procesul de Checkout.
*   **Integritate Date**: Verificarea calculelor de preț și a descărcării documentelor (Invoice).

### 2. Abordarea "Manual-First"
Fiecare test automatizat din acest proiect a trecut prin următoarele etape manuale:
*   Scrierea pașilor de test (Implicit în denumirea metodelor).
*   Verificarea manuală a elementelor DOM (Selectors).
*   Identificarea punctelor unde platforma poate eșua (ex: popup-uri de ads).

### 🛠️ Competențe Manual QA Demonstrate
*   **Analiza Valorilor la Limită (BVA)**: Aplicată în testarea cantității produselor în coș.
*   **Partiționarea Echivalentă**: Folosită pentru validarea câmpurilor de input (Login/Register).
*   **Exploratory Testing**: Realizat pentru a identifica bug-uri vizuale sau de UX care nu sunt prinse de testele funcționale.
*   **Browser DevTools**: Utilizat pentru inspectarea traficului de rețea și validarea apelurilor API/Analytics.

---

## 📄 Documentație QA

Pentru o viziune completă asupra metodologiei de testare aplicate, consultați documentul oficial:
👉 **[Plan de Test - Falcoi Ionut Marian](./AutomationExerciseTests/Falcoi_Ionut_Marian-TEST_PLAN.pdf)**

Acest document conține:
- Obiectivele testării și scopul proiectului.
- Matricea de trasabilitate.
- Strategia de abordare a defectelor.
- Criterii de acceptanță (Entry/Exit criteria).

---

## ✨ Funcționalități Cheie

- 🛡️ **Stabilitate Ridicată**: Implementare robustă a strategiilor de așteptare (Wait Strategies) și gestionare a pop-up-urilor.
- 🚫 **Ad-Blocking Integrat**: Blocarea automată a scripturilor de tracking (Google Analytics, DoubleClick) pentru a crește viteza și stabilitatea testelor.
- 📸 **Diagnostic Vizual**: Capturarea automată a screenshot-urilor în momentul eșuării unui test pentru debugging rapid.
- 📧 **Date Dinamice**: Generarea automată de date unice (email-uri, useri) pentru a asigura independența fiecărui test.
- 🧩 **Arhitectură Modulară**: Bazată pe un `BaseTest` extensibil care gestionează ciclul de viață al browserului.

---

## 🏗️ Arhitectura Sistemului

```mermaid
graph TD
    A[NUnit Runner] --> B[BaseTest]
    B --> C{Test Suite}
    C --> D[AuthTests]
    C --> E[CartTests]
    C --> F[ProductTests]
    C --> G[CheckoutTests]
    C --> H[NavigationTests]
    
    subgraph "Core Components"
    B --> I[Playwright Engine]
    B --> J[Configuration]
    B --> K[Ad Blocker]
    end
    
    I --> L[Chromium / WebKit / Firefox]
```

---

## 🛠️ Ghid de Utilizare

### Prerechizite
*   **.NET 8 SDK**
*   **PowerShell** (pentru instalarea browserelor Playwright)

### Instalare Rapidă

1. **Clonarea proiectului:**
   ```bash
   git clone https://github.com/rupusu-sudo/AutomationExerciseTests-QA.git
   cd AutomationExerciseTests
   ```

2. **Restaurarea dependențelor:**
   ```bash
   dotnet restore
   ```

3. **Instalarea browserelor Playwright:**
   ```bash
   pwsh AutomationExerciseTests/bin/Debug/net8.0/playwright.ps1 install
   ```

---

## 🧪 Rularea Testelor

Poți rula testele folosind terminalul sau interfața din Visual Studio / Rider.

| Comandă | Descriere |
| :--- | :--- |
| `dotnet test` | Rulează întreaga suită de teste |
| `dotnet test --filter AuthTests` | Rulează doar testele de autentificare |
| `dotnet test --filter Category=Smoke` | Rulează testele marcate ca Smoke |
| `dotnet test --logger "console;verbosity=detailed"` | Rulare cu log-uri detaliate |

---

## 📋 Inventar Teste

### Scenarii Standard (Site Coverage)
| ID | Scenariu | Componentă | Stare |
| :--- | :--- | :--- | :---: |
| **TC01** | Înregistrare Utilizator Nou | Autentificare | ✅ |
| **TC02** | Login cu date valide | Autentificare | ✅ |
| **TC05** | Înregistrare cu email existent | Autentificare | ✅ |
| **TC08** | Verificare detalii produs | Produse | ✅ |
| **TC12** | Adăugare produse în coș | Coș | ✅ |
| **TC24** | Descărcare Factură (Invoice) | Checkout | ✅ |

> *Notă: Sunt acoperite 23 din cele 26 de scenarii oficiale de pe site.*

### Scenarii Personalizate (Edge Cases)
| ID | Focus | Explicație |
| :--- | :--- | :--- |
| **Extra02** | Zero Results | Verifică comportamentul la căutări fără rezultat. |
| **Extra04** | Math Validation | Verifică dacă totalul din coș este calculat corect. |
| **Extra05** | Security | Verifică interzicerea accesului la checkout fără login. |
| **Extra10** | Duplicates | Gestionează adăugarea multiplă a aceluiași produs. |

---

## 📂 Structura Proiectului

```text
AutomationExerciseTests/
├── 📂 Base/             # Setup/Teardown, Configurare Playwright
├── 📂 Tests/            # Clasele de test grupate pe module
├── 📂 TestFiles/        # Fișiere statice pentru upload (imagini, txt)
└── 📄 BaseTest.cs       # Nucleul framework-ului
```

---

## 🛠️ Decizii Tehnice

*   **ParallelScope.None**: Testele rulează secvențial pentru a preveni coliziunile de stare pe serverul de demo.
*   **Context Isolation**: Fiecare test rulează într-un `BrowserContext` nou pentru curățenie totală.
*   **DateTime.Ticks**: Folosit pentru a asigura unicitatea datelor de test fără a depinde de baze de date externe.

---

## 👤 Candidat

**Falcoi Ionut Marian**
*   **Poziție**: QA Manual & Automation Intern Candidate
*   [LinkedIn](https://www.linkedin.com/in/ionut-marian-falcoi-3a2b1a2b1/)
*   [GitHub](https://github.com/ruppz)

---

## 🔍 Debugging & Vizualizare

Playwright oferă instrumente puternice pentru depanare. Poți rula testele în mod "headed" sau poți folosi Playwright Inspector.

```bash
# Rulare în mod vizibil (Headed)
$env:HEADED=1; dotnet test

# Deschidere Playwright Inspector
$env:PWDEBUG=1; dotnet test
```

---

## 🤝 Contribuție

Contribuțiile sunt binevenite! Dacă dorești să îmbunătățești suita de teste:
1. Fă un **Fork** proiectului.
2. Creează un **Feature Branch** (`git checkout -b feature/AmazingFeature`).
3. Dă un **Commit** modificărilor tale (`git commit -m 'Add AmazingFeature'`).
4. **Push** către Branch (`git push origin feature/AmazingFeature`).
5. Deschide un **Pull Request**.


<div align="center">
Designed with ❤️ for Quality Assurance
</div>
