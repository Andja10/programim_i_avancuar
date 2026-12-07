# Lab 3 — Krahasimi i VB.NET dhe C#

## Përshkrimi
Dy aplikacione Windows Forms demonstrojnë të njëjtën logjikë lëvizjeje me etiketën `FTI`. Butonat e lëvizin etiketën djathtas dhe poshtë, zgjedhja rastësore ndryshon drejtimin dhe ngjyrën, shigjetat e tastierës e lëvizin etiketën sipas hapit të `NumericUpDown`, ndërsa Rivendos e kthen në qendër. Koordinatat shfaqen në etiketën e statusit.

## Hapat për ekzekutim
1. Hap projektin `Lab03_VB` në Visual Studio dhe shtyp **F5**.
2. Provo butonat X/Y, butonin rastësor, tastet me shigjeta dhe Rivendos.
3. Ndrysho hapin nga `NumericUpDown` dhe provo përsëri tastierën.
4. Përsëriti hapat me projektin `Lab03_CS`.

## Pamje ekrani
![Lab 3 - VB.NET](screenshots\lab03_VB.png)



## Çfarë nuk funksionon / kufizime
Sipas korrigjimit të bërë, tastiera lëviz etiketën. Animacioni me Timer nuk është përfshirë, sepse është bonus. Nuk ka gabime të tjera të raportuara.

## Krahasimi i sintaksës

| Veprimi | VB.NET | C# |
|---|---|---|
| Deklarimi i variablës | `Dim hapi As Integer = 20` | `int hapi = 20;` |
| Lidhja e ngjarjes | `Handles btnX.Click` | `btnX.Click += btnX_Click;` |
| Kushti | `If ... Then ... End If` | `if (...) { ... }` |
| Zgjedhja mes rasteve | `Select Case` | `switch` |
| Operatorët logjikë me short-circuit | `AndAlso`, `OrElse` | `&&`, `||` |
| Pjesëtimi i plotë | `a \ b` | `a / b`, kur të dy operandët janë `int` |
| Objekti aktual | `Me` | `this` |
| Trajtimi i gabimeve | `Try ... Catch ... End Try` | `try ... catch` |
| Mbyllja e metodës | `End Sub` ose `End Function` | `}` |
