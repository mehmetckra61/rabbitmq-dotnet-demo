# RabbitMQ .NET Demo

## Projenin Amacı

Bu proje, RabbitMQ mesajlaşma altyapısının .NET 10 kullanılarak öğrenilmesi ve uygulamalı olarak test edilmesi amacıyla geliştirilmiştir.

Sunucu envanter bilgilerinin bir Web API üzerinden RabbitMQ kuyruğuna gönderilmesi ve bağımsız bir Background Worker tarafından tüketilmesi örneklenmiştir.

## Kullanılan Teknolojiler

- .NET 10
- ASP.NET Core Minimal API
- RabbitMQ 4.2
- RabbitMQ.Client 7.3.0
- .NET BackgroundService
- Docker ve Docker Compose
- Swagger UI

## Proje Yapısı

- **RabbitMqDemo.Api:** Mesaj üreten Publisher uygulaması.
- **RabbitMqDemo.Worker:** Mesajları tüketen Consumer uygulaması.
- **docker-compose.yml:** RabbitMQ sunucusunun kurulumu.
- **.env.example:** Örnek ortam değişkenleri.

## Mesaj Akışı

HTTP Request → Web API → Publisher → RabbitMQ → Queue → Consumer → ACK

## Uygulanan RabbitMQ Özellikleri

- Connection ve Channel yönetimi
- Default Exchange
- Routing Key
- Durable Queue
- Persistent Message
- JSON Serialization ve Deserialization
- Publisher Confirms
- Manual Acknowledgement (ACK)
- Negative Acknowledgement (NACK)
- Prefetch Count
- MessageId
- Automatic Connection Recovery
- Asenkron mesajlaşma
- CancellationToken ve kaynak yönetimi

## Kurulum

Gereksinimler: .NET 10 SDK, Docker Desktop ve PowerShell.

Proje ana dizininde aşağıdaki komutları çalıştırın:

```powershell
Copy-Item .env.example .env
```

.env dosyasındaki CHANGE_ME değerini güçlü bir yerel parola ile değiştirin.

RabbitMQ sunucusunu başlatın:

```powershell
docker compose up -d
```

RabbitMQ Management UI: http://localhost:15673

AMQP portu: 5673

## API Uygulamasını Başlatma

```powershell
$env:RabbitMQ__Password = (
    Get-Content .\.env |
    Where-Object { $_ -like 'RABBITMQ_PASSWORD=*' }
) -replace '^RABBITMQ_PASSWORD=', ''

$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet run --project .\RabbitMqDemo.Api --no-launch-profile -- --urls http://localhost:5080
```

Swagger UI: http://localhost:5080/swagger

## Worker Uygulamasını Başlatma

Ayrı bir terminalde proje ana dizinine geçin:

```powershell
$env:RabbitMQ__Password = (
    Get-Content .\.env |
    Where-Object { $_ -like 'RABBITMQ_PASSWORD=*' }
) -replace '^RABBITMQ_PASSWORD=', ''

dotnet run --project .\RabbitMqDemo.Worker --no-launch-profile
```

## Örnek API İsteği

POST /api/inventory

```json
{
  "serverId": 1,
  "serverName": "demo-server-01",
  "installedSoftware": [
    {
      "name": "nginx",
      "version": "1.26.2"
    },
    {
      "name": "openssl",
      "version": "3.0.7"
    }
  ]
}
```

## Gerçekleştirilen Testler

| Test | Sonuç |
|---|---|
| Solution Build | Başarılı |
| RabbitMQ bağlantısı | Başarılı |
| Kuyruk oluşturma | Başarılı |
| Worker kapalıyken mesaj biriktirme | Başarılı |
| Consumer mesaj tüketimi | Başarılı |
| Publisher Confirm | 5/5 başarılı |
| Consumer ACK | 5/5 başarılı |
| MessageId eşleşmesi | 5/5 başarılı |
| Geçersiz JSON hata yönetimi | Hata yakalandı |

## Kuyruk Kontrolü

```powershell
docker exec rabbitmq-demo rabbitmqctl list_queues -p / name messages_ready messages_unacknowledged consumers
```

## Projenin Sınırlamaları

Bu proje eğitim ve Proof of Concept amacıyla hazırlanmıştır.

Consumer, gelen envanter mesajlarını loglamakta olup veritabanına kaydetmemektedir. Dead Letter Queue ve sınırlı Retry mekanizmaları kapsam dışındadır. İşlenemeyen mesajlar requeue=false ile reddedilmektedir.

İlk bağlantı için otomatik retry ve idempotency mekanizmaları bulunmamaktadır.

Gerçek bağlantı parolaları Git repository içerisinde tutulmamaktadır.