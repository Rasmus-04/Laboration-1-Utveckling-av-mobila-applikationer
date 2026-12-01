# Laboration 1 – Marketplace

**Utvecklare:** Rasmus Serrestam  
**Teknik:** .NET MAUI, C#, XAML och SQLite

## 1. Beskrivning

Marketplace är en mobilapplikation för köp och försäljning av begagnade produkter. Användaren kan visa, lägga till, redigera och ta bort annonser. Det går även att markera produkter som favoriter, filtrera efter skick och kontakta säljaren via e-post.

## 2. Arkitektur och designval

Applikationen är byggd enligt MVVM (Model-View-ViewModel) för att separera användargränssnitt, logik och datahantering.

Projektet är uppdelat i:
- **Models:** Representerar produkter och produktskick.
- **Views:** Innehåller användargränssnittet i XAML.
- **ViewModels:** Hanterar logik och användarinteraktioner.
- **Services:** Hanterar produkter och favoriter.
- **Data:** Hanterar databasen och initiala data.

SQLite och Entity Framework Core används för lokal datalagring. Shell används för navigation mellan sidorna och Dependency Injection för att hantera tjänster och ViewModels.

## 3. Implementerade funktioner

Applikationen innehåller följande funktioner:

- Visa, lägga till, redigera och ta bort produkter.
- Visa detaljerad information om produkter.
- Filtrera produkter efter skick och favoriter.
- Spara favoritmarkeringar mellan appens sessioner med Preferences.
- Kontakta säljare genom ett förberett e-postmeddelande via enhetens e-postapplikation.
- Validera inmatade uppgifter, exempelvis pris och e-postadress.
- Växla mellan ljust och mörkt tema samt följa systemets inställningar.

## 4. Databas och lagring

SQLite används tillsammans med Entity Framework Core för att lagra produkter lokalt. Databasen initieras med sju fördefinierade produkter vid första uppstarten.

Produktdata hanteras genom `ItemService`, medan favoritstatus sparas separat med Preferences.

## 5. Sammanfattning

Projektet demonstrerar utveckling av en mobilapplikation med .NET MAUI, C# och XAML. Applikationen använder MVVM, lokal datalagring och inbyggda mobilfunktioner för att skapa en enkel marknadsplats för begagnade produkter.