# Skyttegravskrig (arbejdstitel)

Turbaseret kampagnekort (War of the Ring-stil) + RTS-slag (Company of Heroes-stil) eller simulering. Første-verdenskrig-agtig skyttegravskrig på et fiktivt kontinent. Læs `Docs/DESIGN.md` for hele designet.

## Teknisk
- Godot 4.7 (.NET-udgaven), C#
- Alle C#-projekter bruger .NET 10 (`net10.0`), ikke Godots standard `net8.0`, som ikke længere får opdateringer.
- Input via Godots Input Map (navngivne handlinger, ikke faste taster)
- Git + GitHub, små commits
- Mod AI først, 1 mod 1 senere
- Projektet skiftede fra Unity til Godot, inden der blev skrevet kode. `DESIGN.md` kan stadig bruge Unity-ord: ScriptableObject = Resource, prefab = scene, GameObject = node.

## Kerneregler for design (bryd dem ikke uden at spørge)
- Kampagnen er turbaseret: 1 tur = 1 dag, 3-4 handlinger pr. dag.
- Tre startenheder: Soldater, Ingeniør, Avanceret ingeniør.
- Forsvar bemandes af befolkningen. Angreb bemandes af soldater.
- Regioner er grupperet i lande. Hver ejet region giver 1 bemanding (5 mand) til landets pulje og 1 mønt til din fælles pung hver 60. dag (første gang ved start). Regler ligger i `Campaign/CountryRules`.
- Soldater og ingeniører er hver 100 mand/arbejdere (brikker på kortet). Ingeniører bemander ikke.
- Miner/fælder/pigtråd er passive. Skyttegrave/kanoner/befæstede huse kræver bemanding.
- Bluff: bemanding er skjult for fjenden, indtil han går ind eller spejder.
- AI spiller efter samme regler som spilleren og får ikke skjult information.
- Simulering = samme slagregler som RTS, bare uden spillerens taktik.

## Arkitektur
- **Alle tal og regler ligger i Godot Resources** (`.tres`-filer i `Data/`). Ingen hardcodede stats. Globale tal ligger i `GameRules`.
- **Spillogik adskilt fra visning.** Kampagne- og kamplogik ligger i et rent C#-projekt (`Logic/`), der ikke bruger Godot. Det kan køre uden noder, UI og grafik, så det kan simuleres og testes med `dotnet test`.
- Godot-delen (`Scripts/`) viser spillet, læser input og sender kommandoer til logikken. Resources oversættes til almindelige C#-klasser i `Logic/Definitions` med `ToDefinition()`, før logikken bruger dem. `DefinitionChecks` tjekker dataene mod reglerne.
- **Resources må ikke pege på hinanden i ring.** Godot kan ikke gemme det (testet: referencen bliver `null`). Derfor ligger veje mellem regioner i `MapData` som `RegionLink` (én gang pr. vej), ikke som naboer i hver region.
- **Alle spillerhandlinger er kommandoer** (fx `MoveCommand`, `BuildCommand`, `ManCommand`) i en kommandokø. De kan gemmes, afspilles og senere sendes fra en anden spiller.
- **Gemmefiler** skal indeholde kampagnens tilstand som almindelige C#-klasser (ikke Resources).
- Kort og slag er to adskilte scener. `BattleSetup` går ind, `BattleResult` kommer ud.
- Namespaces følger mapperne: `DetNyeLand.Definitions`, `.Campaign`, `.Battle`, `.AI`, `.Core` i `Logic/` og `DetNyeLand.Data`, `.View`, `.UI` i `Scripts/` (`Bootstrap` ligger i `DetNyeLand`).
- Godot har sin egen `Side` (Left, Top ...). I Godot-delen betyder `Side` altid spillets sider via et globalt alias i `Scripts/GlobalUsings.cs`. Skriv `Godot.Side`, hvis du mener Godots.
- Enums til typer. Ingen magiske tal og strenge.
- Nye enum-værdier tilføjes altid til sidst. De gemmes som tal i `.tres`-filerne, så en ny rækkefølge ødelægger data.
- `[Export]` på properties med `private set`, ikke offentlige felter: `[Export] public int ActionsPerDay { get; private set; } = 3;`
- Godot gemmer kun værdier, der er forskellige fra standardværdien i koden. Ændrer man en standardværdi i koden, ændrer alle `.tres`-filer, der bruger den, sig også. Tjek dem først.
- Kodenavne på engelsk.

