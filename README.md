# AnyDesk Ayar Sıfırlama

Windows’ta geçerli kullanıcının `%APPDATA%\AnyDesk` klasörünü onayla Geri Dönüşüm Kutusu’na taşıyan küçük bir masaüstü aracı.

1. AnyDesk’i kapat.
2. `AnyDeskReset.exe` dosyasını aç.
3. Ekrandaki klasör yolunu kontrol et ve taşıma işlemini onayla.

Yerel ayarlar, bağlantı geçmişi ve AnyDesk kimliği etkilenebilir. Klasör taşındıktan sonra gerekirse Windows Geri Dönüşüm Kutusu’ndan geri yüklenebilir. Oturum süresi ve kullanım sınıflandırması AnyDesk tarafından belirlenir.

AnyDesk ile bağlantısı olmayan bağımsız bir yardımcı araçtır.

## Derleme

Windows PowerShell’de proje klasöründen çalıştır.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Derleme Windows’taki .NET Framework 4.x C# derleyicisini kullanır ve proje klasörüne `AnyDeskReset.exe` üretir.
