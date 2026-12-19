# YMH219-Chatbot

LLM ile sohbet botu uygulaması. Kullanıcı mesaj yazar, yerel olarak çalışan bir büyük dil modeli (Ollama) cevap verir. Konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını korur.

## Kullanılan Teknolojiler
- C# / .NET, Windows Forms
- HttpClient (POST isteği ve JSON gövde)
- async / await (asenkron programlama)
- System.Text.Json (JSON serileştirme ve çözümleme)
- Ollama (yerel LLM servisi) ve `qwen2.5:3b` modeli

NuGet paketi kullanılmamıştır. Yerel model kullanıldığı için API anahtarı gerekmez.

## Kurulum ve Çalıştırma
1. [Ollama](https://ollama.com) uygulamasını kurun.
2. Modeli indirin: `ollama pull qwen2.5:3b`
3. Ollama'nın çalıştığını kontrol edin: `curl http://localhost:11434` komutu `Ollama is running` yazmalıdır.
4. Depoyu klonlayın:
   `git clone https://github.com/amr-mohammed-dev/YMH219-Chatbot.git`
5. `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın.
6. `F5` tuşu ile uygulamayı çalıştırın.

## Temel Özellikler
- Mesaj yazıp gönderme (Enter ile gönderme, Shift+Enter ile yeni satır)
- Konuşma geçmişi koleksiyonda tutulur ve her istekte modele gönderilir (bağlam yönetimi)
- Bota sistem talimatı verilmiştir (ders asistanı rolü)
- Geçmişi temizleme düğmesi
- Asenkron istek: bot cevap verirken arayüz donmaz
- Ollama kapalıyken, zaman aşımında veya boş mesajda anlaşılır hata mesajı gösterilir, uygulama çökmez
- Sohbet mantığı ayrı `ChatServisi` sınıfında kapsüllenmiştir

## Proje Yapısı
- `Mesaj.cs`: tek bir mesajı (rol ve içerik) tutar
- `ChatServisi.cs`: Ollama'ya istek, geçmiş yönetimi ve JSON çözümleme
- `Form1.cs`: arayüz ve olay işleyicileri

## Ekran Görüntüleri

Konuşma bağlamının korunması (bot önceki mesajı hatırlıyor):

![Sohbet](screenshots/sohbet.png)

Ollama kapalıyken hata mesajı:

![Hata](screenshots/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama çalışmak için Ollama'nın bilgisayarda kurulu ve çalışıyor olmasını gerektirir.
- İlk cevap, model belleğe yüklendiği için yavaş gelebilir.
- Küçük bir model kullanıldığından cevap kalitesi sınırlıdır.
- Sohbet geçmişi dosyaya kaydedilmez; uygulama kapanınca silinir.
- Gelecekte model seçme ve geçmişi dosyaya kaydetme eklenebilir.

## Öğrenci Bilgileri
- Ad Soyad: Amr Mohammed
- Öğrenci No: 240541612
