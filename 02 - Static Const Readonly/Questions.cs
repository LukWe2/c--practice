// ======================================================
// Aufgabe 1 – Statische und gewöhnliche Fields
// ======================================================

// Erstelle innerhalb der Klasse zwei öffentliche Fields.
//
// name vom Typ string
// - Soll für jedes Objekt individuell sein.
// - Initialwert ist ein leerer String.
//
// playerCount vom Typ int
// - Soll zur Klasse selbst gehören.
// - Initialwert ist 0.
//
// Erstelle anschließend drei unterschiedliche Objekte.
// Weise jedem Objekt einen individuellen Namen zu.
// Verändere den gemeinsamen Spielerzähler.
//
// Gib die individuellen Namen und den gemeinsamen
// Spielerzähler aus.
//
// Probiere außerdem aus, über eine Objektreferenz auf
// das statische Field zuzugreifen und beobachte den
// Compilerfehler.

class Player
{

}


// ======================================================
// Aufgabe 2 – Statische Auto-Properties
// ======================================================

// Erstelle folgende öffentliche Auto-Properties.
//
// Username vom Typ string
// - Individuell für jedes Objekt.
// - Standardwert "Guest".
// - Öffentlich lesbar und veränderbar.
//
// Difficulty vom Typ string
// - Gemeinsamer Wert für alle Objekte.
// - Standardwert "Normal".
// - Öffentlich lesbar und veränderbar.
//
// SoundEnabled vom Typ bool
// - Gemeinsamer Wert für alle Objekte.
// - Standardwert true.
//
// Erstelle mehrere Objekte und verändere sowohl
// individuelle als auch gemeinsame Properties.
//
// Greife zusätzlich auf die statischen Properties zu,
// bevor du überhaupt ein Objekt erstellt hast.

class GameSettings
{

}


// ======================================================
// Aufgabe 3 – Static, Private Setter und Konstruktor
// ======================================================

// Erstelle folgende Properties.
//
// Name vom Typ string
// - Individuell für jedes Objekt.
// - Ausschließlich über den Konstruktor initialisierbar.
//
// UserCount vom Typ int
// - Gemeinsamer Wert für alle Objekte.
// - Öffentlich lesbar.
// - Ausschließlich innerhalb der Klasse veränderbar.
//
// Implementiere einen Konstruktor, der den Namen
// entgegennimmt und bei jeder Erstellung eines neuen
// Objekts automatisch UserCount um 1 erhöht.
//
// Erstelle anschließend fünf Objekte.
//
// Überprüfe den Wert von UserCount vor und nach
// den einzelnen Objekterstellungen.
//
// Versuche außerdem, UserCount direkt von außerhalb
// der Klasse zu verändern.

class User
{

}


// ======================================================
// Aufgabe 4 – Statische Methoden und statische Klassen
// ======================================================

// Implementiere eine vollständig statische Klasse
// namens MathHelper.
//
// Implementiere folgende öffentliche statische Methoden.
//
// Add(int a, int b)
// - Gibt die Summe zurück.
//
// Multiply(int a, int b)
// - Gibt das Produkt zurück.
//
// CalculatePercentage(double value, double total)
// - Gibt den prozentualen Anteil von value an total zurück.
// - Du darfst davon ausgehen, dass total größer als 0 ist.
//
// IsEven(int number)
// - Gibt zurück, ob die übergebene Zahl gerade ist.
//
// Rufe alle Methoden mit unterschiedlichen Argumenten auf,
// ohne ein Objekt der Klasse zu erstellen.
//
// Versuche anschließend testweise, ein Objekt dieser
// Klasse zu erstellen.

// Erstelle hier die gesamte Klassendeklaration selbst.




// ======================================================
// Aufgabe 5 – Statische Methoden und Instanzmember
// ======================================================

// Erstelle folgende Auto-Properties.
//
// Name vom Typ string
// - Individuell für jedes Objekt.
// - Nur während der Initialisierung setzbar.
//
// Health vom Typ int
// - Individuell für jedes Objekt.
// - Initialwert 100.
// - Öffentlich lesbar.
// - Ausschließlich innerhalb der Klasse veränderbar.
//
// Implementiere anschließend zwei Methoden.
//
// 1. TakeDamage(int damage)
// - Gewöhnliche Instanzmethode.
// - Reduziert den eigenen Lebenswert.
//
// 2. Heal(Character character, int amount)
// - Statische Methode.
// - Erhöht den Lebenswert des übergebenen Objekts.
//
// Beide Methoden besitzen keinen Rückgabewert.
//
// Der Lebenswert soll zwischen 0 und 100 bleiben.
//
// Erstelle zwei unterschiedliche Charaktere und verwende
// beide Methoden.
//
// Achte insbesondere darauf, wie du innerhalb der
// statischen Methode auf die Instanz-Property zugreifst.
//
// Probiere zusätzlich aus, innerhalb der statischen Methode
// ohne Objektreferenz auf Health zuzugreifen.

