# Finora

## Windows'ta açma

BilgisayardaAc.cmd dosyasına çift tıklayın. Komut penceresini uygulama açıkken kapatmayın. Windows PowerShell, WPF ve Node.js 24 kullanılır. Telefon, tarayıcı ve internet gerekmez. Dosyaları proje klasöründe bir arada tutun.

Altı sekmede gelir, gider, transfer, aylık rapor, cüzdan, bütçe, birikim, abonelik tarihi, CSV ve profil tercihleri kullanılabilir. Windows kayıtları %LOCALAPPDATA%\Finora\finora.db içinde saklanır. Mobil verilerden ayrıdır. Bulut eşitlemesi, biyometrik kilit ve yerel bildirimler mobil sürüme özgüdür.

Testleri çalıştırmak için proje klasöründe `node --test test.cjs desktop/test.cjs` kullanın. `BilgisayardaAc.cmd -Check` geçici örneklerle altı ekranı desktop klasörüne kaydeder.

## Android


React Native ve Expo SDK 55 ile Android için hazırlanmış Türkçe bütçe uygulaması. Proje kökü bu klasördür. Classroom içinde orijinal ders dosyaları bulunur.

## Başlatma

Node.js 24 ile PowerShell kullanın. Paketler bu bilgisayarda kuruldu. Yeni bir kopyada önce `npm.cmd ci` çalıştırın.

- SDK 55 uyumlu Expo Go için `npx.cmd expo start --go` çalıştırıp aynı ağdaki telefondan QR kodunu okutun.
- Geliştirme APK’sı kuruluysa `npx.cmd expo start --dev-client` kullanın.
- Otomatik testleri `npm.cmd test` ile çalıştırın. Cihaz kontrol listesi Classroom/10_Finora_Testler.md içinde.

## Örnek akış

Cüzdan bölümünden Banka ekleyin. Aynı ayda Nakit cüzdanına 3000 TL burs girin, 125,50 TL yemek gideri kaydedin ve Banka’ya 500 TL aktarın. Özet toplamı 2.874,50 TL, Nakit 2.374,50 TL ve Banka 500 TL olmalı. Geçmiş ekranından kayıtları düzenleyebilir ve CSV paylaşabilirsiniz.

## İsteğe bağlı bulut

Yeni bir Supabase eğitim projesinde cloud.sql dosyasını bir kez çalıştırın. .env.example dosyasını .env olarak kopyalayın. Proje URL’sini ve istemciye açık publishable veya anon anahtarını girin. Yönetici anahtarı kullanmayın. Metro’yu yeniden başlatın. Hesap ekranından giriş yaptıktan sonra kayıt eklemeden önce Şimdi eşitle düğmesine dokunun. Misafir ve hesap verileri ayrıdır. Çakışmalar otomatik birleştirilmez.

Yalnızca örnek veri kullanın. SQLite ve CSV şifresizdir. Ekran kilidi uygulama yeniden açıldığında sıfırlanır.

## Android derlemesi

`npx.cmd expo export --platform android` komutu dist klasörüne JavaScript paketini yazar. Kurulabilir APK için Expo hesabıyla aşağıdaki komutları kullanın. EAS derlemesi proje dosyalarını Expo’ya gönderir.

```powershell
npx.cmd eas-cli@latest login
npx.cmd eas-cli@latest init
npx.cmd eas-cli@latest build --platform android --profile preview
```

Geliştirme istemcisi için development, AAB için production profilini seçin. Android kimliği com.yusuf.finoralab olarak ayarlandı. Ayrıntılar Classroom/12_Finora_Paketleme.md içinde.

FinoraReklam.zip ayrı bir misafir denemesidir. Proje dışına çıkarın, npm.cmd ci ile kurun ve kendi development derlemesini oluşturun. Hesap sekmesinde yalnızca Google test banner’ı kullanır. Expo Go bu modülü içermez.

