# 123kentekencheck.nl API-clients

Officiële client-libraries voor de [123kentekencheck.nl](https://123kentekencheck.nl) kentekendata-API:
Nederlandse voertuigdata (RDW), APK-historie, terugroepacties en waarde-indicatie per kenteken.

- **Documentatie**: https://123kentekencheck.nl/api/docs (interactieve Swagger UI)
- **API-key aanvragen** (gratis, fair use): https://123kentekencheck.nl/api/aanmelden

## Endpoints

| Endpoint | Beschrijving |
|---|---|
| `GET /api/v1/kenteken/{kenteken}` | Volledige voertuigdata |
| `GET /api/v1/kenteken/{kenteken}/apk` | APK-status + gebrekenhistorie |
| `GET /api/v1/kenteken/{kenteken}/terugroepacties` | Terugroepacties |
| `GET /api/v1/kenteken/{kenteken}/waarde` | Waarde-indicatie + wegenbelasting |

Authenticatie via de `X-API-Key`-header. Fair use: 500 requests/dag, 60/minuut.

## PHP

```bash
composer require kentekencheck/api-client
```

```php
use KentekenCheck\KentekenCheckClient;

$client = new KentekenCheckClient('kc_jouw_api_key');

$vehicle = $client->vehicle('93-TR-XG');
echo $vehicle['general']['merk'];          // OPEL
echo $vehicle['mileage_judgement'];        // Logisch

$apk = $client->apk('93TRXG');
echo $apk['expiry_date'];                  // 2027-05-08
```

## .NET

```bash
dotnet add package KentekenCheck.ApiClient
```

```csharp
using KentekenCheck;

var client = new KentekenCheckClient("kc_jouw_api_key");

var vehicle = await client.VehicleAsync("93-TR-XG");
Console.WriteLine(vehicle.GetProperty("general").GetProperty("merk")); // OPEL

var apk = await client.ApkAsync("93TRXG");
Console.WriteLine(apk.GetProperty("expiry_date")); // 2027-05-08
```

## Foutafhandeling

Beide clients gooien een `KentekenCheckException` bij API-fouten, met de HTTP-status:

- `401` — ongeldige API-key
- `404` — kenteken niet gevonden
- `422` — geen geldig Nederlands kenteken
- `429` — rate limit of dagquotum bereikt

## Licentie

MIT — zie [LICENSE](LICENSE).