class Character
{

}


// ======================================================
// Aufgabe 6 – Konstanten mit const
// ======================================================

// Erstelle folgende öffentliche Konstanten.
//
// MaxPlayers vom Typ int mit dem Wert 8.
//
// MaxLevel vom Typ int mit dem Wert 100.
//
// GameName vom Typ string mit dem Wert "Training Simulator".
//
// Gravity vom Typ double mit dem Wert 9.81.
//
// DoubleMaxPlayers vom Typ int, dessen Wert sich
// aus MaxPlayers multipliziert mit 2 ergibt.
//
// Greife anschließend auf alle Konstanten zu,
// ohne ein Objekt der Klasse zu erstellen.
//
// Probiere außerdem folgende Dinge aus und kommentiere
// die ungültigen Varianten anschließend wieder aus.
//
// - Eine Konstante nachträglich verändern.
// - Eine Konstante ohne Initialwert deklarieren.
// - Eine Konstante zusätzlich mit static deklarieren.
// - Eine Konstante mit DateTime.Now.Year initialisieren.
// - Eine Konstante über einen Konstruktor initialisieren.

class GameConstants
{

}


// ======================================================
// Aufgabe 7 – Readonly Fields
// ======================================================

// Erstelle folgende öffentliche readonly Fields.
//
// Id vom Typ int
// - Wird über den Konstruktor festgelegt.
//
// Name vom Typ string
// - Wird über den Konstruktor festgelegt.
//
// CreationTime vom Typ DateTime
// - Wird direkt bei der Deklaration mit dem aktuellen
//   Zeitpunkt initialisiert.
//
// MaxSpeed vom Typ double
// - Erhält bei der Deklaration den Initialwert 120.
// - Dieser Wert soll anschließend im Konstruktor mit
//   einem übergebenen Wert überschrieben werden.
//
// Erstelle mehrere Objekte mit unterschiedlichen Werten.
//
// Probiere anschließend aus, eines der readonly Fields
// nachträglich zu verändern:
//
// - Von außerhalb der Klasse.
// - Innerhalb einer gewöhnlichen Instanzmethode.
// - Über einen Object Initializer.
//
// Kommentiere die ungültigen Varianten anschließend aus.

class Vehicle
{

}


// ======================================================
// Aufgabe 8 – Static Readonly und statischer Konstruktor
// ======================================================

// Erstelle folgende Fields.
//
// InitializationTime vom Typ DateTime
// - Gehört zur Klasse selbst.
// - Ist öffentlich lesbar.
// - Darf nach der statischen Initialisierung nicht mehr
//   neu zugewiesen werden.
// - Wird innerhalb eines statischen Konstruktors mit
//   dem aktuellen Zeitpunkt initialisiert.
//
// CreationTime vom Typ DateTime
// - Gehört zum jeweiligen Objekt.
// - Ist öffentlich lesbar.
// - Wird innerhalb des gewöhnlichen Konstruktors
//   mit dem aktuellen Zeitpunkt initialisiert.
// - Darf anschließend nicht mehr neu zugewiesen werden.
//
// MaxDuration vom Typ TimeSpan
// - Gehört zur Klasse selbst.
// - Darf nach der statischen Initialisierung nicht mehr
//   neu zugewiesen werden.
// - Wird direkt bei der Deklaration mit einer Dauer
//   von 30 Minuten initialisiert.
//
// Verwende dafür TimeSpan.FromMinutes(30).
//
// Implementiere sowohl einen statischen als auch einen
// gewöhnlichen Konstruktor.
//
// Gib innerhalb beider Konstruktoren jeweils aus,
// welcher Konstruktor gerade ausgeführt wird.
//
// Erstelle anschließend drei Objekte und beobachte,
// wie häufig die beiden Konstruktoren ausgeführt werden.
//
// Überprüfe außerdem die verschiedenen Zeitpunkte.

class Simulation
{

}


// ======================================================
// Aufgabe 9 – Readonly bei Referenztypen
// ======================================================

