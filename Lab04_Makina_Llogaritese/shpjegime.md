# Laboratori 4 – Makina llogaritëse 

**Lënda:** Programim i Avancuar  
**Programi:** Master Shkencor në Inxhinieri Informatike  
**Grupi:** 1-A  
**Punoi:** Andja Cane  
**Pranoi:** Prof. Asoc. Hakik Paci

---

## Përshkrim i përgjithshëm

Ky projekt është një kalkulator desktop në C# me Windows Forms. Ai kryen veprime bazë dhe shtesë, ruan historikun e rezultateve, përdor memorien dhe pranon hyrje si nga butonat ashtu edhe nga tastiera. Llogaritjet bëhen me `decimal`.

Projekti ndahet në tri pjesë me përgjegjësi të qarta:

| Pjesa | Roli |
|---|---|
| **Form1** | Reagon ndaj klikimeve dhe tastierës, mban gjendjen e llogaritjes, shfaq rezultatin dhe gabimet. |
| **Llogaritesi** | Klasë e pavarur nga ndërfaqja; përmban vetëm llogaritjet (`Shto`, `Zbrit`, `Shumezo`, `Pjesto`, …). Mund të testohet pa formë. |
| **Historia** | Klasë e vogël që ruan të dhënat e një llogaritjeje: `Shprehja` dhe `Rezultati`. |

---

## Zgjedhja e rendit të llogaritjes

Kalkulatori llogarit **sipas rendit të futjes**, si makinat e thjeshta, dhe **jo** sipas prioritetit të operatorëve.

**Shembull:** `5 + 3 × 2 =` jep **16**.

1. Kryhet `5 + 3` = 8.
2. Rezultati 8 shumëzohet me 2 = 16.

Në matematikën standarde përgjigjja do të ishte 11, por këtu ndiqet rendi i shtypjes së tasteve.

**Si funksionon:** programi ruan një operand dhe një operator në pritje. Kur përdoruesi shtyp operatorin e radhës, kalkulatori kryen së pari veprimin e zgjedhur më parë, pastaj vazhdon me rezultatin e ri.

---

## 3. Ndërfaqja

Ndërfaqja përmban:


![Ndërfaqja](nderfaqja.png)

*Fig. 1.1 – Ndërfaqja e kalkulatorit*

---


## Butonat dhe handler-i i përbashkët

Butonat krijohen me `AddButton`, e cila merr tekstin, emrin dhe veprimin e butonit. Veprimi ruhet te `Tag`. Kur klikohet një buton, ngjarja kalon te `Butoni_Click`. Parametri `sender` tregon cilin kontroll u klikua; kodi lexon butonin dhe `Tag` e tij.

Nëse emri i butonit fillon me `btnDigit`, handler-i e kalon shifrën te `FutShifren`. Për butonat e tjerë përdoret `switch`, që thërret metodën përkatëse, për shembull `ZgjidhOperatorin`, `Llogarit`, `AplikoPerqindjen`. Një handler i përbashkët shmang dhjetë metoda pothuajse të njëjta për shifrat.

## Gjendja e llogaritjes

Gjendja është informacioni që forma duhet të mbajë **ndërmjet klikimeve**:

| Variabla | Roli |
|---|---|
| `vleraPare` | Ruan operandin e parë. |
| `operatori` | Ruan veprimin që pret operandin tjetër. |
| `nisNumerTeRi` | Flamur që tregon nëse shifra e radhës nis numër të ri apo i shtohet hyrjes aktuale. |
| `memoria` | Ruan vlerën për `MC`, `MR`, `M+`, `M−`. |

**Shembull:** pas shtypjes së `+`, ekrani mund të tregojë operandën e dytë, ndërsa `vleraPare` dhe `operatori` ruajnë të dhënat e nevojshme për përfundimin e veprimit. Flamuri `nisNumerTeRi` bën që shifra pas operatorit të nisë numër të ri, në vend që t'i shtohet numrit të parë.

---

##  Historia e llogaritjeve 

- Një objekt **`Historia`** ka dy properties: `Shprehja` dhe `Rezultati`.
- Pas një llogaritjeje të përfunduar, forma krijon një objekt të tillë dhe e shton në **ListBox**.
- Metoda **`ToString`** e klasës `Historia` përcakton tekstin që shfaqet në çdo rresht (p.sh. `12 + 7 = 19`).
- Kur përdoruesi zgjedh një rresht, forma merr rezultatin nga objekti i zgjedhur dhe e vendos **përsëri në ekran**.

