# OrderService gRPC Demo

Bu repo, iki ayrı ASP.NET Core servisinin gRPC ile konuştuğu basit bir demo içerir.

- `OrderService`: HTTP API sunar ve sipariş oluştururken `PaymentService`'i gRPC ile çağırır.
- `PaymentService`: gRPC server olarak çalışır ve ödeme onayı döner.
- Ortak kontrat: `Protos/payment.proto`

## Servisler

- `OrderService` adresi: `http://localhost:5201`
- `PaymentService` adresi: `http://localhost:5202`

## Çalıştırma

Solution kök dizininde:

```bash
dotnet build OrderService.slnx
dotnet run --project PaymentService/PaymentService.csproj --launch-profile http
dotnet run --project OrderService/OrderService.csproj --launch-profile http
```

## Postman ile test

### 1. OrderService HTTP endpoint testi

Postman'de yeni bir `POST` request oluştur:

- URL: `http://localhost:5201/orders`
- Header: `Content-Type: application/json`
- Body: `raw` JSON

Örnek body:

```json
{
  "productName": "Keyboard",
  "amountCents": 12999,
  "currency": "TRY"
}
```

Başarılı yanıt örneği `201 Created` olur ve ödeme sonucu da response içinde döner.

### 2. PaymentService gRPC testi

Postman'de yeni bir `gRPC Request` oluştur:

- Server URL: `localhost:5202`
- TLS: kapalı / insecure bağlantı

Ardından `Protos/payment.proto` dosyasını import et.

Çağırılacak method:

- Service: `PaymentProcessor`
- Method: `AuthorizePayment`

Örnek request body:

```json
{
  "orderId": "ord_test",
  "productName": "Keyboard",
  "amountCents": 12999,
  "currency": "TRY"
}
```

Beklenen response alanları:

- `approved`
- `paymentId`
- `message`

## Akış

1. İstemci `OrderService`'e `POST /orders` gönderir.
2. `OrderService`, sipariş numarası üretir.
3. `OrderService`, `PaymentService`'e gRPC ile `AuthorizePayment` çağrısı yapar.
4. `PaymentService` ödeme sonucunu döner.
5. `OrderService`, birleşik cevabı istemciye döner.

## Notlar

- `PaymentService` HTTP/2 üzerinden çalışır.
- Bu demo persistence, auth ve database içermez.