# UsedCarsApi

UsedCarsApi is the server for two clients: the Android teaching project
`A5_13_UsedCarsRetrofit` and the web client `UsedCarsClient`. It stores
people, cars and test drives as JSON. Upload an image first, then include its
URL in the JSON of the person or car.

## Domain model

- `Person 1:n Car` models the seller and the offered cars.
- `Person 1:n TDrive` and `Car 1:n TDrive` resolve the many-to-many
  relationship between people and cars.
- A person has at most one image, a car an ordered list of images
  (`CarImage` with `Position`).
- `EmailVo` and `PhoneVo` reuse the familiar Building Blocks.
- All internal timestamps use `DateTime` with `DateTimeKind.Utc`.

SQLite stores the data and the relative image paths. Image bytes are stored
separately in the local file system.

## HTTP API

All routes are relative to `/usedcarsapi/v1`.

| Method | Route | Request | Success |
|---|---|---|---|
| POST | `/images` | `multipart/form-data`, field named `file` | `201` with `{"imageUrl":"<absolute URL>"}` and the same URL in `Location` |
| GET | `/images/{fileName}` | | `200` with the image bytes |
| GET | `/people`, `/people/count`, `/people/{id}` | | `200` |
| GET | `/people/{id}/cars` | | `200` with the cars offered by the person |
| GET | `/people/{id}/test-drive-cars` | | `200` with the cars the person has test drives with |
| POST | `/people` | JSON with optional `imageUrl` | `201` with the created person |
| PUT | `/people/{id}` | JSON with optional `imageUrl` | `200` with the updated person |
| DELETE | `/people/{id}` | | `204`, with the image file retained |
| GET | `/cars`, `/cars/count`, `/cars/{id}` | | `200` |
| GET | `/cars/list-items` | | `200` with list rows including the seller name |
| POST | `/cars` | JSON with optional `imageUrls` | `201` with the created car |
| PUT | `/cars/{id}` | JSON with optional `imageUrls` | `200` with the updated car |
| DELETE | `/cars/{id}` | | `204`, with the image files retained |
| GET | `/tdrives`, `/tdrives/count`, `/tdrives/{id}` | | `200` |
| GET | `/tdrives/list-items` | | `200` with list rows including driver and car names |
| POST | `/tdrives` | JSON | `201` with the created test drive |
| PUT | `/tdrives/{id}` | JSON | `200` with the updated test drive |
| DELETE | `/tdrives/{id}` | | `204` |

### List rows

The clients show lists that combine several tables. The server joins the
tables in one SQL statement per list, so a client sends no further requests.

| Endpoint | Fields of a row | Sort order |
|---|---|---|
| `GET /cars/list-items` | `id`, `displayName`, `primaryImageUrl?`, `price?`, `sellerFullName?` | manufacturer, model |
| `GET /tdrives/list-items` | `id`, `driverFullName`, `carDisplayName`, `start`, `isCompleted` | open first, then start |

`displayName` is manufacturer and model, a full name is first and last name.
`primaryImageUrl` is the image with the lowest position as an absolute URL for
the current request, or `null` if the car has no image. `start` is UTC with
`Z`. `GET /cars` and `GET /tdrives` remain unchanged.

### Images

The upload accepts JPEG, PNG and WebP files up to 20 MiB. It checks the file
extension, MIME type and signature. Empty, oversized or unsupported files
return `400`. If an upload fails, skip the request for the person or car.

POST and PUT accept an absolute HTTP or HTTPS URL whose path identifies an
existing API image with a UUID-based file name. The server checks the path
independently of the host. SQLite stores the relative path, for example
`/usedcarsapi/v1/images/4baf….jpg`. Every response that contains people or
cars uses the scheme and host of the current request to build absolute URLs.
This includes `/people/{id}/cars` and `/people/{id}/test-drive-cars`.

PUT replaces all data, including the image references.

| Value | Person `imageUrl` | Car `imageUrls` |
|---|---|---|
| own existing image URL | stored | stored in the order of the list |
| `null` or missing field | no image | no images |
| empty list | – | no images |
| invalid reference | `400` `person.image_url_invalid`, unchanged | `400` `car.image_url_invalid`, unchanged, even if only one URL is invalid |

The Android client omits `null` values (`explicitNulls = false`). The web
client sends them as `null`. The server treats both the same. Image files
are retained when references change and when people or cars are deleted.

### Test drives

The start of a planned test drive must be **in the future**, that is later
than the current time of the server.

| Request | Rule |
|---|---|
| POST, planned | `start` must be in the future |
| PUT, planned | `start` must be in the future only if it changes |
| POST or PUT, completed | `start` may lie in the past |

A past test drive can therefore still be completed or given to another
person. A violation returns `400` with the code `tdrive.start_in_past`. This
rule is checked before the 30-minute rule.

The start times of two test drives of the same car lie **more than
30 minutes** apart. This rule applies to POST and PUT. When a test drive is
changed, it does not count itself. Completed test drives count as well.
Other cars do not matter, even for the same person.

| Booked | New start | Result |
|---|---|---|
| 15:00 | 14:29 | allowed |
| 15:00 | 14:30 to 15:30 | rejected, free from 15:31 |
| 15:00 | 15:31 | allowed |
| 15:00 and 15:31 | 15:10 | rejected, free from 16:02 |

A rejection returns `409` with the next free start time in UTC:

```json
{
  "status": 409,
  "title": "Conflict",
  "detail": "The car is already booked at this time.",
  "code": "tdrive.car_booked",
  "freeFrom": "2030-10-20T15:31:00Z"
}
```

Two simultaneous requests can both pass the check before either is saved.
The unique index on `(CarId, Start)` then prevents only equal start times.
This is accepted for the teaching project.