// Erstelle ein öffentliches readonly Field namens
// Members vom Typ List<string>.
//
// Initialisiere die Liste direkt bei der Deklaration.
//
// Implementiere folgende Instanzmethoden.
//
// AddMember(string name)
// - Fügt der Liste einen Namen hinzu.
//
// RemoveMember(string name)
// - Entfernt einen Namen aus der Liste.
//
// Erstelle zusätzlich eine berechnete Property
// namens MemberCount, welche die aktuelle Anzahl
// der Listenelemente zurückgibt.
//
// Erstelle anschließend ein Objekt und führe folgende
// Operationen durch.
//
// - Füge drei Namen über die Methode hinzu.
// - Entferne einen Namen über die Methode.
// - Füge direkt von außerhalb der Klasse über die
//   Liste einen weiteren Namen hinzu.
// - Weise dem readonly Field eine vollständig neue
//   Liste zu.
//
// Beobachte, welche Operationen erlaubt sind und
// kommentiere ungültige Anweisungen wieder aus.
//
// Ergänze anschließend eine zweite Liste namens
// Administrators als Read-only Auto-Property
// und wiederhole die entsprechenden Zugriffsversuche.

class Team
{

}


// ======================================================
// Aufgabe 10 – Kombination aller Konzepte
// ======================================================

// Implementiere eine Klasse TrainingSession.
//
// Die Klasse soll folgende Fields und Properties besitzen.
//
//
// MaxAllowedErrors
// - Typ int.
// - Wert 3.
// - Zur Compile-Zeit bekannt.
// - Für alle Trainings identisch.
// - Unveränderlich.
//
//
// InitializationTime
// - Typ DateTime.
// - Gemeinsamer Wert für die gesamte Klasse.
// - Wird einmalig zur Laufzeit innerhalb des
//   statischen Konstruktors initialisiert.
// - Anschließend nicht mehr veränderbar.
//
//
// SessionCount
// - Typ int.
// - Gemeinsamer Zähler aller bisher erstellten Trainings.
// - Öffentlich lesbar.
// - Nur innerhalb der Klasse veränderbar.
//
//
// ActiveSessionCount
// - Typ int.
// - Gemeinsamer Zähler aller aktuell aktiven Trainings.
// - Öffentlich lesbar.
// - Nur innerhalb der Klasse veränderbar.
//
//
// _sessionId
// - Privates readonly Field vom Typ int.
// - Individuell für jedes Objekt.
// - Wird im Konstruktor anhand von SessionCount vergeben.
// - Das erste Training erhält die ID 1.
//
//
// SessionId
// - Öffentliche Property.
// - Ermöglicht ausschließlich den lesenden Zugriff
//   auf _sessionId.
// - Verwende einen Expression-bodied Getter.
//
//
// Name
// - Typ string.
// - Individuell für jedes Training.
// - Muss bei der Objektinitialisierung angegeben werden.
// - Darf anschließend nicht mehr verändert werden.
//
//
// ErrorCount
// - Typ int.
// - Individuell für jedes Training.
// - Initialwert 0.
// - Nur innerhalb der Klasse veränderbar.
//
//
// IsActive
// - Typ bool.
// - Individuell für jedes Training.
// - Initialwert true.
// - Nur innerhalb der Klasse veränderbar.
//
//
// HasFailed
// - Berechnete Property vom Typ bool.
// - Gibt true zurück, wenn ErrorCount größer als
//   MaxAllowedErrors ist.
//
//
// Implementiere folgende Konstruktoren und Methoden.
//
//
// 1. Statischer Konstruktor
//
// - Initialisiert InitializationTime.
//
//
// 2. Gewöhnlicher Konstruktor
//
// - Erhöht SessionCount.
// - Erhöht ActiveSessionCount.
// - Vergibt die individuelle SessionId.
//
//
// 3. RegisterError()
//
// - Gewöhnliche Instanzmethode.
// - Erhöht ErrorCount um 1.
// - Fehler dürfen nur bei aktiven Trainings
//   registriert werden.
//
//
// 4. FinishTraining()
//
// - Gewöhnliche Instanzmethode.
// - Setzt IsActive auf false.
// - Reduziert ActiveSessionCount um 1.
// - Darf bei mehrfachem Aufruf den Zähler
//   nicht mehrfach reduzieren.
//
//
// 5. ResetErrors(TrainingSession session)
//
// - Statische Methode.
// - Setzt ErrorCount des übergebenen Trainings auf 0.
// - Darf nur aktive Trainings zurücksetzen.
//
//
// 6. IsValidErrorCount(int errors)
//
// - Statische Methode.
// - Gibt true zurück, wenn die übergebene Fehleranzahl
//   zwischen 0 und MaxAllowedErrors liegt.
//
//
// Erstelle anschließend mindestens drei unterschiedliche
// Trainings und überprüfe selbstständig das Verhalten
// aller implementierten Bestandteile.
//
// Achte besonders auf die Unterscheidung zwischen
// individuellen und gemeinsamen Werten sowie die
// Reihenfolge der Initialisierungen.

class TrainingSession
{

}