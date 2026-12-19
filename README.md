# ENM301 / YZM205 — Disiplinler Arası Optimizasyon Projesi (Simplex Yöntemi)

Doğrusal programlama maksimizasyon problemlerini standart Simplex algoritması ile çözen, nesne yönelimli (OOP) C# komut satırı uygulaması ve otomatik xUnit test paketi.

## Gereksinimler
- .NET SDK 10.0 (veya uyumlu modern .NET SDK)

## Proje Yapısı
- `SimplexApp/Models/`: Veri modelleri ve kapsülleme (`LinearProgram`, `SimplexResult`, `SimplexStatus`)
- `SimplexApp/Core/`: Yalnızca Simplex çözüm mantığı (`SimplexSolver` — girdi/çıktı katmanından tamamen ayrılmıştır)
- `SimplexApp/IO/`: Dosya ve konsol okuma/yazma işlemleri (`ProblemReader`, `ResultWriter`, `CultureInfo.InvariantCulture`)
- `SimplexApp/Inputs/`: Örnek test girdi dosyaları (`.txt`)
- `SimplexApp/Outputs/`: Kaydedilmiş program çıktıları
- `SimplexApp.Tests/`: Tekrarlanabilir xUnit birim testleri (`SimplexSolverTests.cs`)

## Derleme
Çözüm kök dizininde (`SimplexProject.slnx` dosyasının bulunduğu yerde):

    dotnet build

## Çalıştırma

### 1. Dosyadan Okuyarak Çalıştırma (Önerilen)

    dotnet run --project .\SimplexApp -- .\SimplexApp\Inputs\teknoloji_sirketi.txt

### 2. Sonucu Dosyaya da Kaydederek Çalıştırma

    dotnet run --project .\SimplexApp -- .\SimplexApp\Inputs\teknoloji_sirketi.txt .\SimplexApp\Outputs\teknoloji_sirketi_out.txt

### 3. Etkileşimli Mod (Konsoldan Dosya Yolu veya Manuel Girdi)

    dotnet run --project .\SimplexApp

## Tekrarlanabilir Testleri Çalıştırma

    dotnet test

## Girdi Dosyası Formatı
- **1. satır:** `n m` (karar değişkeni sayısı `n`, kısıt sayısı `m`)
- **2. satır:** Amaç fonksiyonu katsayıları (`c1 c2 ... cn`)
- **Sonraki `m` satır:** Her kısıtın katsayıları ve sağ taraf (`<= b_i`) değeri (`a_i1 a_i2 ... a_in b_i`)
- Ondalıklı sayılarda nokta (`.`) kullanılır (`CultureInfo.InvariantCulture`).

## Test Sonuçları Özeti (Beklenen vs. Gerçekleşen)

| Test Dosyası | Senaryo | Beklenen Sonuç | Gerçekleşen Sonuç | İterasyon | Durum |
| :--- | :--- | :--- | :--- | :---: | :---: |
| `teknoloji_sirketi.txt` | Proje sorusu (5x4, kesirli optimal) | `Z* = 260.0000`, `x = (11.6667, 0, 16.6667, 0, 0)`, `s = (0, 0, 6.6667, 10)` | `Z* = 260.0000`, `x = (11.6667, 0, 16.6667, 0, 0)`, `s = (0, 0, 6.6667, 10)` | 2 | Geçti |
| `test_5x4.txt` | Minimum limit GAMS referansı (5x4) | `Z* = 1172.0000`, `x = (36, 20, 0, 36, 0)`, `s = (20, 0, 0, 0)` | `Z* = 1172.0000`, `x = (36, 20, 0, 36, 0)`, `s = (20, 0, 0, 0)` | 3 | Geçti |
| `test_unbounded.txt` | Sınırsız çözüm özel durumu | `Status = Unbounded` (çökmeden çıkış) | `Status = Unbounded` | 0 | Geçti |
| `test_tie_break.txt` | Eşit oran ve dejenere pivot (2x2) | `Z* = 26.6667`, `x = (0, 6.6667)`, `s = (3.3333, 0)` | `Z* = 26.6667`, `x = (0, 6.6667)`, `s = (3.3333, 0)` | 3 | Geçti |
