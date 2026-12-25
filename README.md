<a id="z21dashboard-readme"></a>
[Click here for English version](#z21dashboard-application-for-windows)<br />
[Für die deutsche Version hier klicken](#z21dashboard-anwendung-für-windows)<br />
[Pour la version française, cliquez ici](#application-z21dashboard-pour-windows)

# Z21Dashboard applikation til Windows

<a href="https://github.com/J-Wachs/Z21Dashboard/releases/latest" />Hent den seneste version af Z21Dashboard her</a>

<img src="./Z21Dashboard_da.png" alt="Screen shot" style="max-width: 400px;">

En applikation til Windows. Den fungerer som et funktionsrigt, brugerkonfigurerbart
dashboard til styring og overvågning af en Roco/Fleischmann Z21-modeljernbane-centralstation. Denne
applikation bruger mit `Z21Client`-biblioteket til at kommunikere med hardwaren.

I dokumentationen benyttes termen "widget". "Widget" dækker funktionalitet der afvikles i sit eget vindue på
dashboardet. 

Z21Client repo findes her:
[https://github.com/J-Wachs/Z21Client](https://github.com/J-Wachs/Z21Client)

Z21Dashboard (og Z21Client) er udvikler efter "AI Pair Programming" metoden.

## Nyheder i denne version 

Version 1.3:

Til brugere:

* Tilføjet tysk og fransk lokalisering
* Knapteksterne i log-widgetten er nu oversat (var tidligere på
  engelsk)
* Ny widget "Programmering af lokomotivdekodere", som gør det muligt
  at oprette en lokomotivliste og programmere lokomotiver og
  dekodere. Funktionaliteten er ganske omfattende. Widgetten
  understøtter kun ikke-indekserede CV'er
* Tilføjet et større afsnit i brugermanualen om CV-programmering og
  lokomotivprogrammering
* Knapperne "Sporstrøm til" (i widgetterne "Forbindelse" og
  "Lokomotivstyring") vises nu i en lysere grøn farve, når nødstop
  er aktiveret. Dette angiver, at sporstrømmen er til, og at
  nødstop er aktiveret
* Tilføjet en ny indstilling i dashboardets konfiguration, som gør
  det muligt for brugeren at vælge, hvad der skal ske, når
  Z21Dashboard afbryder forbindelsen til Z21-centralen, enten ved
  at klikke på knappen "Afbryd forbindelse" eller ved at lukke
  programmet via "X" i vinduets øverste højre hjørne. De fem
  valgmuligheder er:
    1. Gør ingenting (standard)
    2. Send en nødstopkommando til Z21
    3. Send en nødstopkommando, og sæt derefter hastigheden til 0
       for alle lokomotiver, der kører (hastighed > 0)
    4. Sluk for sporstrømmen
    5. Sluk for sporstrømmen, og sæt derefter hastigheden til 0
       for alle lokomotiver, der kører (hastighed > 0)
* Lokomotivstyringen har nu en lodret hastighedsregulator i højre
  side af widgetten

Til udviklere:

* Omstruktureret koden i Z21Dashboard-projektet ved at opdele den i
  mapper for hver type funktionalitet (f.eks. widgets, services osv.)
* Hvis du har klonet komponenten LocoControl.razor for at oprette
  din egen lokomotivstyring, skal du opdatere din komponent med
  den kode, der viser knappen "Sporstrøm til" i lysegrøn, når
  nødstop er aktiveret
* Info: Der er i øjeblikket en fejl i MAUI, som forhindrer, at
  projektet kan tilføjes til et testprojekt med xUnit. Derfor er
  der ingen enhedstests med i denne udgivelse

Fejlrettelser:

* Hændelsen til modtagelse af RailCom-data var ikke konfigureret
  korrekt for firmwareversioner under 1.29
* Hvis man trykkede på F5 i programmet, blev dashboardprogrammet
  genstartet. Det sker ikke længere

Tekniske ændringer:

* Opdateret Z21Client til versionen fra 2026-12-14
* Ændret den klasse, der holder styr på lokomotivernes køretid, så
  data nu gemmes, når der klikkes på knappen "Afbryd forbindelse",
  og som hidtil, når programmet lukkes
* Fjernet manuel polling af RailCom-data fra Z21. Der modtages nu
  kun RailCom-data, som Z21 sender som følge af en hændelse

## Målgruppe for applikationen

Der er to målgrupper for Z21Dashboard:

* Modeltogsentusiasten, der ønsker et overblik, som man ikke får ved at bruge multiMAUS, wlanMAUS eller den
  officielle Z21-app, men på samme tid ikke ønsker en mere kompliceret løsning, som software til at automatisere
  driften på modelbanen.
* Modeltogsentusiasten, der, udover ovenstående, ønsker at udvikle software til Z21, og derfor kan hente inspiration
  i Z21Dashboard eller bruge Z21Dashboard som afsæt til en ny applikation. Et ønske kunne være at udvide med CAN-bus
  og LocoNet-funktionalitet til Z21 (modeller i sort kabinet) centralstationerne.

## Egenskaber

Z21Dashboard tilbyder en moderne og interaktiv brugerflade med følgende nøglefunktioner:

*   **Sprogversionering:** Afvikles applikationen med sprog sat til dansk, tysk eller fransk, vises tekster i disse
    sprog, ellers vises teksterne på engelsk.
*   **Dynamisk "Træk-og-slip"-dashboard:** Brugere kan frit flytte og omarrangere widgets på et "frit lærred"
    for at skabe et personligt layout.
*   **Brugerkonfigurerbart Layout:** Et centralt indstillingspanel giver brugerne mulighed for at vise eller skjule
    individuelle widgets, så de kan skræddersy dashboardet til deres specifikke behov.
*   **Permanent Layout:** Brugerens tilpassede layout, inklusiv widgets positioner og synlighed, gemmes automatisk
    og gendannes mellem applikationens sessioner.
*   **Realtidsovervågning:** De forskellige widgets abonnerer på live datastrømme fra `Z21Client` for at vise
    statusopdateringer i realtid for:
    *   Lokomotivers hastighed, retning og funktioner
    *   Status for banestrøm
    *   Sporskifters position
    *   Overordnet systemstatus, strømforbrug og spænding
    *   R-Bus feedback og RailCom-data
*   **Interaktiv Styring:** Tilbyder en dedikeret "Lokomotivstyring" widget til realtidsstyring af et valgt lokomotivs
    hastighed, retning og funktioner (kræver enten at z21/z21start er låst op, eller en Z21/Z21 XL).
*   **Lagring af Indstillinger:** Nøgleindstillinger, såsom Z21'ens IP-adresse og brugerdefinerede lokomotivnavne,
    gemmes lokalt, hvilket giver en gnidningsfri oplevelse ved efterfølgende opstarter.
*   **Clean Architecture:** Applikationen er bygget ved hjælp af Clean Architecture-principper, hvilket sikrer en klar
    adskillelse af ansvarsområder mellem logik, applikationsinfrastruktur og brugergrænsefladen.

## Dashboard widgets

Dashboardet er sammensat af specialiserede widgets, hver med en specifik funktion. Alle widgets kan flyttes
og skjules af brugeren.

*   **Forbindelses-visning:** Bruges til at etablere og overvåge forbindelsen til Z21. Tilbyder også kontroller for
    skinnestrøm og Nødstop
*   **Lokomotiv-styring:** Lader brugeren vælge og køre samt overvåge et lokomotivs hastighed, retning og funktioner
    (F0-F31). Widget'en bliver opdateret med aktuelle data for det valgte lokomotiv i realtid, hvis det pågældende
    lokomotiv bliver styret fra en multiMAUS, wlanMAUS eller Z21 appen
*   **Lokomotiver med driftstid:** Viser en oversigt med lokomotiver som Z21 centralstationen (alle typer) styrer eller
    tidligere har styret. Den samlede driftstid og nuværende status vises. Brugeren har mulighed for at tildele egne
    navne til lokomotiv-adresser
*   **Diagram med strømforbrug:** En live-opdaterende graf, der overvåger og viser strømforbrug (mA) og skinnespænding
    (V) fra Z21'en
*   **Lokomotiv-slots:** Viser status for de 120 interne lokomotiv-"slots" i Z21-hukommelsen, hvilket giver et
    lav-niveau overblik. Denne komponent er baseret på ikke dokumenterede kald til Z21 centralstationen.
*   **Sporskifter:** En liste, der viser den nuværende position (f.eks. ligeud eller afvigende) for alle sporskifter,
    der for nylig er blevet betjent
*   **Systemstatus (Simpel & Fuld):** To widgets, der viser tekniske data fra Z21. Den simple visning viser nøgletal
    som strøm og spænding, mens den fulde visning giver en detaljeret oversigt over alle status-flag.
*   **R-Bus & RailCom-visninger:** Specialiserede widgets til overvågning af feedback fra R-Bus-moduler og data fra
    RailCom-udstyrede lokomotiver
*   **Hastighedsmåling:** Måler modeltogets hastighed og beregner den til skala 1:1
*   **Programmering af lokomotivdekodere:** Giver mulighed for at oprette et lokomotivregister og programmere
    lokomotiver og dekodere. Funktionaliteten er ganske omfattende

## Hvordan det virker

Z21Dashboard er bygget som en **.NET MAUI Blazor Hybrid**-applikation ved hjælp af **.NET 10**. Denne arkitektur gør
det muligt for en moderne web-baseret brugerflade (bygget med Blazor-komponenter) at køre som en native
desktop-applikation på Windows.

Z21Dashboard modtager hændelser fra Z21 centralstationen, og disse hændelser tolkes og afspejles på dashboardet. Det
betyder, at benytter du Z21 appen, multiMAUS eller wlanMAUS, så afspejles aktiviteten på disse, på dashboardet.

### Kerne-arkitekturkoncepter:

Er du interesseret i applikationens arkitektur og hvordan den er implementeret, så er her nogle af de vigtigste
koncepter:
*   **Dynamisk Komponent-rendering:** Dashboard-lærredet bruger Blazors `<DynamicComponent>` til kun at rendere de
    widgets, som brugeren har valgt at gøre synlige. Dette sikrer optimal ydeevne
*   **Centraliseret Tilstandsstyring:** En singleton-service, `DashboardStateService`, fungerer som den eneste kilde
    til sandhed for dashboardets layout. Den er ansvarlig for at indlæse, flette og gemme brugerens konfiguration
*   **Brugerdefineret Træk-og-slip:** Grundet et kendt problem i .NET MAUI Blazor WebView
    ([dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205)), er en brugerdefineret,
    robust træk-og-slip-mekanisme baseret på fundamentale muse-events (`mousedown`, `mousemove`, `mouseup`) blevet
    implementeret
*   **Event-drevet Brugerflade:** Widgets er afkoblede og reagerer på ændringer ved at abonnere på events fra
    singleton-services (som `IDashboardStateService` og `IZ21Client`).
*   **Lagring af Indstillinger:** Alle brugerindstillinger gemmes i en enkelt `app_data.json`-fil i brugerens lokale
    `AppData/Roaming`-mappe, håndteret af en dedikeret `AppDataService`.

## Kom Godt I Gang

Hvis du vil se og lave din egen version af Z21Dashboard, følg punkterne herunder. Vil du blot have selve
applikationen og bruge den, da skal du downloade den køreklar udgave.

For at udvikle Z21Dashboard-applikationen skal du have .NET 10 SDK installeret.

1.  Klon "repository'et" fra GitHub
2.  Åbn løsningsfilen (`.sln`) i Visual Studio 2026
3.  Sørg for, at `Z21Dashboard`-projektet er sat som opstartsprojekt
4.  Kør applikationen (tryk F5)

## Ofte Stillede Spørgsmål (FAQ)

### Vil Z21Dashboard fungere med Z21 START newGen?

På nuværende tidspunkt, har jeg ikke haft mulighed for at teste Z21Dashboard med Z21 START newGen, og jeg kan 
derfor ikke svare på om de Z21Dashboard virker med Z21 START newGen.

Ej heller er manualen "Z21 LAN Protocol" opdateret til at inkludere de ændringer i Z21 protokollen, der
måtte være nødvendige for Z21 START newGen.

### Kan jeg bruge Z21Dashboard på med min Digikeijs DR5000?

Ja, det kan du. Det forudsætter dog, at du har sat netværksprotolollen til "Z21" i DR5000'ens indstillinger.
Du kan ikke bruge Z21Dashboard med DR5000, hvis du har valgt andre protokoller.

Z21Dashboard er afprøvet med en DR5000 med firmware 1.6.3, og det fungerer fint. Der er dog visse
informationer som DR5000 ikke returnerer, fx strømforbrug ved kørsel og programmering.
I systemstatus retunerer DR5000 at der er en intern kortslutning.

Vær opmærksom på, at Z21 centralstationerne er multiprotokol-enheder, og DR5000 er undelukkende en DCC
centralstation. Da DR5000 firmaware 1.6.3, i Z21 protokollen, svarer at den er en Z21 (i sort kabinet) med
firmware-version 1.29, kan den ikke forespørges om hvilke protokoller der er aktiveret. Du vil derfor se både
DCC og Märklin Motorola protokoller i Z21Dashboard. Valg af Märklin Motorola protokollen til lokomotiver eller
sporskifter vil ikke have nogen effekt.

### Hvorfor bruges en brugerdefineret træk-og-slip-implementering?

Som beskrevet i GitHub-sagen [dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205), bliver standard HTML5
træk-og-slip-events ikke korrekt sendt igennem .NET MAUI Blazor WebView. Den brugerdefinerede implementering via
muse-events giver et pålideligt og højtydende alternativ.

### Hvordan tilføjer jeg en ny widget til dashboardet?

1.  Opret din nye Blazor-komponent
2.  Åbn `DashboardStateService.cs` og tilføj en post for din nye widget i `GetDefaultComponentDefinitions()`-metoden
3.  Hvis nødvendigt, opdater `Dashboard.razor`'s `UpdateComponentParameters()`-metode for at levere parametre til din
    nye widget

Eksisterende brugere vil automatisk se den nye widget i deres indstillingspanel ved næste opstart.

### Hvorfor er der ingen widgets til LocoNet og CAN-bus?

Jeg har en z21start og derfor ingen LocoNet eller CAN-bus enheder jeg kan udvikle til, og teste med. Du er
velkommen til at udvikle den nødvendige funktionalitet i Z21Client og i Z21Dashboard.

## Fundet en fejl?

Opret venligst en "issue" i "repository'et".
<hr>

# Z21Dashboard application for Windows

<a href="https://github.com/J-Wachs/Z21Dashboard/releases/latest" />Get the latest version of Z21Dashboard here</a>

<img src="./Z21Dashboard_en.png" alt="Screen shot" style="max-width: 400px;">

An application for Windows. It functions as a feature-rich,
user-configurable dashboard for controlling and monitoring a Roco/Fleischmann
Z21 model railway central station. This application uses my `Z21Client` library
to communicate with the hardware.

In the documentation, the term "widget" is used. "Widget" refers to functionality
that runs in its own window on the dashboard.

Z21Client repo can be found here:
[https://github.com/J-Wachs/Z21Client](https://github.com/J-Wachs/Z21Client)

Z21Dashboard (and Z21Client) was developed using the "AI Pair Programming" method.

## What's New in This Version

Version 1.3:

For users:

* Added German and French localization
* The captions on the buttons in the log widget are now localized
  (previously in English)
* New widget "Programming locomotive decoders" that allows users to
  create a locomotive roster and program locomotives and decoders.
  The functionality is quite comprehensive. The widget only supports
  non-indexed CVs
* Added a large section to the user manual about CV programming and
  locomotive programming
* The "Track Power On" buttons (in the "Connection" and "Loco
  Controller" widgets) are now displayed in a lighter shade of green
  when Emergency Stop is activated. This indicates that track power
  is on and Emergency Stop is activated
* Added a new setting to the dashboard configuration that allows the
  user to choose what happens when Z21Dashboard disconnects from the
  Z21 central station, either by clicking the "Disconnect" button or
  by closing the application using the "X" in the top-right corner
  of the window. The five options are:
    1. Do nothing (default)
    2. Send an Emergency Stop command to the Z21
    3. Send an Emergency Stop command and then set the speed to 0
       for all locomotives that are running (speed > 0)
    4. Turn off track power
    5. Turn off track power and then set the speed to 0 for all
       locomotives that are running (speed > 0)
* The locomotive controls now feature a vertical throttle on the
  right side of the widget

For developers:

* Restructured the code in the Z21Dashboard project by separating it
  into folders for each type of functionality (e.g. widgets,
  services, etc.)
* If you have cloned the LocoControl.razor component to create your
  own locomotive controller, you must update your component with
  the code that displays the "Track Power On" button in light green
  when Emergency Stop is activated
* Info: There is currently a bug in MAUI that prevents the project
  from being added to a test project using xUnit. Therefore, no
  unit tests are included in this release

Bug fixes:

* The event for receiving RailCom data was not set up correctly for
  firmware versions below 1.29
* Pressing F5 in the application would restart the dashboard
  application. This no longer happens

Technical changes:

* Updated Z21Client to the version from 2026-12-14
* Changed the class that tracks locomotive running time so that
  data is now stored when the "Disconnect" button is clicked and,
  as before, when the application is closed
* Removed manual polling of RailCom data from the Z21. Only RailCom
  data sent by the Z21 as a result of an event is now received

## Target Audience for the Application

There are two target groups for Z21Dashboard:

* The model train enthusiast who wants an overview not provided by multiMAUS,
  wlanMAUS, or the official Z21 app, but does not want a more complex solution
  such as software for automating model railway operations.
* The model train enthusiast who, in addition to the above, wants to develop
  software for the Z21, and can therefore draw inspiration from Z21Dashboard or
  use it as a starting point for a new application. One goal could be to expand
  with CAN-bus and LocoNet functionality for Z21 (black cabinet models) central
  stations.

## Features

Z21Dashboard offers a modern and interactive user interface with the following
key features:

*   **Language Versioning:** If the application is run with language set to
    Danish, Danish texts are displayed; otherwise English texts are shown.
*   **Dynamic Drag-and-Drop Dashboard:** Users can freely move and rearrange
    widgets on a "free canvas" to create a personalized layout.
*   **User-Configurable Layout:** A central settings panel allows users to show
    or hide individual widgets to tailor the dashboard to their needs.
*   **Persistent Layout:** The user's customized layout, including widget
    positions and visibility, is automatically saved and restored between
    sessions.
*   **Clean Architecture:** Built using Clean Architecture principles, ensuring
    a clear separation of concerns between logic, application infrastructure,
    and the user interface.
*   **Real-Time Monitoring:** Widgets subscribe to live data streams from
    `Z21Client` to show real-time status updates for:
    *   Locomotive speed, direction, and functions
    *   Track power status
    *   Switch positions
    *   Overall system status, current, and voltage
    *   R-Bus feedback and RailCom data
*   **Interactive Control:** Provides a dedicated "Locomotive Control" widget
    for real-time control of a selected locomotive's speed, direction, and
    functions (requires either an unlocked z21/z21start, or a Z21/Z21 XL).
*   **Settings Storage:** Key settings, such as the Z21 IP address and
    user-defined locomotive names, are stored locally for a seamless experience
    across restarts.

## Dashboard Widgets

The dashboard consists of specialized widgets, each with a specific function.
All widgets can be moved and hidden by the user.

*   **Connection View:** Used to establish and monitor the connection to Z21.
    Also provides controls for track power and emergency stop.
*   **Locomotive Control:** Allows the user to select, run, and monitor a
    locomotive's speed, direction, and functions (F0-F31). The widget updates
    in real time if the locomotive is controlled from multiMAUS, wlanMAUS, or
    the Z21 app.
*   **Locomotives with Runtime:** Displays an overview of locomotives controlled
    by the Z21 central station (all types) or previously controlled. Shows total
    runtime and current status. Users can assign custom names to locomotive
    addresses.
*   **Power Consumption Chart:** A live-updating graph showing current (mA) and
    track voltage (V) from the Z21.
*   **Locomotive Slots:** Displays the status of the 120 internal locomotive
    slots in Z21 memory, providing a low-level overview. Based on undocumented
    calls to the Z21 central station.
*   **Switches:** A list showing the current positions (e.g., straight or
    diverging) of all recently operated switches.
*   **System Status (Simple & Full):** Two widgets showing technical data from
    Z21. The simple view shows key figures like current and voltage; the full
    view provides a detailed overview of all status flags.
*   **R-Bus & RailCom Views:** Specialized widgets for monitoring feedback
    from R-Bus modules and RailCom-equipped locomotives.
*   **Speed Measurement:** Measures model train speed and calculates full-scale
    speed.
*   **Programming locomotive decoders:** Allows you to create a locomotive
    roster and program locomotives and decoders. The functionality is quite comprehensive.

## How It Works

Z21Dashboard is built as a **.NET MAUI Blazor Hybrid** application using **.NET 10**. 
This architecture allows a modern web-based interface (built with Blazor components)
to run as a native desktop application on Windows.

Z21Dashboard receives events from the Z21 central station, which are interpreted
and reflected on the dashboard. This means activity from the Z21 app, multiMAUS,
or wlanMAUS is mirrored on the dashboard.

### Core Architecture Concepts

For those interested in the application architecture and implementation, here
are some key concepts:

*   **Dynamic Component Rendering:** The dashboard canvas uses Blazor’s
    `<DynamicComponent>` to render only the widgets chosen by the user, ensuring
    optimal performance.
*   **Centralized State Management:** A singleton service, `DashboardStateService`,
    serves as the single source of truth for the dashboard layout. It loads,
    merges, and saves the user's configuration.
*   **Custom Drag-and-Drop:** Due to a known issue in .NET MAUI Blazor WebView
    ([dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205)), a robust,
    custom drag-and-drop mechanism based on fundamental mouse events
    (`mousedown`, `mousemove`, `mouseup`) has been implemented.
*   **Event-Driven UI:** Widgets are decoupled and respond to changes by subscribing
    to events from singleton services (like `IDashboardStateService` and `IZ21Client`).
*   **Settings Storage:** All user settings are saved in a single `app_data.json`
    file in the user's local `AppData/Roaming` folder, managed by a dedicated
    `AppDataService`.

## Getting Started

To develop the Z21Dashboard application, you need the .NET 10 SDK installed.

If you want to view and build your own version of Z21Dashboard, follow the steps
below. To just use the application, download the ready-to-run version.

1.  Clone the repository from GitHub
2.  Open the solution file (`.sln`) in Visual Studio 2026
3.  Make sure the `Z21Dashboard` project is set as the startup project
4.  Run the application (press F5)

## Frequently Asked Questions (FAQ)

### Will Z21Dashboard work with Z21 START newGen?

At present, I have not had the opportunity to test Z21Dashboard with
Z21 START newGen, and therefore I cannot say whether Z21Dashboard works
with Z21 START newGen.

Nor has the "Z21 LAN Protocol" manual been updated to include any changes
to the Z21 protocol that may be necessary for Z21 START newGen.

### Can I use Z21Dashboard with my Digikeijs DR5000?

Yes, you can. However, this requires that you have set the network
protocol to "Z21" in the DR5000's settings. You cannot use Z21Dashboard
with the DR5000 if you have selected other protocols.

Z21Dashboard has been tested with a DR5000 running firmware 1.6.3, and it
works fine. However, there is some information that the DR5000 does not
return, such as current consumption during operation and programming.
In the system status, the DR5000 reports an internal short circuit.

In the system status, the DR5000 reports an internal short circuit.
Please note that the Z21 command stations are multiprotocol devices,
whereas the DR5000 is exclusively a DCC command station. Since DR5000
firmware 1.6.3, when using the Z21 protocol, reports itself as a Z21
(with a black housing) with firmware version 1.29, it cannot be queried
about which protocols are enabled. You will therefore see both DCC and
Märklin Motorola protocols in Z21Dashboard. Selecting the Märklin
Motorola protocol for locomotives or turnouts will have no effect.

### Why use a custom drag-and-drop implementation?

As described in GitHub issue [dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205),
standard HTML5 drag-and-drop events are not properly passed through .NET MAUI Blazor
WebView. The custom implementation using mouse events provides a reliable, high-
performance alternative.

### How do I add a new widget to the dashboard?

1.  Create your new Blazor component
2.  Open `DashboardStateService.cs` and add an entry for your new widget in the
    `GetDefaultComponentDefinitions()` method
3.  If needed, update `Dashboard.razor`'s `UpdateComponentParameters()` method to
    pass parameters to your new widget

Existing users will automatically see the new widget in their settings panel at
next startup.

### Why are there no widgets for LocoNet and CAN-bus?

I have a z21start and therefore no LocoNet or CAN-bus devices to develop and test
with. You are welcome to implement the required functionality in Z21Client and
Z21Dashboard.

## Found a Bug?

Please create an "issue" in the repository.
<hr>

# Z21Dashboard-Anwendung für Windows

<a href="https://github.com/J-Wachs/Z21Dashboard/releases/latest" />Laden Sie hier die neueste Version von Z21Dashboard herunter</a>

<img src="./Z21Dashboard_de.png" alt="Bildschirmfoto" style="max-width: 400px;">

Eine Anwendung für Windows. Sie dient als
funktionsreiches, vom Benutzer konfigurierbares Dashboard zur Steuerung und
Überwachung einer Roco/Fleischmann Z21-Modellbahnzentrale. Diese Anwendung
verwendet meine `Z21Client`-Bibliothek zur Kommunikation mit der Hardware.

In der Dokumentation wird der Begriff „Widget“ verwendet. „Widget“ bezeichnet
eine Funktionalität, die in einem eigenen Fenster auf dem Dashboard ausgeführt
wird.

Das Z21Client-Repository ist hier zu finden:
https://github.com/J-Wachs/Z21Client

Z21Dashboard (und Z21Client) wurde mit der Methode „AI Pair Programming“
entwickelt.

## Neu in dieser Version

Version 1.3:

Für Benutzer:

* Deutsche und französische Lokalisierung hinzugefügt
* Die Schaltflächenbeschriftungen im Log-Widget sind jetzt
  lokalisiert (bisher auf Englisch)
* Neues Widget „Programmierung von Lokomotivdecodern“, mit dem
  ein Lokomotivbestand angelegt und Lokomotiven sowie Decoder
  programmiert werden können. Der Funktionsumfang ist recht
  umfassend. Das Widget unterstützt nur nicht indizierte CVs
* Einen umfangreichen Abschnitt zur CV-Programmierung und zur
  Lokomotivprogrammierung im Benutzerhandbuch hinzugefügt
* Die Schaltflächen „Gleisspannung ein“ (in den Widgets „Verbindung“
  und „Loksteuerung“) werden jetzt bei aktiviertem Notstopp in einem
  helleren Grün angezeigt. Dies signalisiert, dass die
  Gleisspannung eingeschaltet und der Notstopp aktiviert ist
* Eine neue Einstellung in der Dashboard-Konfiguration hinzugefügt,
  mit der der Benutzer festlegen kann, was geschieht, wenn
  Z21Dashboard die Verbindung zur Z21-Zentrale trennt. Dies kann
  entweder durch Klicken auf die Schaltfläche „Trennen“ oder durch
  Schließen der Anwendung über das „X“ in der oberen rechten Ecke
  des Fensters erfolgen. Die fünf Optionen sind:
    1. Nichts tun (Standard)
    2. Einen Notstopp-Befehl an die Z21 senden
    3. Einen Notstopp-Befehl senden und anschließend die
       Geschwindigkeit aller fahrenden Lokomotiven auf 0 setzen
       (Geschwindigkeit > 0)
    4. Gleisspannung ausschalten
    5. Gleisspannung ausschalten und anschließend die Geschwindigkeit
       aller fahrenden Lokomotiven auf 0 setzen (Geschwindigkeit > 0)
* Die Loksteuerung verfügt jetzt über einen vertikalen
  Geschwindigkeitsregler auf der rechten Seite des Widgets

Für Entwickler:

* Den Code im Z21Dashboard-Projekt umstrukturiert und nach
  Funktionsbereichen in separate Ordner aufgeteilt (z. B. Widgets,
  Dienste usw.)
* Wenn du die Komponente LocoControl.razor geklont hast, um deine
  eigene Loksteuerung zu erstellen, musst du deine Komponente um
  den Code ergänzen, der die Schaltfläche „Gleisspannung ein“ bei
  aktiviertem Notstopp in Hellgrün anzeigt
* Info: Derzeit gibt es einen Fehler in MAUI, der verhindert, dass
  das Projekt einem Testprojekt mit xUnit hinzugefügt werden kann.
  Daher sind in dieser Version keine Unit-Tests enthalten

Fehlerbehebungen:

* Das Ereignis für den Empfang von RailCom-Daten wurde für
  Firmwareversionen unter 1.29 nicht korrekt eingerichtet
* Das Drücken von F5 in der Anwendung führte zu einem Neustart
  des Dashboards. Dies geschieht nun nicht mehr

Technische Änderungen:

* Z21Client auf die Version vom 2026-12-14 aktualisiert
* Die Klasse zur Erfassung der Lokomotivlaufzeit so geändert, dass
  die Daten jetzt beim Klicken auf die Schaltfläche „Trennen“ und
  wie bisher beim Schließen der Anwendung gespeichert werden
* Die manuelle Abfrage von RailCom-Daten von der Z21 entfernt.
  Es werden jetzt nur noch RailCom-Daten empfangen, die von der
  Z21 als Folge eines Ereignisses gesendet werden

## Zielgruppe der Anwendung

Z21Dashboard richtet sich an zwei Zielgruppen:

* Modellbahner, die eine Übersicht wünschen, die von multiMAUS, wlanMAUS oder
  der offiziellen Z21-App nicht bereitgestellt wird, aber keine komplexere
  Lösung wie eine Software zur Automatisierung des Modellbahnbetriebs möchten.
* Modellbahner, die darüber hinaus Software für die Z21 entwickeln möchten und
  sich daher von Z21Dashboard inspirieren lassen oder es als Ausgangspunkt für
  eine neue Anwendung verwenden möchten. Ein Ziel könnte sein, Z21-Zentralen
  (Modelle mit schwarzem Gehäuse) um CAN-Bus- und LocoNet-Funktionalität zu
  erweitern.

## Funktionen

Z21Dashboard bietet eine moderne und interaktive Benutzeroberfläche mit den
folgenden Hauptfunktionen:

* **Sprachversionierung:** Wenn die Anwendung auf Deutsch eingestellt ist,
  werden deutsche Texte angezeigt. Andernfalls werden englische Texte
  angezeigt.
* **Dynamisches Drag-and-Drop-Dashboard:** Benutzer können Widgets auf einer
  „freien Arbeitsfläche“ frei verschieben und neu anordnen, um ein
  individuelles Layout zu erstellen.
* **Vom Benutzer konfigurierbares Layout:** Ein zentrales Einstellungsfenster
  ermöglicht es, einzelne Widgets ein- oder auszublenden und das Dashboard
  an die eigenen Bedürfnisse anzupassen.
* **Persistentes Layout:** Das vom Benutzer angepasste Layout einschließlich
  der Position und Sichtbarkeit der Widgets wird automatisch gespeichert
  und zwischen Sitzungen wiederhergestellt.
* **Saubere Architektur:** Nach den Prinzipien der Clean Architecture
  entwickelt, um eine klare Trennung zwischen Logik, Anwendungsinfrastruktur
  und Benutzeroberfläche zu gewährleisten.
* **Echtzeitüberwachung:** Widgets abonnieren Live-Datenströme von
  `Z21Client`, um Statusänderungen in Echtzeit anzuzeigen:

  * Geschwindigkeit, Fahrtrichtung und Funktionen der Lokomotiven
  * Status der Gleisspannung
  * Stellung der Weichen
  * Gesamtsystemstatus, Stromstärke und Spannung
  * R-Bus-Rückmeldungen und RailCom-Daten
* **Interaktive Steuerung:** Ein eigenes Widget „Lokomotivsteuerung“ ermöglicht
  die Echtzeitsteuerung von Geschwindigkeit, Fahrtrichtung und Funktionen
  einer ausgewählten Lokomotive (erfordert entweder eine entsperrte
  z21/z21start oder eine Z21/Z21 XL).
* **Speicherung der Einstellungen:** Wichtige Einstellungen wie die
  IP-Adresse der Z21 und benutzerdefinierte Lokomotivnamen werden lokal
  gespeichert, sodass sie auch nach einem Neustart verfügbar sind.

## Dashboard-Widgets

Das Dashboard besteht aus spezialisierten Widgets, die jeweils eine bestimmte
Funktion erfüllen. Alle Widgets können vom Benutzer verschoben und ausgeblendet
werden.

* **Verbindungsansicht:** Dient zum Herstellen und Überwachen der Verbindung
  zur Z21. Bietet außerdem Bedienelemente für die Gleisspannung und den
  Nothalt.
* **Lokomotivsteuerung:** Ermöglicht die Auswahl, Steuerung und Überwachung
  von Geschwindigkeit, Fahrtrichtung und Funktionen (F0–F31) einer
  Lokomotive. Das Widget wird in Echtzeit aktualisiert, wenn die Lokomotive
  über multiMAUS, wlanMAUS oder die Z21-App gesteuert wird.
* **Lokomotiven mit Betriebszeit:** Zeigt eine Übersicht der von der
  Z21-Zentrale gesteuerten Lokomotiven (aller Typen) sowie zuvor gesteuerter
  Lokomotiven. Zeigt die Gesamtbetriebszeit und den aktuellen Status.
  Benutzer können den Lokomotivadressen eigene Namen zuweisen.
* **Stromverbrauchsdiagramm:** Ein sich in Echtzeit aktualisierendes Diagramm,
  das die Stromstärke (mA) und die Gleisspannung (V) der Z21 anzeigt.
* **Lokomotiv-Slots:** Zeigt den Status der 120 internen Lokomotiv-Slots im
  Speicher der Z21 und bietet damit eine Übersicht auf niedriger Ebene.
  Basiert auf undokumentierten Aufrufen der Z21-Zentrale.
* **Weichen:** Eine Liste mit den aktuellen Stellungen (z. B. gerade oder
  abzweigend) aller kürzlich betätigten Weichen.
* **Systemstatus (Einfach & Vollständig):** Zwei Widgets mit technischen
  Daten der Z21. Die einfache Ansicht zeigt wichtige Werte wie Strom und
  Spannung, während die vollständige Ansicht eine detaillierte Übersicht
  über alle Statusflags bietet.
* **R-Bus- und RailCom-Ansichten:** Spezialisierte Widgets zur Überwachung
  von Rückmeldungen von R-Bus-Modulen und RailCom-fähigen Lokomotiven.
* **Geschwindigkeitsmessung:** Misst die Geschwindigkeit eines
  Modellzuges und berechnet die maßstabsgetreue Geschwindigkeit.
* **Lokomotivdecoder programmieren:** Ermöglicht das Erstellen einer
  Lokomotivliste sowie das Programmieren von Lokomotiven und Decodern.
  Der Funktionsumfang ist recht umfassend.

## Funktionsweise

Z21Dashboard wurde als **.NET MAUI Blazor Hybrid**-Anwendung mit **.NET 10**
entwickelt. Diese Architektur ermöglicht es, eine moderne webbasierte
Benutzeroberfläche (erstellt mit Blazor-Komponenten) als native
Desktop-Anwendung unter Windows auszuführen.

Z21Dashboard empfängt Events von der Z21-Zentrale, interpretiert diese und
bildet sie auf dem Dashboard ab. Dadurch werden Aktivitäten aus der Z21-App,
multiMAUS oder wlanMAUS auf dem Dashboard gespiegelt.

### Zentrale Architekturkonzepte

Für alle, die sich für die Architektur und Implementierung der Anwendung
interessieren, sind hier einige wichtige Konzepte:

* **Dynamisches Rendern von Komponenten:** Die Dashboard-Arbeitsfläche
  verwendet Blazors `<DynamicComponent>`, um nur die vom Benutzer
  ausgewählten Widgets zu rendern und dadurch eine optimale Leistung zu
  gewährleisten.
* **Zentrale Zustandsverwaltung:** Ein Singleton-Service,
  `DashboardStateService`, dient als zentrale Quelle für den Zustand des
  Dashboard-Layouts. Er lädt, führt zusammen und speichert die
  Benutzerkonfiguration.
* **Individuelles Drag-and-Drop:** Aufgrund eines bekannten Problems in
  .NET MAUI Blazor WebView
  ([dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205)) wurde ein
  robustes, eigenes Drag-and-Drop-Verfahren auf Basis grundlegender
  Mausereignisse (`mousedown`, `mousemove`, `mouseup`) implementiert.
* **Ereignisgesteuerte Benutzeroberfläche:** Die Widgets sind voneinander
  entkoppelt und reagieren auf Änderungen, indem sie Events von
  Singleton-Services (wie `IDashboardStateService` und `IZ21Client`)
  abonnieren.
* **Speicherung der Einstellungen:** Alle Benutzereinstellungen werden in
  einer einzigen Datei `app_data.json` im lokalen Ordner
  `AppData/Roaming` des Benutzers gespeichert. Die Verwaltung erfolgt durch
  einen dedizierten `AppDataService`.

## Erste Schritte

Für die Entwicklung der Z21Dashboard-Anwendung muss das .NET 10 SDK
installiert sein.

Wenn Sie Ihre eigene Version von Z21Dashboard anzeigen und erstellen möchten,
folgen Sie den untenstehenden Schritten. Wenn Sie die Anwendung nur verwenden
möchten, laden Sie die fertige Version herunter.

1. Das Repository von GitHub klonen
2. Die Lösungsdatei (`.sln`) in Visual Studio 2026 öffnen
3. Sicherstellen, dass das Projekt `Z21Dashboard` als Startprojekt festgelegt
   ist
4. Die Anwendung ausführen (F5 drücken)

## Häufig gestellte Fragen (FAQ)

### Wird Z21Dashboard mit Z21 START newGen funktionieren?

Derzeit hatte ich noch keine Möglichkeit, Z21Dashboard mit der
Z21 START newGen zu testen. Daher kann ich nicht sagen, ob Z21Dashboard
mit der Z21 START newGen funktioniert.

Auch das Handbuch "Z21 LAN Protocol" wurde noch nicht aktualisiert, um
die Änderungen am Z21-Protokoll aufzunehmen, die für die
Z21 START newGen möglicherweise erforderlich sind.

### Kann ich Z21Dashboard mit meiner Digikeijs DR5000 verwenden?

Ja, das können Sie. Voraussetzung ist jedoch, dass Sie in den
Einstellungen der DR5000 das Netzwerkprotokoll auf "Z21" eingestellt
haben. Wenn Sie ein anderes Protokoll ausgewählt haben, können Sie
Z21Dashboard nicht mit der DR5000 verwenden.

Z21Dashboard wurde mit einer DR5000 mit der Firmware 1.6.3 getestet und
funktioniert einwandfrei. Allerdings gibt es einige Informationen, die
die DR5000 nicht zurückmeldet, z. B. die Stromaufnahme während des
Fahrbetriebs und der Programmierung. Im Systemstatus meldet die DR5000
einen internen Kurzschluss.

Bitte beachten Sie, dass die Z21-Zentralen Multiprotokoll-Geräte sind,
während die DR5000 ausschließlich eine DCC-Zentrale ist. Da sich die
DR5000-Firmware 1.6.3 im Z21-Protokoll als eine Z21 (im schwarzen
Gehäuse) mit der Firmware-Version 1.29 meldet, kann nicht abgefragt
werden, welche Protokolle aktiviert sind. Daher werden in Z21Dashboard
sowohl DCC als auch Märklin-Motorola-Protokolle angezeigt. Die Auswahl
des Märklin-Motorola-Protokolls für Lokomotiven oder Weichen hat keine
Auswirkung.

### Warum wird eine eigene Drag-and-Drop-Implementierung verwendet?

Wie im GitHub-Issue
[dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205) beschrieben,
werden standardmäßige HTML5-Drag-and-Drop-Events nicht korrekt durch die
.NET MAUI Blazor WebView weitergeleitet. Die eigene Implementierung auf Basis
von Mausereignissen bietet eine zuverlässige und leistungsfähige Alternative.

### Wie füge ich dem Dashboard ein neues Widget hinzu?

1. Eine neue Blazor-Komponente erstellen
2. `DashboardStateService.cs` öffnen und in der Methode
   `GetDefaultComponentDefinitions()` einen Eintrag für das neue Widget
   hinzufügen
3. Falls erforderlich, die Methode `UpdateComponentParameters()` in
   `Dashboard.razor` aktualisieren, um Parameter an das neue Widget zu
   übergeben

Bestehende Benutzer sehen das neue Widget beim nächsten Start automatisch in
ihrem Einstellungsfenster.

### Warum gibt es keine Widgets für LocoNet und CAN-Bus?

Ich besitze eine z21start und habe daher keine LocoNet- oder CAN-Bus-Geräte,
mit denen ich entwickeln und testen kann. Sie können die erforderliche
Funktionalität gerne in Z21Client und Z21Dashboard implementieren.

## Einen Fehler gefunden?

Bitte erstellen Sie ein „Issue“ im Repository.

<hr>

# Application Z21Dashboard pour Windows

<a href="https://github.com/J-Wachs/Z21Dashboard/releases/latest" />Téléchargez la dernière version de Z21Dashboard ici</a>

<img src="./Z21Dashboard_fr.png" alt="Capture d’écran" style="max-width: 400px;">

Une application pour Windows. Elle fonctionne comme un
tableau de bord riche en fonctionnalités et configurable par l'utilisateur,
pour contrôler et surveiller une centrale ferroviaire miniature
Roco/Fleischmann Z21. Cette application utilise ma bibliothèque `Z21Client`
pour communiquer avec le matériel.

Dans la documentation, le terme « widget » est utilisé. Un « widget » désigne
une fonctionnalité qui s'exécute dans sa propre fenêtre sur le tableau de bord.

Le dépôt Z21Client est disponible ici :
https://github.com/J-Wachs/Z21Client

Z21Dashboard (et Z21Client) a été développé selon la méthode
« AI Pair Programming ».

## Nouveautés de cette version

Version 1.3 :

Pour les utilisateurs :

* Ajout de la localisation en allemand et en français
* Les libellés des boutons du widget de journal sont désormais
  traduits (ils étaient auparavant en anglais)
* Nouveau widget « Programmation des décodeurs de locomotives »
  permettant de créer un parc de locomotives et de programmer les
  locomotives et leurs décodeurs. Les fonctionnalités sont assez
  complètes. Le widget ne prend en charge que les CV non indexées
* Ajout d'une section importante au manuel d'utilisation sur la
  programmation des CV et des locomotives
* Les boutons « Alimentation de la voie activée » (dans les widgets
  « Connexion » et « Commande de locomotive ») s'affichent désormais
  dans un vert plus clair lorsque l'arrêt d'urgence est activé.
  Cela indique que l'alimentation de la voie est active et que
  l'arrêt d'urgence est activé
* Ajout d'un nouveau paramètre dans la configuration du tableau de
  bord permettant à l'utilisateur de choisir ce qui se passe lorsque
  Z21Dashboard se déconnecte de la centrale Z21, soit en cliquant
  sur le bouton « Déconnexion », soit en fermant l'application à
  l'aide du « X » dans le coin supérieur droit de la fenêtre.
  Les cinq options sont :
    1. Ne rien faire (par défaut)
    2. Envoyer une commande d'arrêt d'urgence à la Z21
    3. Envoyer une commande d'arrêt d'urgence, puis régler la vitesse
       à 0 pour toutes les locomotives en marche (vitesse > 0)
    4. Couper l'alimentation de la voie
    5. Couper l'alimentation de la voie, puis régler la vitesse à 0
       pour toutes les locomotives en marche (vitesse > 0)
* La commande de locomotive comporte désormais un régulateur de
  vitesse vertical sur le côté droit du widget

Pour les développeurs :

* Restructuration du code du projet Z21Dashboard en le répartissant
  dans des dossiers selon le type de fonctionnalité (widgets,
  services, etc.)
* Si vous avez cloné le composant LocoControl.razor pour créer
  votre propre commande de locomotive, vous devez mettre à jour
  votre composant avec le code qui affiche le bouton « Alimentation
  de la voie activée » en vert clair lorsque l'arrêt d'urgence
  est activé
* Info : Il existe actuellement un bogue dans MAUI qui empêche
  l'ajout du projet à un projet de test utilisant xUnit. Par
  conséquent, aucun test unitaire n'est inclus dans cette version

Corrections de bogues :

* L'événement de réception des données RailCom n'était pas
  correctement configuré pour les versions du firmware inférieures
  à 1.29
* Appuyer sur F5 dans l'application provoquait le redémarrage du
  tableau de bord. Ce n'est plus le cas

Modifications techniques :

* Mise à jour de Z21Client vers la version du 2026-12-14
* Modification de la classe qui suit le temps de fonctionnement
  des locomotives afin que les données soient désormais enregistrées
  lorsque l'utilisateur clique sur le bouton « Déconnexion » et,
  comme auparavant, à la fermeture de l'application
* Suppression de l'interrogation manuelle des données RailCom de
  la Z21. Seules les données RailCom envoyées par la Z21 à la suite
  d'un événement sont désormais reçues

## Public cible de l'application

Z21Dashboard s'adresse à deux groupes d'utilisateurs :

* Les passionnés de modélisme ferroviaire qui souhaitent disposer d'une vue
  d'ensemble non proposée par multiMAUS, wlanMAUS ou l'application Z21
  officielle, mais qui ne souhaitent pas une solution plus complexe telle
  qu'un logiciel d'automatisation du fonctionnement du réseau miniature.
* Les passionnés de modélisme ferroviaire qui, en plus de ce qui précède,
  souhaitent développer des logiciels pour la Z21 et peuvent donc s'inspirer
  de Z21Dashboard ou l'utiliser comme point de départ pour une nouvelle
  application. L'un des objectifs pourrait être d'ajouter des fonctionnalités
  CAN-bus et LocoNet aux centrales Z21 (modèles à boîtier noir).

## Fonctionnalités

Z21Dashboard offre une interface utilisateur moderne et interactive avec les
fonctionnalités principales suivantes :

* **Gestion des langues** : Si l'application est exécutée avec le français
  comme langue, les textes français sont affichés ; sinon, les textes
  anglais sont affichés.
* **Tableau de bord dynamique avec glisser-déposer** : Les utilisateurs
  peuvent déplacer et réorganiser librement les widgets sur une
  « surface libre » afin de créer une disposition personnalisée.
* **Disposition configurable par l'utilisateur** : Un panneau de paramètres
  central permet d'afficher ou de masquer les différents widgets afin
  d'adapter le tableau de bord aux besoins de l'utilisateur.
* **Disposition persistante** : La disposition personnalisée de l'utilisateur,
  y compris la position et la visibilité des widgets, est automatiquement
  enregistrée et restaurée entre les sessions.
* **Architecture propre** : Construite selon les principes de la Clean
  Architecture, garantissant une séparation claire entre la logique,
  l'infrastructure de l'application et l'interface utilisateur.
* **Surveillance en temps réel** : Les widgets s'abonnent aux flux de données
  en direct de `Z21Client` pour afficher les mises à jour de statut en temps
  réel :

  * Vitesse, direction et fonctions des locomotives
  * État de l'alimentation de la voie
  * Position des aiguillages
  * État général du système, courant et tension
  * Données de rétroaction R-Bus et RailCom
* **Contrôle interactif** : Fournit un widget dédié « Contrôle de locomotive »
  pour contrôler en temps réel la vitesse, la direction et les fonctions
  d'une locomotive sélectionnée (nécessite une z21/z21start déverrouillée ou
  une Z21/Z21 XL).
* **Stockage des paramètres** : Les paramètres importants, tels que
  l'adresse IP de la Z21 et les noms de locomotives définis par l'utilisateur,
  sont stockés localement afin de garantir une expérience fluide après les
  redémarrages.

## Widgets du tableau de bord

Le tableau de bord se compose de widgets spécialisés, chacun ayant une
fonction spécifique. Tous les widgets peuvent être déplacés et masqués par
l'utilisateur.

* **Vue de connexion** : Permet d'établir et de surveiller la connexion à la
  Z21. Elle fournit également des commandes pour l'alimentation de la voie
  et l'arrêt d'urgence.
* **Contrôle de locomotive** : Permet à l'utilisateur de sélectionner,
  piloter et surveiller la vitesse, la direction et les fonctions (F0-F31)
  d'une locomotive. Le widget est mis à jour en temps réel si la locomotive
  est contrôlée depuis multiMAUS, wlanMAUS ou l'application Z21.
* **Locomotives avec temps de fonctionnement** : Affiche un aperçu des
  locomotives contrôlées par la centrale Z21 (tous types) ou précédemment
  contrôlées. Affiche le temps de fonctionnement total et l'état actuel.
  Les utilisateurs peuvent attribuer des noms personnalisés aux adresses
  des locomotives.
* **Graphique de consommation électrique** : Un graphique mis à jour en
  temps réel affichant le courant (mA) et la tension de voie (V) provenant
  de la Z21.
* **Emplacements de locomotives** : Affiche l'état des 120 emplacements
  internes de locomotives dans la mémoire de la Z21, fournissant ainsi une
  vue de bas niveau. Basé sur des appels non documentés à la centrale Z21.
* **Aiguillages** : Une liste affichant les positions actuelles (par exemple
  voie directe ou voie déviée) de tous les aiguillages récemment actionnés.
* **État du système (simple et complet)** : Deux widgets affichant les
  données techniques de la Z21. La vue simple affiche les valeurs
  principales comme le courant et la tension ; la vue complète fournit un
  aperçu détaillé de tous les indicateurs d'état.
* **Vues R-Bus et RailCom** : Widgets spécialisés permettant de surveiller
  les informations de rétroaction provenant des modules R-Bus et des
  locomotives équipées de RailCom.
* **Mesure de vitesse** : Mesure la vitesse d'un train miniature et calcule
  la vitesse à l'échelle réelle.
* **Programmation des décodeurs de locomotives** : Permet de créer un
  registre de locomotives et de programmer les locomotives et les décodeurs.
  Les fonctionnalités sont assez complètes.

## Fonctionnement

Z21Dashboard est conçu comme une application **.NET MAUI Blazor Hybrid**
utilisant **.NET 10**. Cette architecture permet à une interface moderne
basée sur le Web (construite avec des composants Blazor) de fonctionner comme
une application de bureau native sous Windows.

Z21Dashboard reçoit les événements de la centrale Z21, les interprète et les
reflète sur le tableau de bord. Cela signifie que l'activité provenant de
l'application Z21, de multiMAUS ou de wlanMAUS est également reflétée sur le
tableau de bord.

### Concepts fondamentaux de l'architecture

Pour ceux qui s'intéressent à l'architecture et à l'implémentation de
l'application, voici quelques concepts importants :

* **Rendu dynamique des composants** : La surface du tableau de bord utilise
  le `<DynamicComponent>` de Blazor pour afficher uniquement les widgets
  sélectionnés par l'utilisateur, garantissant ainsi des performances
  optimales.
* **Gestion centralisée de l'état** : Un service singleton,
  `DashboardStateService`, sert de source unique de vérité pour la
  disposition du tableau de bord. Il charge, fusionne et enregistre la
  configuration de l'utilisateur.
* **Glisser-déposer personnalisé** : En raison d'un problème connu dans
  .NET MAUI Blazor WebView
  ([dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205)), un mécanisme
  personnalisé et robuste de glisser-déposer basé sur les événements
  fondamentaux de la souris (`mousedown`, `mousemove`, `mouseup`) a été
  implémenté.
* **Interface utilisateur pilotée par les événements** : Les widgets sont
  découplés et réagissent aux changements en s'abonnant aux événements des
  services singleton (tels que `IDashboardStateService` et `IZ21Client`).
* **Stockage des paramètres** : Tous les paramètres utilisateur sont
  enregistrés dans un seul fichier `app_data.json` dans le dossier local
  `AppData/Roaming` de l'utilisateur, géré par un service dédié
  `AppDataService`.

## Premiers pas

Pour développer l'application Z21Dashboard, le SDK .NET 10 doit être installé.

Si vous souhaitez afficher et compiler votre propre version de Z21Dashboard,
suivez les étapes ci-dessous. Pour utiliser simplement l'application,
téléchargez la version prête à l'emploi.

1. Cloner le dépôt depuis GitHub
2. Ouvrir le fichier solution (`.sln`) dans Visual Studio 2026
3. Vérifier que le projet `Z21Dashboard` est défini comme projet de démarrage
4. Exécuter l'application (appuyer sur F5)

## Foire aux questions (FAQ)

### Z21Dashboard fonctionnera-t-il avec la Z21 START newGen ?

À l'heure actuelle, je n'ai pas eu la possibilité de tester Z21Dashboard
avec la Z21 START newGen et je ne peux donc pas dire si Z21Dashboard
fonctionne avec la Z21 START newGen.

Le manuel "Z21 LAN Protocol" n'a pas non plus été mis à jour pour
inclure les modifications du protocole Z21 qui pourraient être
nécessaires pour la Z21 START newGen.

### Puis-je utiliser Z21Dashboard avec ma Digikeijs DR5000 ?

Oui, c'est possible. Cependant, vous devez avoir configuré le protocole
réseau sur "Z21" dans les paramètres de la DR5000. Vous ne pouvez pas
utiliser Z21Dashboard avec la DR5000 si vous avez sélectionné un autre
protocole.

Z21Dashboard a été testé avec une DR5000 équipée du firmware 1.6.3, et
il fonctionne très bien. Cependant, la DR5000 ne renvoie pas certaines
informations, comme la consommation de courant en fonctionnement et
lors de la programmation. Dans l’état du système, la DR5000 signale
un court-circuit interne.

Veuillez noter que les centrales Z21 sont des appareils multiprotocoles,
alors que la DR5000 est exclusivement une centrale DCC. Comme le
firmware 1.6.3 de la DR5000, avec le protocole Z21, s'identifie comme
une Z21 (dans un boîtier noir) avec la version de firmware 1.29, il n'est
pas possible de lui demander quels protocoles sont activés. Vous verrez
donc à la fois les protocoles DCC et Märklin Motorola dans Z21Dashboard.
La sélection du protocole Märklin Motorola pour les locomotives ou les
aiguillages n'aura aucun effet.

### Pourquoi utiliser une implémentation personnalisée du glisser-déposer ?

Comme décrit dans le problème GitHub
[dotnet/maui#2205](https://github.com/dotnet/maui/issues/2205), les événements
HTML5 standard de glisser-déposer ne sont pas correctement transmis par
.NET MAUI Blazor WebView. L'implémentation personnalisée utilisant les
événements de la souris constitue une alternative fiable et performante.

### Comment ajouter un nouveau widget au tableau de bord ?

1. Créer votre nouveau composant Blazor
2. Ouvrir `DashboardStateService.cs` et ajouter une entrée pour votre nouveau
   widget dans la méthode `GetDefaultComponentDefinitions()`
3. Si nécessaire, mettre à jour la méthode `UpdateComponentParameters()`
   de `Dashboard.razor` afin de transmettre les paramètres à votre nouveau
   widget

Les utilisateurs existants verront automatiquement le nouveau widget dans
leur panneau de paramètres au prochain démarrage.

### Pourquoi n'y a-t-il pas de widgets pour LocoNet et CAN-bus ?

Je possède une z21start et ne dispose donc d'aucun appareil LocoNet ou CAN-bus
pour développer et tester ces fonctionnalités. Vous êtes les bienvenus pour
implémenter les fonctionnalités nécessaires dans Z21Client et Z21Dashboard.

## Vous avez trouvé un bug ?

Veuillez créer une « issue » dans le dépôt.
