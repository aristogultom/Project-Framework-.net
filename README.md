# WarnetManagement.Api

REST API ASP.NET Core .NET 8 untuk database MySQL/MariaDB `warnet_management_db`.

## Isi
- Swagger UI
- EF Core 8 + Pomelo MySQL
- CRUD untuk 10 tabel yang sudah ada
- Dashboard summary
- Tidak membuat database/tabel/migration baru

## Prasyarat
- .NET 8 SDK
- XAMPP MySQL/MariaDB aktif
- Database `warnet_management_db` sudah dibuat dan tabel sudah diisi
- Visual Studio Code + C# Dev Kit (opsional)

## 1. Atur koneksi database
Buka `appsettings.json`, sesuaikan:
```json
"DefaultConnection": "server=127.0.0.1;port=3306;database=warnet_management_db;user=root;password=;"
```
Ganti user/password sesuai konfigurasi MySQL di komputer. Jangan commit password asli ke Git.

## 2. Jalankan dari VS Code
Buka folder hasil ekstrak ZIP, lalu Terminal > New Terminal:
```bash
dotnet restore
dotnet build
dotnet run
```
Swagger: `http://localhost:5158/swagger`
Health check: `http://localhost:5158/health`

Jika port 5158 sedang digunakan:
```bash
dotnet run --urls http://localhost:5050
```
Lalu buka `http://localhost:5050/swagger`.

## 3. Endpoint CRUD
Setiap resource menyediakan GET all, GET by ID, POST, PUT by ID, DELETE by ID.

| Resource | Route | Primary key |
|---|---|---|
| Users | `/api/users` | user_id |
| Computers | `/api/computers` | computer_id |
| Packages | `/api/packages` | package_id |
| Customers | `/api/customers` | customer_id |
| Rental sessions | `/api/rental-sessions` | rental_session_id |
| Products | `/api/products` | product_id |
| Product sales | `/api/product-sales` | product_sale_id |
| Product sale details | `/api/product-sale-details` | product_sale_detail_id |
| Income records | `/api/income-records` | income_record_id |
| Payments | `/api/payments` | payment_id |
| Dashboard | `/api/dashboard/summary` | - |

## 4. Penting saat menguji
- Database harus sudah berisi tabel sesuai file SQL proyek. API ini tidak menjalankan `EnsureCreated`, migration, atau seeding.
- Nilai ENUM harus sesuai database, misalnya computer `REGULAR` / `GAMING`, status `AVAILABLE` / `IN_USE` / `MAINTENANCE`.
- Saat POST, jangan kirim ID auto-increment atau kirim 0.
- API mengabaikan ID auto-increment pada POST. `createdAt` dan `updatedAt` diisi oleh server; field tanggal wajib yang tidak dikirim atau bernilai `0001-01-01` akan memakai waktu server agar tidak gagal disimpan oleh MySQL. Pada PUT, tanggal `0001-01-01` tidak menimpa tanggal yang sudah tersimpan.
- Isi Foreign Key dengan ID yang benar-benar ada.
- Untuk paket, `billingType: "HOURLY"` harus memakai `durationMinutes: null`; `"FIXED"` harus memakai durasi lebih dari 0. `income-records` harus mengisi tepat satu dari `rentalSessionId` atau `productSaleId`, dan jumlah pembayaran harus lebih dari 0.
- DELETE dapat ditolak jika record masih direferensikan tabel lain. Itu perlindungan relasi database.
- Kebijakan hapus aman: detail penjualan ikut terhapus saat penjualan dihapus; referensi customer/session opsional menjadi `NULL`; master yang dipakai sesi atau transaksi, income yang masih memiliki pembayaran, dan user yang masih tercatat di transaksi tidak dapat dihapus. Aturan MySQL ada di `docs/SAFE_DELETE_POLICY.sql`.
- Jangan pernah mengirim `password_hash` ke frontend atau menampilkan data hash. Endpoint users CRUD ini masih tahap praktikum; autentikasi dan DTO aman harus ditambahkan sebelum aplikasi dipakai sungguhan.

## Contoh POST computer
`POST /api/computers`
```json
{
  "computerCode": "PC-05",
  "computerName": "Komputer Reguler 05",
  "specifications": "Intel Core i5, RAM 16 GB",
  "computerType": "REGULAR",
  "status": "AVAILABLE",
  "notes": null
}
```

## Contoh POST customer
`POST /api/customers`
```json
{
  "customerCode": "CUS-004",
  "fullName": "Dewi Anggraini",
  "phone": "081234567804",
  "joinedAt": "2026-12-02T00:00:00",
  "memberBalance": 0,
  "memberPoints": 0,
  "notes": null
}
```

## Catatan integritas
API memetakan nama tabel, kolom, tipe decimal, enum, primary key, unique index, dan foreign key berdasarkan skema SQL `warnet_management_db` yang menjadi dasar proyek. CRUD generik tidak menggantikan workflow bisnis penuh untuk mulai/akhiri sesi dan checkout produk; aturan otomatis tersebut dapat ditambahkan sebagai endpoint layanan khusus pada tahap berikutnya.


## Keamanan data akun
`GET /api/users` dan `GET /api/users/{id}` hanya mengembalikan `UserResponse`; kolom `password_hash` tidak pernah dikirim. Untuk membuat/mengubah akun, kirim `password` melalui `UserWriteRequest`. Password disimpan dalam bentuk PBKDF2 hash. Data dummy placeholder dari SQL bukan password yang dapat dipakai login.

## Membuat user melalui Swagger
`POST /api/users`
```json
{
  "fullName": "Operator Baru",
  "username": "operator3",
  "password": "GantiPassword123!",
  "role": "OPERATOR",
  "isActive": true
}
```

## Keterbatasan versi awal
Project ini menyediakan CRUD database dan dashboard summary. Endpoint CRUD generik pada sesi, penjualan, pendapatan, dan pembayaran hanya mengelola record tabel. Proses bisnis transaksi multi-tabel (mulai/akhiri sesi dengan update status komputer, checkout dengan pengurangan stok dan pembuatan income/payment) perlu menggunakan endpoint workflow transaksional khusus sebelum dipakai operasional. Jangan melakukan operasi tersebut dengan POST generik secara manual.
