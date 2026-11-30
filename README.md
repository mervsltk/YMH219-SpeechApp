# YMH219-SpeechApp — Speech-to-Text / Text-to-Speech

Yazılan metni sesli okuyan ve mikrofondan alınan konuşmayı metne çeviren Windows Forms uygulaması.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 8
- Windows Forms
- NuGet: `System.Speech` 8.0.0 (SpeechSynthesizer, SpeechRecognitionEngine)

## Kurulum ve Çalıştırma
1. `SpeechApp.csproj` dosyasını Visual Studio 2022 ile açın (paketler otomatik yüklenir).
2. Konuşma tanıma için Windows'ta bir konuşma dili ve çalışan mikrofon gerekir.
3. F5 ile çalıştırın.

## Temel Özellikler
- Metin okutma: Başlat, Duraklat/Devam, Durdur, Temizle
- Ses seçimi ve hız ayarı
- Mikrofondan konuşmayı metne aktarma (DictationGrammar)
- Sonuçlar zaman damgası ve güven skoruyla listelenir
- Çıktıyı .txt dosyasına kaydetme
- Mikrofon/servis yoksa anlaşılır hata mesajı
- Alt durum çubuğunda aktif işlem gösterilir

## Ekran Görüntüleri

<!-- Uygulamayı çalıştırılıp ekran görüntüleri docs/ klasörüne koyuldu -->
![Ekran görüntüsü 1](docs/ekran1.png)
![Ekran görüntüsü 2](docs/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Tanıma kalitesi Windows konuşma dili ve mikrofona bağlıdır
- Türkçe tanıma için Windows'a Türkçe konuşma paketi kurulmalıdır

## Öğrenci

**Ad Soyad:** MERVEGÜL SALTIK
**Öğrenci No:** 260541314