`TDriveDto.start` is an ISO-8601 UTC timestamp with `Z`, for example
`2030-10-20T15:00:00Z`. Values without `DateTimeKind.Utc` return `400`.

### Errors

Errors are returned as `ProblemDetails` with the media type
`application/problem+json`. The additional property `code` identifies the
error.

| Status | `code` | Meaning |
|---|---|---|
| 400 | `person.*`, `common.email_invalid`, `common.phone_invalid` | Invalid person data |
| 400 | `person.image_url_invalid`, `car.image_url_invalid` | No valid reference to an existing image |
| 400 | `car.*`, `tdrive.*` | Invalid car or test drive data |
| 400 | `tdrive.start_in_past` | A planned test drive does not start in the future |
| 400 | `image.required`, `image.too_large`, `image.type_unsupported` | Invalid upload |
| 404 | `person.not_found`, `car.not_found`, `tdrive.not_found`, `image.not_found` | Resource does not exist |
| 409 | `person.id_exists`, `car.id_exists`, `tdrive.id_exists` | UUID is already in use |
| 409 | `person.has_relations`, `car.has_test_drives` | Delete is blocked by relationships |
| 409 | `tdrive.car_booked` | The car is booked; see `freeFrom` |
| 500 | `image.storage_failed` | Image file could not be written or read |

## Run and test

Start the API with its configured database and image directory.

```bash
dotnet run --project UsedCarsApi/UsedCarsApi.csproj
```

For manual requests with temporary data, start an isolated instance.

```bash
usedcarsapi_data=$(mktemp -d)
ConnectionStrings__UsedCarsDb="Data Source=$usedcarsapi_data/UsedCarsApi.db" \
ImageStorage__Directory="$usedcarsapi_data/images" \
dotnet run --project UsedCarsApi/UsedCarsApi.csproj
```

Open Swagger at `http://localhost:5082/swagger`. An Android emulator using
the same localhost port can reach the server with `adb reverse tcp:5082 tcp:5082`.

[Images.http](UsedCarsApi/_5_ApiTest/Images.http) uploads the included
`test-image.png` and creates a person and a car with the returned URLs.
[People.http](UsedCarsApi/_5_ApiTest/People.http) and
[Cars.http](UsedCarsApi/_5_ApiTest/Cars.http) show how to keep, reorder,
replace or remove references.
[TDrives.http](UsedCarsApi/_5_ApiTest/TDrives.http) contains a `409` and a
`400` example.

```bash
dotnet build UsedCarsApi.sln
dotnet test UsedCarsApi.sln
```

The end-to-end tests use temporary SQLite databases and image directories.

## Web client

`UsedCarsClient` is a Blazor web app in the same solution. It shows, creates,
changes and deletes people, cars and test drives. It uses only the HTTP API
and never the database.

### Start

Start the API and the client in two terminals.

```bash
dotnet run --project UsedCarsApi --launch-profile http
dotnet run --project UsedCarsClient
```

| Program | Address |
|---|---|
| API | `http://localhost:5082/usedcarsapi/v1` |
| Web client | `http://localhost:5092` |

The client reads the API address from `UsedCarsApi:BaseUrl` in
`UsedCarsClient/appsettings.json`. Both use plain HTTP, because the pages
load images directly from the API and a browser can block HTTP images on an
HTTPS page.

The whole app uses interactive server rendering without prerendering. The C#
code runs on the server, so each page loads its data once.

### Pages

| Address | Content |
|---|---|
| `/` | links to the three lists, and on an empty server the button "Beispieldaten anlegen" |
| `/people`, `/cars`, `/tdrives` | list with "Neu", "Ändern" and "Löschen" |
| `/people/create`, `/people/{id}` | one form to create or change a person, with the cars offered |
| `/cars/create`, `/cars/{id}` | one form to create or change a car |
| `/tdrives/create`, `/tdrives/{id}` | one form to create or change a test drive |

Each list needs exactly one request: `GET /people`, `GET /cars/list-items` or
`GET /tdrives/list-items`. The client keeps the order of the server. Unknown
addresses show the page "Seite nicht gefunden" with the menu and status `404`.

The forms check the input with DataAnnotations. The server checks again and
alone decides about the two rules for test drives: a start in the future and
the gap of 30 minutes. Its `code` selects a German message, for example for `tdrive.car_booked` with the local time from
`freeFrom`. Times are UTC in the API and local time in the forms. A new test
drive is prefilled with the next full hour.

The sample data contain 26 people, 7 cars and 3 test drives. The client
uploads each image from `UsedCarsClient/Seed/Images` once and then creates
the data through the API. The first error stops the run without rollback.
The test drives are relative to the current day in local time: two planned
ones tomorrow and the day after, a completed one yesterday.

### Photo upload

```text
choose file → POST /images → URL in the form → preview → save
```

The form uploads a file immediately after it was chosen, because the file
stays in the browser and the server can only read it while the selection
exists. The form then only keeps the URL. A person has one photo, a car 1 to
8 images, and the first image is the main image.

- Accepted files: `.jpg`, `.jpeg`, `.png`, `.webp` up to 20 MiB.
- The client checks the number of files and the size before it reads a file.
- Files are sent one after another as a stream in the field `file`.
- After an error, the images already uploaded stay in the form.
- If the form is cancelled, the uploaded image stays on the server.

### Tests

`UsedCarsClientTest` replaces the server with a small `HttpMessageHandler`.
It covers the API clients, the form models, the time conversion and the
sample data.

## Database from an older version

Older databases contain absolute image URLs and the old index. Stop the
server and delete `UsedCarsApi/UsedCarsApi.db` and the content of
`UsedCarsApi/App_Data/images`. The next start creates an empty database.
