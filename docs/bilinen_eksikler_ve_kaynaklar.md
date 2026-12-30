# Bilinen Eksikler ve Yararlanılan Kaynaklar

## Bilinen Eksikler ve İyileştirme Önerileri
- Uygulama masaüstü tek kullanıcılı çalışma modeline göre tasarlanmıştır; eşzamanlı çoklu resepsiyon oturumu için MySQL tarafında satır kilitleme (`SELECT ... FOR UPDATE`) eklenebilir.
- Fatura / rezervasyon özeti PDF dışa aktarma özelliği ilk sürüm kapsamı dışında bırakılmıştır.
- MySQL bağlantısı kurulana kadar varsayılan olarak yerel bellek içi örnek veri deposu kullanılır; sunucu bilgileri sağlandığında `appsettings.json` üzerinden doğrudan MySQL moduna geçilebilir.

## Yararlanılan Kaynaklar
- Microsoft .NET 8 ve Windows Forms Resmî Dokümantasyonu: https://learn.microsoft.com/dotnet/desktop/winforms/
- MySqlConnector .NET Sürücüsü Resmî Dokümantasyonu: https://mysqlconnector.net/
- xUnit.net Test Çerçevesi Dokümantasyonu: https://xunit.net/
- **Yapay Zekâ Desteği Bildirimi:** Proje iskeletinin oluşturulması, katmanlı mimari sınıflarının (Entities, DAL, BLL, WinForms UI) yazılması, SQL kurulum betikleri ve otomatik senaryo testlerinin hazırlanmasında yapay zekâ kodlama asistanından yararlanılmış; üretilen kodlar derlenerek ve birim/senaryo testleri çalıştırılarak doğrulanmıştır.
