# Designdokument (arbejdstitel: "Skyttegravskrig")

Status: tidligt udkast. Alt kan ændres. Tal er pladsholdere til test.

## 1. Idé i én sætning
Et turbaseret kampagnekort i War of the Ring-stil, hvor du som i Company of Heroes kæmper slagene enten som RTS eller ved at simulere dem. Setting: første-verdenskrig-agtig skyttegravskrig på et fiktivt kontinent.

## 2. Spilmåder
- **Mod AI** (første mål). **1 mod 1** senere.
- Alle spillerhandlinger er enkle kommandoer, der kan gemmes og afspilles. Det gør AI-modstander, replay og senere multiplayer lettere.
- Hver slag kan **simuleres** (auto-resolve) eller **spilles som RTS**. Begge bruger samme regler og data.
- Auto-resolve = samme slag, hvor begge sider bare angriber uden at tænke taktisk. En dygtig spiller skal kunne slå det med færre tab.

## 3. Tid
- 1 tur = 1 dag.
- 3-4 handlinger pr. dag (en pulje, hvor hver handling er én enhed, der gør én ting).
- Et slag: 1 minut i spillet ≈ 1 dag på kampagnekortet (tal kan justeres).

## 4. Enheder
Tre typer (alle tre findes fra start):

| Enhed | Opgave |
|---|---|
| **Soldater** | Kæmper, erobrer, bemander angrebsstillinger |
| **Ingeniør** | Graver skyttegrave, lægger miner og fælder, befæster bygninger |
| **Avanceret ingeniør** | Rydder miner, graver angrebsgrave, sætter kanoner op, kan se om en stilling er bemandet |

- Én soldaterenhed = **altid 100 mand** (fast tal for enkel matematik). Enhedens styrke er antallet af mand, så tab tæller direkte. I RTS-slaget styres en enhed som en blok (regiment), ikke som enkeltsoldater.
- Tab i slag betyder færre mand i enheden. Man kan betale for at fylde den op igen (ekstra pengebrug).
- Enheder får erfaring ved at overleve hændelser, vinde slag og holde/erobre regioner. Ikke ved blot at bevæge sig.
- **Du har kun disse tre enheder hele spillet.** Penge går til at gøre dem bedre, ikke til at købe flere.
- Opgraderinger er valg med pris. Eksempel: en soldaterenhed kan blive **hurtigere**, men rammer så oftere miner og fælder (højere minerisiko).
- Penge kan også gå til at **opgradere forsvaret** i en region, så det holder angriberen beskæftiget længere.
- Enheder får niveauer af erfaring (se afsnit 4 om erfaring).
- **Ingeniørenheder er 100 arbejdere**, ikke soldater. De er brikker på bordet. Miner tager 10% af dem ligesom af soldaterne, og de kan ikke bemande.

## 5. Regioner
- Regioner er grupperet i **lande** (se afsnit 19). Hver region har et terræn og plads til et antal stillinger.
- Terræn i første version: **græs, skov, by**. Is og ørken udskudt.

| Terræn | Gravehastighed | Skjul | Note |
|---|---|---|---|
| Græs | Hurtig | Lav | Nemt at grave, nemt at blive set |
| Skov | Langsom | Høj | Svært at bygge, men skjult |
| By | Middel | Middel | Bygninger er færdigt cover |

## 6. Forsvar og angreb
- **Forsvar bemandes af befolkningen** (antal efter landets ejede regioner, se afsnit 19). Det koster ikke soldater.
- Hver **bemanding** er en gruppe på **5 mand** (fx 3 ved et maskingevær og 2 ved en kanon). Et land har lige så mange bemandinger, som du ejer regioner i det (Luxembourg 1-2, Frankrig 1-6).
- Én bemanding kan dræbe 10-20 angribere, hvis det går godt. 5 bemandinger er 25 mand mod fx 100 angribere, og det er et stærkt forsvar.
- Groft regnestykke for en soldaterenhed på 100: ca. 10-20 mand tabt pr. bemanding, hvis forsvaret får det godt. 1-2 bemandinger er billige at tage, 3 er dyre, 4-5 er en fæstning, der kræver kanoner, forberedelse eller omgåelse.
- Forsvarets styrke kommer af, hvor mange regioner du ejer i landet. Opgraderinger laves senere.
- Dermed vælger man, hvilke regioner der er frontlinje og skal have mange bemandinger, og hvilke der nøjes med 1.
- **Angreb bemandes af dine soldater.**
- Skyttegrave, kanoner og befæstede huse kræver bemanding for at virke. Miner, fælder og pigtråd er **passive** og kræver ingen.
- Man kan bygge mere, end man kan bemande.

