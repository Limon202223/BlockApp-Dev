# BlockApp - Tam Ekran Parola Koruması

## Özellikler

✅ **Tam Ekran Mod** - Görev çubuğu görünür şekilde tam ekranı kaplar  
✅ **Saydam Arkaplan** - Siyah saydam arka plan  
✅ **Yasak İşareti** - Ekranın ortasında kocaman ⛔ görseli  
✅ **2 Kez Tıklama** - Parola giriş panelini açar  
✅ **Sayı Klavyesi** - 0-9 tuşları ile parola girişi  
✅ **Parola Koruması** - Doğru şifre: `1234`  
✅ **Windows Tuşu** - Başlat menüsü açılır  

## Kurulum

```bash
git clone https://github.com/Limon202223/BlockApp-Dev.git
cd BlockApp-Dev
```

## Derleme

```bash
dotnet build
```

## EXE Dosyası Oluşturma

```bash
dotnet publish -c Release
```

EXE dosyası şurada oluşacak:
```
bin/Release/net6.0-windows/publish/BlockApp.exe
```

## Kullanım

1. Uygulamayı çalıştır: `BlockApp.exe`
2. Ekranın ortasında yasak işareti görülecek
3. 2 kez tıkla
4. Parola paneli açılacak
5. `1234` yazıp Enter tuşuna bas
6. Başarılı ise uygulama kapanacak
7. Windows tuşuna basarsan Başlat Menüsü açılacak

## Teknik Detaylar

- **Framework**: .NET 6.0 Windows Desktop
- **UI**: WPF (Windows Presentation Foundation)
- **Language**: C#
- **Binary**: Self-contained, single-file EXE

## Geliştirme

Uygulama özellikleri:
- MainWindow.xaml - UI tanımı
- MainWindow.xaml.cs - Olay yönetimi ve logic
- App.xaml - Uygulama tanımı

---

Herhangi bir sorun varsa issue açabilirsin! 🚀