Kështu historiku është i dobishëm për të vazhduar një llogaritje nga një rezultat i mëparshëm.

---

##  Memoria 

Memoria është një vlerë **e veçantë** nga rezultati në ekran.

| Tasti | Veprimi |
|---|---|
| `MC` | E vendos memorien në zero. |
| `MR` | Shfaq vlerën e ruajtur. |
| `M+` | I shton memories numrin aktual. |
| `M−` | I zbret memories numrin aktual. |

Këto taste lejojnë mbledhjen ose zbritjen e disa vlerave pa i kopjuar çdo herë në një shprehje të vetme.

---

##  Pse `decimal` në vend të `double`

`double` ruan numrat me **pikë lëvizëse binare**. Disa thyesa dhjetore, si `0.1` dhe `0.2`, nuk kanë paraqitje të fundme në bazën 2, ndaj ruhen si vlera shumë të afërta. Për këtë arsye mbledhja mund të shfaqë një mbetje të vogël:

```csharp
double a = 0.1 + 0.2;     // 0.30000000000000004
decimal b = 0.1m + 0.2m;  // 0.3
```

`decimal` përdor **paraqitje dhjetore** dhe i ruan saktësisht vlera si `0.1` e `0.2` (brenda kufirit dhe saktësisë së tipit).

| | `double` | `decimal` |
|---|---|---|
| Paraqitja | Pikë lëvizëse binare | Pikë lëvizëse dhjetore |
| Diapazoni | Shumë i gjerë | Më i ngushtë (rreth ±7.9 × 10²⁸) |
| Përdorimi tipik | Matje shkencore, llogaritje numerike | Çmime, shuma, llogaritje ku pritet vlerë dhjetore e lexueshme |

**Shënim:** `double` nuk është i pasaktë për çdo përdorim; thjesht nuk mund të ruajë saktësisht disa thyesa dhjetore të zakonshme. Edhe `decimal` ka kufij, pasi tejkalimi i kapacitetit shkakton `OverflowException`.

---

## Trajtimi i gabimeve

`try/catch` vendoset rreth veprimit në **Form1**, jo në klasën `Llogaritesi`. Kështu klasa e llogaritjeve mbetet e pavarur nga ndërfaqja, ndërsa forma vendos si t'ia paraqesë gabimin përdoruesit.

**Kontrolli paraprak dhe përjashtimet kanë role të ndryshme:**

| Situata | Mënyra e trajtimit | Mesazhi |
|---|---|---|
| Pjesëtim me 0 | Kontroll paraprak: `Pjesto` kontrollon nëse pjesëtuesi është zero dhe nuk kryen pjesëtimin | `Nuk pjesëtohet me 0` |
| Rrënja e numrit negativ | Kontroll paraprak para `√` | Mesazh i qartë gabimi |
| Tejkalimi i vlerës | `OverflowException` kapet në formë | Mesazh i kuptueshëm për tejkalim |

Programi **nuk mbyllet** në asnjë prej këtyre rasteve dhe përdoruesi merr një shpjegim të qartë.

![Pjesëtimi me zero](pjestimi_me_zero.png)

*Fig. 1.2 – Pjesëtimi me zero*

![Disa veprime](veprime.png)

*Fig. 1.3 – Disa veprime të njëpasnjëshme*

---

## Shfaqja sipas kulturës 

Ndarësi dhjetor merret nga:

```csharp
CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator
```

Prandaj kalkulatori ndjek **cilësimet rajonale** të kompjuterit: presje (`,`) në disa kultura, pikë (`.`) në të tjera. Tasti i presjes dhjetore e shfaq këtë ndarës dhe numrat kthehen në tekst me të njëjtën kulturë.

---

## Përfundim

Laboratori tregon se një kalkulator i thjeshtë mund të ndërtohet me strukturë të pastër: ndërfaqja në `Form1`, logjika në `Llogaritesi` dhe të dhënat e historikut në `Historia`. Përdorimi i `decimal` garanton rezultate të sakta si `0.1 + 0.2 = 0.3`, ndërsa trajtimi i kujdesshëm i gabimeve e mban programin të qëndrueshëm.
