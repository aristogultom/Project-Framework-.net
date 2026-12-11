# Pemetaan database

API ini memetakan database `warnet_management_db` yang telah dibuat melalui SQL:
- users
- computers
- packages
- customers
- rental_sessions
- products
- product_sales
- product_sale_details
- income_records
- payments

Tidak ada `EnsureCreated()`, `Database.Migrate()`, migration, seeder, atau pembuatan tabel otomatis di aplikasi. Database harus sudah tersedia sebelum API dijalankan.

## Catatan penting tentang data dummy akun
Endpoint users mengembalikan DTO yang tidak memuat `password_hash`. Saat membuat atau memperbarui akun, kirim properti `password`, bukan `passwordHash`. Password di-hash dengan PBKDF2 sebelum disimpan. Data dummy lama yang masih berisi teks placeholder bukan password login dan harus diganti melalui endpoint PUT users sebelum digunakan.
