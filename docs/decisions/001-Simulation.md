# 001 · Simulation

Der C#-Kern besitzt den Weltzustand. Unity übergibt Befehle und liest Zustände für Anzeige und Animation. Kamera und Auswahl bleiben lokal. Feste Ticks, stabile IDs und gespeicherter Zufallszustand machen Abläufe prüfbar. Die Tickrate bleibt offen.

Vor Ausführung werden Besitzer, Zustand, Kosten und Platz geprüft. Zwei Aufträge für denselben letzten Rohstoff dürfen zusammen höchstens eine Reservierung erhalten. Abbruch vor Abholung gibt die Reservierung frei. Nach Abholung bleibt die Ware bis zur Rückgabe oder Umlieferung im Transportbestand.

Nachweis ab M1 durch Bilanztests und wiederholte Befehlsfolgen mit gleichem Startzustand bei verschiedenen Bildraten. Plattformübergreifende Gleichheit ist offen.