## Mappestruktur
```
project.godot              (Godot-projektet)
Skyttegravskrig.csproj     (Godot-delens C#)
Skyttegravskrig.slnx       (samler alle C#-projekter)
Data/          (.tres-filer med regler og testdata)
  GameRules.tres
  TestGame.tres  (GameData: samler alle data til et testspil)
  Terrain/  Units/  Fortifications/  Maps/
Scenes/        (Bootstrap er første scene; senere Campaign, Battle, Sandbox)
Scripts/       (Godot-delen)
  Bootstrap.cs (indlæser og tjekker data)
  Data/        (Resource-klasser med ToDefinition())
  View/        (visning af kort og slag, kamera, ordrer)
  UI/
Logic/         (rent C#-projekt uden Godot)
  Definitions/ (data som almindelig C# + DefinitionChecks)
  Campaign/    (tilstand, startopstilling, udbetaling, bemandingspuljer; senere ture og handlinger)
  Battle/      (slaglogik og simulering)
  AI/
  Core/        (fælles typer som enums, kommandoer, gem/indlæs, events)
Tests/         (tests af Logic)
Art/  Audio/
Docs/
```

## Byg og test
- `dotnet build Skyttegravskrig.slnx` bygger alle tre C#-projekter.
- `dotnet test Skyttegravskrig.slnx` kører testene af logikken.
- `godot --headless --path . --import` lader Godot scanne projektet (laver `.uid`-filer til nye scripts).
- `godot --headless --path . --build-solutions --quit` bygger, som Godot-editoren gør.
- `godot --headless --path . -- --check` tjekker dataene i `Data/` mod reglerne og viser starten (slutter med fejlkode 1 ved problemer).
- Byg uden fejl før `--check`. Fejler bygningen, kører Godot den gamle kode, og tjekket siger måske "OK" alligevel.

## Arbejdsmetode med Claude
- Én lille opgave ad gangen. Foreslå en kort plan før større ændringer.
- Scener (`.tscn`) og resources (`.tres`) er tekstfiler, som Claude gerne må lave og rette. Sig det, når det sker.
- En `.uid`-fil hører til filen ved siden af (fx `Unit.cs.uid`). Flyt og omdøb dem sammen, og slet dem ikke. Rør ikke `.godot/` (Godot laver den selv).
- Skriv manuelle trin i Godot som en kort punktliste.
- Byg og test, før du siger, at noget virker.
- Spørg ved uklare designvalg i stedet for at gætte.
- Hold dig til første version (se "Udskudt" i DESIGN.md).

## Udviklingsplan
1. (Færdig) Godot-projekt, `.gitignore`, mappestruktur, C#-projekter (Godot-delen, `Logic`, `Tests`), data-scripts
2. (Færdig) Datastrukturer for regioner, enheder, befæstninger og regler (Resources med testdata)
3. Kampagnekort uden grafik: regioner, ture, handlingspulje, kommandoer. Delt i 3a (færdig): data som almindelig C# med tjek; 3b (færdig): kampagnens tilstand, startopstilling og gemmefil; 3c: dage, ture, handlinger og kommandoer
4. Handlinger: flyt, grav, læg mine, bemand, ryd, spejd
5. Simpelt slagmodul uden grafik (og dermed simulering)
6. Simpel AI til kampagnekortet
7. RTS-slag med kamera, ordrer og cover
8. Forbind kort og slag
9. Udskudt-listen
