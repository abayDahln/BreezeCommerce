# 🍃 Breeze Commerce (E-Commerce Desktop Application)

<div align="center">

[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

Sistem Transaksi dan Manajemen Produk E-Commerce Berbasis Desktop

*Aplikasi desktop terintegrasi untuk mengelola transaksi e-commerce, manajemen produk, sistem keranjang belanja (shopping cart), riwayat pemesanan secara real-time, dan role-based access control*

[Dokumentasi](#dokumentasi) • [Instalasi](#instalasi) • [Fitur](#fitur-utama) • [Struktur](#struktur-project)

</div>

---

## Daftar Isi

- [Tentang Project](#tentang-project)
- [Fitur Utama](#fitur-utama)
- [Teknologi yang Digunakan](#teknologi-yang-digunakan)
- [Prasyarat](#prasyarat)
- [Instalasi](#instalasi)
- [Konfigurasi Database](#konfigurasi-database)
- [Cara Menjalankan](#cara-menjalankan)
- [UI Wireframes](#ui-wireframes)
- [Struktur Project](#struktur-project)
- [Dokumentasi Database](#dokumentasi-database)
- [Workflow Aplikasi](#workflow-aplikasi)
- [Kontak](#kontak)

---

## Tentang Project

**BreezeCommerce** adalah aplikasi desktop Windows Forms yang dibangun untuk mendigitalisasi dan menyederhanakan transaksi e-commerce dan manajemen inventori produk secara efisien. Aplikasi ini memfasilitasi administrasi katalog produk oleh pihak admin, pencarian produk interaktif oleh pelanggan, penambahan item ke dalam keranjang belanja (shopping cart), pembayaran multi-metode (Cash / E-Wallet), serta pemantauan riwayat transaksi yang tercatat secara real-time ke dalam SQL Server database.

### Latar Belakang

Sistem ini dikembangkan untuk memberikan kemudahan bagi pelaku usaha dalam mengelola ketersediaan stok produk (food, electronics, fashion, dll.) secara aman dan akurat, sekaligus memberikan pengalaman belanja yang mulus bagi pelanggan lewat interface keranjang belanja (Cart) yang intuitif. Menggunakan model akses berbasis peran (role-based), data sensitif dan fungsionalitas administratif dipisahkan dengan ketat demi menjaga integritas sistem.

### Target Pengguna

| Admin (Management Staff) | Customer (Buyer) |
|:---:|:---:|
| Kelola katalog & stok produk (CRUD) | Jelajahi katalog produk dengan pencarian |
| Monitoring total penjualan & metode pembayaran | Tambah produk ke keranjang belanja (Cart) |
| View detail transaksi dari seluruh pelanggan | Sesuaikan kuantitas (Qty) belanja di keranjang |
| Analisis statistik tipe transaksi masuk | Checkout pesanan & view riwayat belanja personal |

---

## Fitur Utama

### Sistem Keamanan & Autentikasi
- **Login berbasis Role** - Sistem mengidentifikasi hak akses secara otomatis (Admin atau Customer) berdasarkan email dan password yang terdaftar di `dbo.MsUserAuth`.
- **Role-based Access Control** - Akses menu administrasi penjualan & modifikasi barang eksklusif untuk Admin, sementara interface belanja produk dan pelacakan order hanya dibuka untuk Customer.

### Manajemen Katalog Produk (Admin Area)
- **Manage Product Catalog** - CRUD (Create, Read, Update, Delete) produk secara dinamis lengkap dengan kategori (Electronics, Fashion, Food, Medicine), penentuan harga jual, dan jumlah stok.
- **Data Validation Guard** - Proteksi input berlapis untuk nama produk (5-25 karakter), tipe numerik harga, serta batas minimal/maksimal kuantitas stok (1-1000 unit).
- **Interactive Search** - Kemudahan pencarian produk secara real-time berdasarkan kata kunci nama maupun kategori.

### Keranjang & Pemrosesan Transaksi (Customer Area)
- **Product Gallery Cards (`UserControl1`)** - Menampilkan produk secara estetis menggunakan kartu informasi dinamis dengan indikator status jika produk sudah dimasukkan ke keranjang belanja.
- **Cart Management System (`UserControl2`)** - Pengelolaan daftar pesanan sementara secara interaktif, memungkinkan penyesuaian jumlah Qty per item secara real-time dengan update otomatis pada total harga, serta fitur penghapusan item keranjang.
- **Multi-method Checkout** - Proses konfirmasi pembelian dengan fleksibilitas metode pembayaran (Cash / E-Wallet) yang memvalidasi ketersediaan stok fisik sebelum pesanan disimpan.
- **Personal Order Tracking** - Halaman riwayat transaksi personal yang mencakup rincian tanggal pemesanan, metode bayar, total pengeluaran, serta detail kuantitas dari setiap item yang dibeli.

### Monitoring & Analisis Penjualan (Admin Area)
- **Sales Transactions Log** - Menampilkan rekapitulasi seluruh transaksi yang terjadi di platform, mencakup nama pelanggan, total item, dan tanggal lengkap pemesanan.
- **Payment Breakdown Statistics** - Statistik penghitung otomatis (counter) untuk mengklasifikasikan kontribusi pembayaran tunai (Cash) dan non-tunai (E-Wallet).
- **Drill-down Transaction Details** - Menu untuk melihat detail item dari transaksi terpilih secara langsung (nama barang, kategori, unit price, qty, subtotal).

---

## Teknologi yang Digunakan

<div align="center">

### Core Technologies

[![C Sharp](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

### Database & ORM

[![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)
[![LINQ to SQL](https://img.shields.io/badge/LINQ%20to%20SQL-512BD4?style=for-the-badge&logo=dotnet)](https://docs.microsoft.com/en-us/dotnet/framework/data/adonet/sql/linq/)

### Development Tools

[![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=for-the-badge&logo=visual-studio&logoColor=white)](https://visualstudio.microsoft.com/)
[![SQL Server Management Studio](https://img.shields.io/badge/SSMS-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://docs.microsoft.com/en-us/sql/ssms/)

</div>

---

### Frontend
- **Windows Forms (WinForms)** - Desktop UI framework untuk menghasilkan aplikasi Windows yang interaktif dan responsif.
- **Dynamic Control Binding** - Menggunakan FlowLayoutPanel untuk merender User Control produk (`UserControl1`) dan keranjang belanja (`UserControl2`) secara dinamis.
- **Custom ResX Resources** - Penyimpanan konfigurasi teks, warna tema, dan pelokalan standard Windows.

### Backend & Database
- **LINQ to SQL** - Object-relational mapping (ORM) untuk query database yang cepat, aman, dan type-safe menggunakan berkas `.dbml`.
- **SQL Server** - Database relasional untuk menjamin persistensi data master (user, product) dan data transaksi (order, detail order).

#### Database Schema

![Database Diagram](wireframe/databaseDiagram.png)

**Entity Relationships:**
- MsUserAuth → TrOrder (1:N)
- MsProduct → TrOrderDetail (1:N)
- TrOrder → TrOrderDetail (1:N)

---

## UI Wireframes

### Login Form
Form autentikasi pengguna menggunakan Email dan Password.

![Login Form](wireframe/loginForm.png)

### Admin Menu Form (Dashboard)
Dashboard monitoring data transaksi penjualan bagi administrator, lengkap dengan perhitungan metode pembayaran Cash vs E-Wallet.

![Menu Form Admin](wireframe/menuFormAdmin.png)

### Manage Product Form (Admin)
Halaman pencarian, pengeditan, dan penghapusan produk.

![Manage Product Form Admin](wireframe/manageProductFormAdmin.png)

### Add / Edit Product Form (Admin)
Formulir pengisian informasi produk baru maupun pembaruan data stok dan harga.

![Add Edit Form Admin](wireframe/addEditFormAdmin.png)

### Main Catalog Form (Customer)
Katalog interaktif bagi customer untuk menelusuri produk yang dikelompokkan dalam kartu produk visual.

![Main Form Customer](wireframe/mainFormCustomer.png)

### Cart Form (Customer)
Halaman keranjang belanja untuk mengelola kuantitas pesanan sebelum melakukan checkout transaksi.

![Cart Form Customer](wireframe/cartFormCustomer.png)

### Order List Form (Customer)
Halaman riwayat belanja customer untuk memantau detail pesanan yang sudah dicheckout.

![Order List Form Customer](wireframe/orderListFormCustomer.png)

---

## Prasyarat

Sebelum memulai, pastikan Anda telah mengunduh dan menginstal perkakas berikut:

### 1. Visual Studio 2019/2022 atau lebih baru
- Download dari [https://visualstudio.microsoft.com/](https://visualstudio.microsoft.com/)
- Pilih workload: **Desktop development with C#**

### 2. .NET Framework 4.8
- Biasanya terinstal otomatis bersama Visual Studio modern.
- Dapat diverifikasi pada konfigurasi proyek atau properties target framework.

### 3. SQL Server 2016 atau lebih baru
- Download dari [https://www.microsoft.com/en-us/sql-server/sql-server-downloads](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- Disarankan menggunakan **SQL Server Express** untuk kemudahan setup.

### 4. SQL Server Management Studio (SSMS)
- Download dari [https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

---

## Instalasi

### 1. Clone Repository

```bash
git clone https://github.com/username/BreezeCommerce.git
cd BreezeCommerce
```

### 2. Buka Project di Visual Studio

1. Buka **Visual Studio**.
2. Pilih **File → Open → Project/Solution**.
3. Pilih file `BreezeCommerce.sln`.
4. Tunggu Visual Studio merestorasi konfigurasi project.

### 3. Restore NuGet Packages

```bash
# Klik kanan pada Solution di Solution Explorer → klik "Restore NuGet Packages"
# Atau melalui Package Manager Console:
Update-Package -Reinstall
```

---

## Konfigurasi Database

### 1. Setup Database Connection

Edit file `App.config` dan sesuaikan connection string SQL Server Anda:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<configuration>
    <connectionStrings>
       <add name="BreezeCommerceDB.Properties.Settings.BreezeCommerceDBConnectionString"
              connectionString="Data Source=YourServerNameHere;Initial Catalog=BreezeCommerceDB;Integrated Security=True;TrustServerCertificate=True"
              providerName="System.Data.SqlClient" />
       </connectionStrings>
    <startup> 
        <supportedRuntime version="v4.0" sku=".NETFramework,Version=v4.8" />
    </startup>
</configuration>
```

### 2. Configuring App.config

Update parameter connection string di `App.config` agar sesuai dengan instance SQL Server Anda. Berikut panduan konfigurasinya:

![App.config Configuration Guide](https://res.cloudinary.com/dxztacmkj/image/upload/v1781501974/AppConfig_pccqek.png)

**Parameter Connection String:**

| Parameter | Deskripsi | Contoh |
|-----------|-----------|---------|
| `Data Source` | Nama instansi SQL Server lokal | `localhost` atau `DESKTOP-ABC\SQLEXPRESS` atau `.` |
| `Initial Catalog` | Nama database target | `BreezeCommerce` |
| `Integrated Security` | Menggunakan autentikasi bawaan Windows | `True` (Disarankan) |
| `User ID` | Username SQL Server (jika bukan Windows Auth) | `sa` |
| `Password` | Kata sandi akun SQL Server | `PasswordAnda` |

**Contoh Connection String:**

```xml
<!-- Menggunakan Windows Authentication (Sangat Disarankan) -->
Data Source=localhost;Initial Catalog=BreezeCommerce;Integrated Security=True;TrustServerCertificate=True

<!-- Menggunakan SQL Server Authentication -->
Data Source=DESKTOP-ABC\SQLEXPRESS;Initial Catalog=BreezeCommerce;User ID=sa;Password=PasswordAnda;TrustServerCertificate=True
```

### 3. Setup Skema Database

1. Jalankan **SQL Server Management Studio (SSMS)**.
2. Buat koneksi baru ke Server database lokal Anda.
3. Buka query script `BreezeCommerceDB.sql` yang terletak di direktori utama project (File → Open → File).
4. Klik tombol **Execute** atau tekan tombol `F5` untuk menjalankan query skema database.

```sql
-- Script ini akan secara otomatis:
--  Membuat database bernama 'BreezeCommerce' jika belum terdaftar
--  Membuat seluruh skema tabel relasional (MsUserAuth, MsProduct, TrOrder, TrOrderDetail)
--  Memasukkan data awal (seed data) yang mencakup data produk demo serta akun sampel Admin & Customer
```

---

## Cara Menjalankan

### 1. Build Project

```text
Melalui Visual Studio:
1. Pilih Menu Utama → klik Build → klik Build Solution
   (Atau tekan shortcut: Ctrl + Shift + B)
```

### 2. Jalankan Aplikasi

```text
Melalui Visual Studio:
1. Tekan tombol Start berwarna hijau atau tombol F5 pada keyboard Anda.

Kompilasi mandiri (.exe) akan diekspor langsung ke folder:
`BreezeCommerce\bin\Debug\BreezeCommerce2.exe`
```

### 3. Akun Pengguna Sampel

Untuk tujuan peninjauan dan pengujian fitur, gunakan salah satu akun demo berikut:

**Akun Administrator (Admin Area):**
- Email: `admin@email.com`
- Password: `admin1`

**Akun Pelanggan (Customer Area):**
- Email: `dimas@email.com` (Password: `dimas1`)
- Email: `dhedy@email.com` (Password: `dhedy2`)
- Email: `dino@email.com` (Password: `dino3`)

---

## Struktur Project

```text
BreezeCommerce/
│
├── BreezeCommerce.sln          # Berkas Solusi Utama Visual Studio
├── BreezeCommerce.csproj       # Berkas Proyek C# Windows Forms
├── App.config                  # Berkas konfigurasi koneksi database & target framework
├── Program.cs                  # Entry-point eksekusi aplikasi
├── Class1.cs                   # Definisi struktur kelas Cart & Session data (UserId, Role, dll)
├── BreezeCommerceDB.sql        # Script SQL inisialisasi skema & seed data database
│
├── Properties/
│   ├── AssemblyInfo.cs         # Metadata konfigurasi assembly proyek
│   ├── Resources.resx          # Repositori resource teks dan media form
│   ├── Resources.Designer.cs   # Kode regenerasi otomatis untuk resource
│   ├── Settings.settings       # Seting global aplikasi
│   └── Settings.Designer.cs    # Kode regenerasi otomatis pengaturan database
│
├── DataClasses1.dbml           # Peta pemodelan objek ORM LINQ to SQL
├── DataClasses1.designer.cs    # File kode C# hasil auto-generate dari DBML
├── DataClasses1.dbml.layout    # Layout spasial visualisasi desainer relasi tabel
│
├── Form1.cs                    # UI & Logika Form Login
├── Form2.cs                    # UI & Logika Form Admin Menu Dashboard (Summary)
├── Form3.cs                    # UI & Logika Form Manage Product (List & Search)
├── Form4.cs                    # UI & Logika Form Add/Edit Product (Validation & Submit)
├── Form5.cs                    # UI & Logika Form Customer Welcome Catalog Gallery
├── Form6.cs                    # UI & Logika Form Add to Cart Dialog (Qty Validation)
├── Form7.cs                    # UI & Logika Form My Cart (Koleksi Belanja & Checkout)
├── Form8.cs                    # UI & Logika Form Personal Order List History
├── Form*.Designer.cs & resx    # Layout visual desainer dan asset-resource masing-masing form
│
├── UserControl1.cs             # Reusable Card UI untuk menampilkan Info Produk di Catalog
├── UserControl1.Designer.cs    # Layout visual desainer UserControl1
├── UserControl2.cs             # Reusable Row UI untuk item produk di dalam keranjang belanja
├── UserControl2.Designer.cs    # Layout visual desainer UserControl2
│
├── bin/
│   └── Debug/                  # Direktori output hasil kompilasi program (.exe)
│
├── obj/
│   └── Debug/                  # Direktori berkas biner intermediate build
│
├── wireframe/                  # Dokumentasi Diagram Database & UI Wireframe PNG
└── README.md                   # Dokumentasi panduan teknis program ini
```

### Penjelasan Form & Kontrol Utama

| Komponen | Nama Kelas | Tanggung Jawab Fungsional |
| :--- | :--- | :--- |
| **Form1** | `Form1` | Autentikasi user, validasi email/password, dan routing ke MDI Dashboard berdasarkan Role. |
| **Form2** | `Form2` | Dashboard Admin: Menampilkan seluruh riwayat transaksi, ringkasan tipe pembayaran, dan drill-down detail pesanan. |
| **Form3** | `Form3` | Manage Product: Layar navigasi pencarian produk, inisiasi penambahan barang, dan aksi penghapusan (delete). |
| **Form4** | `Form4` | Add/Edit Product: Dialog input data produk lengkap dengan validasi karakter nama, numeric format, dan range stok. |
| **Form5** | `Form5` | Customer Main Page: Galeri interaktif merender seluruh produk aktif yang dapat dicari secara real-time. |
| **Form6** | `Form6` | Add Cart Dialog: Penentuan jumlah kuantitas beli dengan limitasi tidak boleh melebihi kapasitas stok fisik. |
| **Form7** | `Form7` | Shopping Cart: Halaman finalisasi keranjang belanja, pemilihan jenis pembayaran, kalkulasi total, dan checkout order. |
| **Form8** | `Form8` | Customer Order History: Riwayat belanja personal pelanggan bersangkutan lengkap dengan detail item yang dibeli. |
| **UserControl1**| `UserControl1` | Kartu Produk (Katalog): Merender nama, kategori, harga barang, dan melacak status keterisian di keranjang. |
| **UserControl2**| `UserControl2` | Baris Keranjang Belanja: Menampilkan item di keranjang dengan kontrol dinamis pembaruan jumlah Qty dan kalkulasi subtotal. |

---

## Dokumentasi Database

### Ringkasan Skema Database

```
BreezeCommerce Database
│
├── MsUserAuth
│   ├── ID (PK, IDENTITY)
│   ├── Email (varchar)
│   ├── Password (varchar)
│   ├── FullName (varchar)
│   └── Role (char) -> 'A' (Admin), 'C' (Customer)
│
├── MsProduct
│   ├── ID (PK, IDENTITY)
│   ├── ProductName (varchar)
│   ├── ProductCategory (varchar)
│   ├── Price (decimal)
│   └── Stock (int)
│
├── TrOrder
│   ├── ID (PK, IDENTITY)
│   ├── CustomerUserID (FK → MsUserAuth)
│   ├── OrderDate (datetime)
│   ├── PaymentVia (varchar) -> e.g. 'Cash', 'EWallet'
│   └── TotalPrice (decimal)
│
└── TrOrderDetail
    ├── ID (PK, IDENTITY)
    ├── OrderID (FK → TrOrder)
    ├── ProductID (FK → MsProduct)
    ├── TotalQty (decimal)
    └── SubTotal (decimal)
```

### Hubungan Entitas (Entity Relationships)

- **One-to-Many Relationships:**
  - `MsUserAuth` → `TrOrder` (1:N) - Satu user customer dapat membuat banyak transaksi order.
  - `TrOrder` → `TrOrderDetail` (1:N) - Satu header transaksi order menaungi satu atau banyak detail produk yang dipesan.
  - `MsProduct` → `TrOrderDetail` (1:N) - Satu master produk dapat dimasukkan dalam banyak item detail rincian transaksi belanja.

---

## Workflow Aplikasi

### Alur Login Pengguna (Login Flow)
```
┌─────────────┐
│ Mulai App   │
└──────┬──────┘
       │
       ▼
┌──────────────────┐      ┌─────────────┐
│ Input Form Login │──→───│ User Valid? │
└──────┬───────────┘      └──────┬──────┘
       │                         │
       │ Ya                      │ Tidak
       ▼                         ▼
  ┌─────────────────┐    ┌────────────────┐
  │ Periksa Hak Role│    │ Munculkan Pesan│
  └────────┬────────┘    │ Kesalahan      │
           │             └──────┬─────────┘
      ┌────┴─────┐              │
      │          │              ▼
   Role 'A'   Role 'C'       Kembali
   (Admin)   (Customer)     Ke Login
      │          │
      ▼          ▼
  ┌─────────┐┌─────────┐
  │ Dashboard││ Katalog │
  │ Admin    ││ Belanja │
  └─────────┘└─────────┘
```

### Alur Belanja & Checkout Pelanggan (Order & Checkout Flow)
```
Mulai Belanja
       │
       ▼
Jelajahi Produk di Katalog (Form5)
       │
       ▼
Pilih Produk & Masukkan Keranjang (Form6)
       │
       ▼
Sesuaikan Kuantitas (Qty) & Validasi Stok Fisik
       │
       ▼
Buka Halaman Keranjang Belanja (Form7)
       │
       ▼
Pilih Metode Pembayaran (Cash / E-Wallet)
       │
       ▼
Submit Transaksi (Simpan TrOrder & TrOrderDetail)
       │
       ▼
Kurangi Stok Produk Terjual di MsProduct
       │
       ▼
Selesai! (Bersihkan Keranjang Belanja)
```

---

## Kontak

<div align="center">

### Let's Connect!

**Abby Dahlan Havizh**

[![Email](https://img.shields.io/badge/Email-D14836?style=for-the-badge&logo=gmail&logoColor=white)](mailto:abby11dahlan@gmail.com)
[![Instagram](https://img.shields.io/badge/Instagram-E4405F?style=for-the-badge&logo=instagram&logoColor=white)](https://www.instagram.com/abayy_____________/)
[![GitHub](https://img.shields.io/badge/GitHub-100000?style=for-the-badge&logo=github&logoColor=white)](https://github.com/abayDahln)

---

### Support This Project

<table>
<tr>
<td align="center">
  Star this repo
</td>
<td align="center">
  Share with others
</td>
<td align="center">
  Report issues
</td>
<td align="center">
  Suggest features
</td>
</tr>
</table>

---

<img src="https://img.icons8.com/fluency/48/000000/code.png"/> **Made with ❤ by Abby Dahlan Havizh** <img src="https://img.icons8.com/fluency/48/000000/code.png"/>

*Building digital solutions for e-commerce excellence*

**If this project helps you, please give it a star!**

</div>
