# AGENTS.md – UsedCarsApi

## Zweck
UsedCarsApi ist der Server für zwei Clients: das Android-Lehrprojekt
A5_13_UsedCarsRetrofit und den Webclient UsedCarsClient.

## Maßstab
- Die einfachste technisch korrekte Lösung hat Vorrang.
- Zusätzliche Absicherungen nur gegen Datenverlust, falsch
  gespeicherte Daten oder Abstürze.

## Architektur
- Schichten: _1_Web, _2_BuildingBlocks, _3_Core, _4_Infrastructure.
- HTTP-Typen bleiben in _1_Web.
- EF Core und Dateizugriffe bleiben in _4_Infrastructure.
- Erwartbare Fehler laufen über Result und DomainError.
- Regeln, die mehrere Datensätze betreffen, prüft der Server in einem Use Case.

## Bilder
- Erst POST /images, dann die URL mit der Person oder dem Auto speichern.
- ImageReference prüft die URLs von Person und Auto.
- Die Datenbank enthält nur den relativen Bildpfad.
- Antworten enthalten die absolute URL zur aktuellen Anfrage.
- PUT ersetzt vollständig. Ein fehlendes imageUrl bedeutet null, ein
  fehlendes imageUrls eine leere Liste.
- Nicht referenzierte Bilddateien dürfen liegen bleiben.

## Probefahrten
- Der Beginn einer geplanten Probefahrt liegt in der Zukunft, also später
  als IClock.UtcNow. Beim Ändern gilt das nur, wenn sich der Beginn ändert.
  Abgeschlossene Probefahrten dürfen in der Vergangenheit liegen. Ein
  Verstoß liefert 400 mit code tdrive.start_in_past.
- Zwischen den Startzeiten zweier Probefahrten desselben Autos liegen
  mehr als 30 Minuten.
- Beide Regeln stehen in TDriveUseCases. Die Regel zur Zukunft kommt zuerst.
- Ein belegtes Auto liefert 409 mit code tdrive.car_booked und freeFrom.

## UsedCarsClient
- Blazor-Web-App in derselben Solution. Sie verwendet nur die HTTP-API.
- Interactive Server für die ganze App, gesetzt einmal in App.razor.
  Prerendering ist aus, damit jede Seite ihre Daten nur einmal lädt.
  Seiten haben kein eigenes @rendermode.
- Nur HTTP: Client auf http://localhost:5092, API auf
  http://localhost:5082. Bilder kommen per HTTP von der API.
- Keine Anmeldung, keine Rollen, keine Feature-Flags, kein Token.
  ILogger genügt. Keine zusätzlichen NuGet-Pakete.
- Eigene DTOs, kein Verweis auf das Projekt UsedCarsApi.
- BaseApiClient.SendAsync liefert immer ein Result. Exceptions erreichen
  die Seiten nicht. Status 0 bedeutet: keine Antwort vom Server.
- Jede Liste braucht genau eine Anfrage. Die Reihenfolge kommt vom Server.
- Die Regeln für Probefahrten (Beginn in der Zukunft, 30 Minuten) prüft nur
  der Server.
- Eine neue Probefahrt ist mit der nächsten vollen Stunde vorbelegt.
- Zeiten: UTC in der API, Ortszeit in der Oberfläche. Core/LocalTime
  rechnet um und erkennt die fehlende Stunde mit IsInvalidTime.
- Bilder: InputFile, sofort nach der Auswahl POST /images, dann nur die
  URL im Formular. Zu viele Dateien: GetMultipleFiles(FileCount), dann
  Take(MaxCount) und ein Hinweis. Size vor OpenReadStream prüfen,
  maxAllowedSize 20 MiB. Während des Uploads InputFile sperren,
  nicht entfernen. Bei "Abbrechen" bleibt das Bild auf dem Server.
- Beispieldaten: Button auf der Startseite, nur bei GET /people/count = 0.
  Die Bilder liegen in Seed/Images, nicht in wwwroot. Die Probefahrten
  liegen relativ zum Tag des Anlegens, in Ortszeit.
- Alle EditForm mit novalidate, damit nur die deutschen Meldungen
  erscheinen.

## Sprache
- Kommentare im Code: kurzes, einfaches Englisch. Sie erklären das Warum.
- Block "Lernziele und Didaktik" am Dateiende: einfaches Deutsch.
- XML-Kommentare nur in Controllern und HTTP-DTOs, weil Swagger sie
  anzeigt. Sie beschreiben den Vertrag aus Sicht des Clients.
- Jeder Endpunkt dokumentiert Parameter, Statuscodes und Fehlercodes.
- Medientypen stehen als MediaTypeNames in Consumes und
  ProducesResponseType. Kein allgemeines Produces verwenden, weil
  Fehler application/problem+json bleiben sollen.

## Arbeitsweise
- Keine Commits, Tags, Pushes oder Merges ohne ausdrückliche Freigabe.
- UsedCarsApi.db und App_Data/ nicht ändern oder löschen.
- Vor der Übergabe: dotnet build und dotnet test.