## 7. Bluff og skjult information
- Om en stilling er bemandet, ser fjenden først, når han går ind i regionen, eller hvis en avanceret ingeniør spejder.
- Tomme stillinger kan overtages af fjenden, og de giver kun halvt cover til en ingeniør har vendt dem.
- AI'en skal følge samme regler (ingen snyd) og kan selv bluffe.

## 8. Skyttegrave
Tre niveauer: hurtig, standard, befæstet. Alle koster tid, arbejdskraft, materialer og risiko for opdagelse. Terrænet afgør hastighed og skjul. Befæstninger bliver stående efter slaget.

## 9. Miner
- Tager en procentdel af en enheds styrke (fx 10%, altså 10 mand af 100).
- Valg: løb igennem (mist styrke, hurtigt) eller ryd først (koster handlinger, giver forsvareren tid).

## 10. Når en region angribes
Tre valg for forsvareren:
1. **Hjælp:** send soldater (afstand = forsinkelse, for langt væk = for sent)
2. **Ofre den:** soldaterne er frie, men du mister regionen
3. **Modangrib:** tag en af fjendens regioner, mens hans hær er optaget

## 11. Tabte regioner
- Kan efterlades som **ingenmandsland** (ingen indkomst, ingen bemanding).
- Angriberen har første ret i ca. 1 uge. Regionen kommer tilbage af sig selv efter 1-2 uger (måske op til en måned, testes).
- Hurtig oprydning: ca. 3 handlinger, så den bliver flad og tom.
- Besættelsestid og udmattelse forhindrer endeløs bytning.

## 12. Udskudt (bevidst)
Forsyning og mad (idé: mere kontrolleret område = mere mad), moral og desertion, is og ørken, tiers (kanoner er flyttet ind i hoveddesignet, se afsnit 16), zoom mellem kort og slag, flere spillere, Mount & Blade-tilstand.

## 13. Kampagnestruktur
```
Dag: vælg 3-4 handlinger
 -> flyt/bygg/bemand/ryd/spejd
 -> hændelser og slag (simulér eller RTS)
 -> erfaring, tab, erobring
 -> fjendens dag
```

## 14. Besluttet
- **Synlighed:** fjendtlige regioner vises i fjendens farve. Skyttegrave og befæstninger kan ses inden for **3 regioner**. **Bemanding** ses kun ved at gå ind i regionen eller med en avanceret ingeniør.
- **Flere enheder:** nej. Tre enheder hele spillet. Penge går til opgraderinger af enheder og forsvar.
- **Tab af hær:** enheden **trækker sig tilbage**, mister niveau og kan ikke angribe igen i **7 dage**. (Antagelse: enheder dør ikke permanent.)
- **Slaglængde:** **30 minutter (= 30 dage)**. Når tiden er gået, **vinder forsvaret**. Angriberen skal bryde igennem inden da. Stærkt forsvar kan altså holde ud, medmindre angriberen spiller godt og har bygget et godt angreb op.
- **Ingenmandsland:** genopstår efter **2 uger**. Angriberen har første ret de første 7 dage.
- **Materialer:** befæstninger koster mønter (ud over handlinger og dage).
- **Pigtråd:** bygges ikke for sig selv, men følger med den befæstede skyttegrav.
- **Oprydning af ingenmandsland:** kan udføres af ingeniøren og den avancerede ingeniør.
- **Avanceret ingeniør:** laver kun sine egne opgaver (rydde miner, grave angrebsgrave, sætte kanoner op, spejde) plus oprydning, ikke ingeniørens.
- **Indkomst:** hver ejet region giver 1 mønt hver 60. dag. Første udbetaling er ved start (dag 1), derefter dag 61, 121 osv.
- **Pung:** mønterne fra alle dine regioner går i én fælles pung, som kan bruges på alt.
- **Bemanding:** hver ejet region giver 1 bemanding (5 mand) til landets pulje. Du placerer selv landets bemandinger i landets regioner, fx 4 ved fronten og 1 i to rolige regioner.

## 15. Åbne spørgsmål
- Hvad kan man opgradere, og hvad koster det (enhedens niveauer og forsvaret)?
- Hvad sker der, hvis alle tre enheder er trukket tilbage samtidig?

