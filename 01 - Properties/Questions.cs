// ======================================================
// Aufgabe 1 – Auto-Properties
// ======================================================

// Erstelle innerhalb der Klasse zwei öffentliche
// Auto-Properties.
//
// Name vom Typ string
// Age vom Typ int
//
// Beide Properties sollen öffentlich lesbar
// und beschreibbar sein.

class Person
{

}


// ======================================================
// Aufgabe 2 – Auto-Properties mit Standardwerten
// ======================================================

// Erstelle folgende öffentliche Auto-Properties
// und initialisiere sie direkt bei der Deklaration.
//
// Username vom Typ string mit dem Wert "Guest"
// Level vom Typ int mit dem Wert 1
// IsActive vom Typ bool mit dem Wert true

class Player
{

}


// ======================================================
// Aufgabe 3 – Private Setter
// ======================================================

// Erstelle eine öffentliche Property Score vom Typ int.
//
// Der Wert soll von außen gelesen, aber nur innerhalb
// der Klasse verändert werden können.
//
// Erstelle zusätzlich eine öffentliche Methode
// AddPoints(int points), die den Score erhöht.

class ScoreManager
{

}


// ======================================================
// Aufgabe 4 – Read-only Properties
// ======================================================

// Erstelle zwei öffentliche Read-only Properties.
//
// ProductId vom Typ int
// ProductName vom Typ string
//
// Beide Properties sollen über einen Konstruktor
// initialisiert werden.
//
// Verwende keinen Setter.

class Product
{

}


// ======================================================
// Aufgabe 5 – Init-Only Properties
// ======================================================

// Erstelle folgende öffentliche Properties.
//
// Brand vom Typ string
// Model vom Typ string
// Year vom Typ int
//
// Alle drei Properties sollen über einen Object
// Initializer gesetzt werden können.
//
// Nach der Initialisierung sollen sie nicht mehr
// verändert werden können.
//
// Erstelle keinen eigenen Konstruktor.

class Car
{

}


// ======================================================
// Aufgabe 6 – Backing Field
// ======================================================

// Erstelle ein privates Field namens _temperature
// vom Typ double.
//
// Erstelle anschließend eine öffentliche Property
// namens Temperature.
//
// Implementiere den Getter und Setter vollständig
// selbst und verwende dafür das Backing Field.
//
// Verwende keine Auto-Property.

class Thermometer
{

}


// ======================================================
// Aufgabe 7 – Setter mit Validierung
// ======================================================

// Erstelle ein privates Backing Field und eine
// öffentliche Property namens Volume vom Typ int.
//
// Der Wert darf ausschließlich zwischen 0 und 100
// liegen.
//
// Bei einer Zuweisung unter 0 soll der Wert auf 0
// gesetzt werden.
//
// Bei einer Zuweisung über 100 soll der Wert auf 100
// gesetzt werden.
//
// Implementiere die Validierung innerhalb des Setters.

class AudioManager
{

}


// ======================================================
// Aufgabe 8 – Computed Properties
// ======================================================

// Erstelle zwei öffentliche Auto-Properties.
//
// Width vom Typ double
// Height vom Typ double
//
// Erstelle anschließend zwei berechnete Properties.
//
// Area       -> Flächeninhalt
// Perimeter  -> Umfang
//
// Verwende für beide berechneten Properties einen
// ausführlichen Getter mit return.
//
// Die berechneten Properties dürfen keine eigenen
// Backing Fields besitzen.

class Rectangle
{

}


// ======================================================
// Aufgabe 9 – Expression-bodied Properties
// ======================================================

// Erstelle folgende öffentliche Auto-Properties.
//
// FirstName vom Typ string
// LastName vom Typ string
// Age vom Typ int
//
// Erstelle anschließend folgende berechnete Properties.
//
// FullName -> Vorname und Nachname mit Leerzeichen
// IsAdult  -> true, wenn das Alter mindestens 18 ist
//
// Verwende für beide berechneten Properties die
// Kurzschreibweise mit dem => Operator.

class User
{

}


// ======================================================
// Aufgabe 10 – Kombination aller Schreibweisen
// ======================================================

// Erstelle folgende Properties.
//
// Name
// - Typ string
// - Darf nur während der Objektinitialisierung
//   gesetzt werden.
//
// MaxHealth
// - Typ int
// - Wird über den Konstruktor festgelegt.
// - Besitzt ausschließlich einen Getter.
// - Du darfst einen positiven Wert voraussetzen.
//
// Health
// - Typ int
// - Besitzt ein privates Backing Field.
// - Besitzt einen öffentlichen Getter.
// - Besitzt einen privaten Setter.
// - Der Setter begrenzt den Wert auf den Bereich
//   zwischen 0 und MaxHealth.
// - Startet mit dem Wert von MaxHealth.
//
// IsAlive
// - Berechnete Property vom Typ bool.
// - true, solange Health größer als 0 ist.
//
// HealthPercentage
// - Berechnete Property vom Typ double.
// - Gibt den aktuellen Lebenswert in Prozent zurück.
//
// Implementiere zusätzlich die Methoden
//
// TakeDamage(int damage)
// Heal(int amount)
//
// Beide Methoden sollen die Property Health verwenden.
// Du darfst positive Argumente voraussetzen.

class Character
{

}