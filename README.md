# UsedCarsApi

`UsedCarsApi` is the server for the planned Android project
`A5_13_UsedCarsRetrofit`. It transfers Person, Car and TDrive data as JSON and
uploads image files in separate multipart requests.

## Domain model

- `Person` is an aggregate root and may own one server-managed image.
- `Person 1:n Car` models the seller and the offered vehicles.
- `Person 1:n TDrive` and `Car 1:n TDrive` resolve the many-to-many relationship
  between people and cars.
- `Car 1:n CarImage` preserves an ordered list of vehicle images.
- `EmailVo` and `PhoneVo` reuse the familiar Building Blocks.
- All internal timestamps use `DateTime` with `DateTimeKind.Utc`.

SQLite stores domain data and image URLs. Image bytes are stored separately in
the local file system.

## HTTP API

Base path:

```text
/usedcarsapi/v1
```

| Resource | JSON CRUD | Image operations |
|---|---|---|
| People | `/people` | `POST/DELETE /people/{id}/image` |
| Cars | `/cars` | `POST /cars/{id}/images`, `DELETE /cars/{id}/images/{fileName}` |
| Test drives | `/tdrives` | – |
| Image bytes | – | `GET /images/{fileName}` |

Relationship queries:

| Endpoint | Relationship |
|---|---|
| `GET /people/{id}/cars` | Cars offered by one Person |
| `GET /people/{id}/test-drive-cars` | Cars connected through TDrive |

`imageUrl` and `imageUrls` in JSON requests are ignored. The server changes
them only after successful image operations.

## UTC contract

`TDriveDto.start` is an ISO-8601 UTC timestamp:

```json
{
  "id": "50df1fbc-c915-4ce4-8d3e-168fe3013e03",
  "personId": "06000000-0000-0000-0000-000000000000",
  "carId": "00000000-0100-0000-0000-000000000000",
  "start": "2026-10-20T12:00:00Z",
  "isCompleted": false
}
```

The domain rejects values without `DateTimeKind.Utc`. The EF Core converter
restores the UTC kind after SQLite reads a value.

## Deletion rules

- A Person with offered Cars or TDrives cannot be deleted.
- A Car with TDrives cannot be deleted.
- Deleting an unreferenced Person or Car also removes its managed image files.
- Deleting a TDrive removes only the relationship entity.

## Run and test

```bash
dotnet restore
dotnet test UsedCarsApi.sln
dotnet run --project UsedCarsApi/UsedCarsApi.csproj
```

Swagger is available at:

```text
http://localhost:5082/swagger
```

For an Android emulator that also uses `localhost`:

```bash
adb reverse tcp:5082 tcp:5082
```