## 16. Strategisk sten-saks-papir
- **Stærkt forsvar** (4-5 bemandinger) slår et frontalt angreb.
- **Kanoner** (sat op af den avancerede ingeniør) slår stærkt, stillestående forsvar.
- **Omgåelse** slår koncentreret forsvar: penge brugt på at gøre én region stærk mangler i de andre, så de kan løbes over.

Kanonens begrænsninger (forslag, ikke besluttet), så de ikke gør grave værdiløse:
- Opsætning koster handlinger og dage, og slaget har kun 30 dage.
- Kanonstillingen kan ses inden for 3 regioner og kan angribes.
- Kanonen er svag i nærkamp og skal beskyttes.
- Befæstede grave og skov dæmper virkningen.

Forsvarerens svar på kanoner: egne kanoner, udfald mod kanonstillingen, skjul i skov og befæstede grave.

## 17. Evakuering som bluff og forsvar mod kanoner (forslag)
- Forsvareren kan **tage bemandingen ud** af stillingerne (evakuere), mens grave og befæstninger bliver stående.
- Fjenden kan se befæstningerne på afstand (3 regioner), men ikke at de er tomme. Det er bluffen.
- Under kanonbeskydning mister en bemandet stilling folk, mens en tom stilling kun tager skade på strukturen. Fjenden kan altså bruge tid og skud på tomme grave.
- Pris og risiko: det koster en handling at evakuere og en handling at bemande igen, og hvis fjenden rykker ind, mens stillingerne er tomme, er regionen svag.
- Modtræk: den avancerede ingeniør kan opdage, at stillingerne er tomme, og angriberen kan så rykke frem, mens kanonerne er stoppet.
- I RTS-slaget bliver det et timingspil: forsvarerne trækker sig i dækning under beskydning og skal tilbage i grave, når beskydningen stopper.
- Hovedstaden nævnt som mål for kanoner: kan blive krigens mål (se åbne spørgsmål om sejrsbetingelse).

## 18. Sejrsbetingelse (besluttet: faste tællinger)
- Kortet har et **ulige** antal hovedstæder (fx 3 eller 5).
- Hver **60. dag** er der en pointtælling: spillets sponsorer tjekker, hvem der ejer flest hovedstæder.
- Fører en side med mindst 1 hovedstad, starter **dommedagsuret** for den anden side: 60 dage til at få lige mange eller flere, enten ved at erobre eller ved at forsvare sig.
- Ved næste tælling: er man stadig bagud, **taber man**. Er man lige eller foran, stopper uret.
- En hovedstad i ingenmandsland tæller for ingen. Står det lige, er der intet ur.
- Uret skal være synligt for begge sider hele tiden.
- Hovedstæder er store regioner med højeste forsvarsniveau (5 bemandinger) og er naturlige mål for kanoner.
- Tiderne ligger i `GameRules`. Til sammenligning: et slag varer højst 30 dage, tilbagetrækning 7 dage og ingenmandsland 14 dage.

Faste tællinger gør **timing** til en del af spillet: erobrer man en hovedstad lige før en tælling, får modstanderen 60 dage. Erobrer man den lige efter, får han næsten 120. Det er bevidst.
- Nedtællingen til næste tælling skal altid være synlig for begge sider.
- Forslag til at dæmpe sidste-øjebliks-erobringer: en erobret hovedstad tæller først som ens egen efter `captureHoldDays` (3 dage), jf. afsnit 11.

## 19. Lande, økonomi og bemanding (tolkning, skal bekræftes)
- Regioner er grupperet i **lande**. Landets størrelse er antallet af regioner: Luxembourg har 2, Frankrig har 6.
- Hver region, du ejer, giver **1 mønt** og **1 bemanding** (en gruppe på 5 mand).
- Ejer du alle 6 franske regioner: 6 mønter og 6 bemandinger. Mister du 1 region til fjenden: 5 mønter og 5 bemandinger.
- Mister du en region, mister du bemandingen i den, og hvis du så har flere bemandinger placeret end du har råd til, skal du fjerne en.
- Forsvarsniveau i et land er derfor 1 til antallet af regioner (små lande 1-2, store 1-5 eller 1-6).
- Fjender kan dermed **nage i kanten** af et land og svække forsvaret af hovedstaden, uden at røre den.

### Tilbagetrækning af bemanding
- Bemandingen kan **kun trækkes tilbage**, ikke flyttes frem til en truet stilling.
- Ser du fjenden gøre et angreb klar i en region, kan du trække bemandingen ud (jf. afsnit 17).
- Når fjendens soldater først stormer ind, er det **for sent** for de forreste stillinger at trække sig. De bagerste kan måske nå det.
