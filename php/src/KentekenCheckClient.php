<?php

declare(strict_types=1);

namespace KentekenCheck;

/**
 * PHP-client voor de 123kentekencheck.nl API.
 *
 * Gebruik:
 *   $client = new KentekenCheckClient('kc_jouw_api_key');
 *   $vehicle = $client->vehicle('93-TR-XG');
 *   echo $vehicle['general']['merk'];
 *
 * Geen dependencies; werkt op PHP 8.1+ met ext-curl en ext-json.
 */
class KentekenCheckClient
{
    public function __construct(
        private readonly string $apiKey,
        private readonly string $baseUrl = 'https://123kentekencheck.nl/api/v1',
        private readonly int $timeout = 15,
    ) {}

    /** Volledige voertuigdata. */
    public function vehicle(string $kenteken): array
    {
        return $this->get('/kenteken/'.$this->normalize($kenteken));
    }

    /** APK-status en gebrekenhistorie. */
    public function apk(string $kenteken): array
    {
        return $this->get('/kenteken/'.$this->normalize($kenteken).'/apk');
    }

    /** Terugroepacties. */
    public function recalls(string $kenteken): array
    {
        return $this->get('/kenteken/'.$this->normalize($kenteken).'/terugroepacties');
    }

    /** Waarde-indicatie en wegenbelasting. */
    public function valuation(string $kenteken): array
    {
        return $this->get('/kenteken/'.$this->normalize($kenteken).'/waarde');
    }

    private function normalize(string $kenteken): string
    {
        return strtoupper((string) preg_replace('/[^a-zA-Z0-9]/', '', $kenteken));
    }

    /** @throws KentekenCheckException */
    private function get(string $path): array
    {
        $ch = curl_init($this->baseUrl.$path);
        curl_setopt_array($ch, [
            CURLOPT_RETURNTRANSFER => true,
            CURLOPT_TIMEOUT => $this->timeout,
            CURLOPT_HTTPHEADER => [
                'X-API-Key: '.$this->apiKey,
                'Accept: application/json',
                'User-Agent: kentekencheck-php-client/1.0',
            ],
        ]);

        $body = curl_exec($ch);
        $status = (int) curl_getinfo($ch, CURLINFO_RESPONSE_CODE);
        $error = curl_error($ch);
        curl_close($ch);

        if ($body === false) {
            throw new KentekenCheckException("Verbindingsfout: {$error}", 0);
        }

        $data = json_decode($body, true);

        if ($status >= 400) {
            throw new KentekenCheckException(
                $data['message'] ?? "API-fout (HTTP {$status})",
                $status,
            );
        }

        return $data ?? [];
    }
}

class KentekenCheckException extends \RuntimeException
{
}
