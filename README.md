# StudentsApp

Aplikasi desktop **Windows Forms** (Visual Basic .NET) untuk mengelola data **mahasiswa** dan **jurusan**. Aplikasi ini adalah klien (frontend) yang berkomunikasi dengan REST API melalui HTTP, bukan aplikasi yang menyimpan data sendiri.

## Teknologi

- **Bahasa:** VB.NET (Visual Basic)
- **Framework:** .NET 10.0-windows + Windows Forms (WinForms)
- **HTTP Client:** `System.Net.Http.Json` untuk request/response JSON
- **JSON:** `System.Text.Json` dengan `SnakeCaseLower` (kode field `snake_case` otomatis dipetakan ke properti VB)

## Struktur Proyek

```
StudentsApp/
├── StudentsApp.slnx              # Solution file
└── StudentsApp/
    ├── StudentsApp.vbproj        # Project file (.NET WinForms)
    ├── ApplicationEvents.vb      # Event aplikasi
    ├── Controller/               # Jembatan antara Form dan ApiService
    │   ├── StudentController.vb  # CRUD mahasiswa
    │   └── MajorController.vb    # CRUD jurusan
    ├── Forms/                    # UI (Windows Forms)
    │   ├── MainForm.vb           # Form utama: daftar mahasiswa + navigasi halaman
    │   ├── StudentForm.vb        # Form tambah/edit mahasiswa
    │   ├── MajorForm.vb          # Form daftar jurusan
    │   └── MajorDialogForm.vb    # Form tambah/edit jurusan
    ├── Model/                    # Model data mentah dari API
    │   ├── Student.vb            # Data mahasiswa
    │   ├── StudentRequest.vb     # Payload create/update mahasiswa
    │   ├── Major.vb              # Data jurusan
    │   ├── MajorRequest.vb       # Payload create/update jurusan
    │   ├── PagedResult.vb        # Hasil respons pagination (Content, TotalPages, dll.)
    │   └── ListItem.vb           # Helper item ComboBox (teks + nilai)
    └── Service/
        └── ApiService.vb         # Satu-satunya kelas yang berurusan dengan HTTP
```

## Arsitektur

Mengikuti pola berlapis sederhana:

```
Form (UI) → Controller → ApiService → Backend REST API
```

- **Form** hanya menampilkan data dan mengirim aksi pengguna. Tidak pernah berurusan langsung dengan `HttpClient`.
- **Controller** adalah "jembatan" yang memanggil method `ApiService` sesuai kebutuhan form.
- **ApiService** adalah satu-satunya tempat yang menangani HTTP + JSON, termasuk pemetaan nama properti `snake_case`.

## Fitur

**Mahasiswa**
- Tampilkan daftar mahasiswa dengan pagination (10 data per halaman)
- Cari mahasiswa berdasarkan kata kunci
- Filter berdasarkan jurusan
- Tambah, edit, dan hapus mahasiswa
- Popup konfirmasi sebelum penghapusan

**Jurusan**
- Tampilkan daftar jurusan
- Tambah, edit, dan hapus jurusan
- Otomatis digunakan sebagai pilihan filter/ComboBox

## Model Data

**Student:**

| Properti | Tipe |
|---|---|
| `id` | GUID |
| `nim` | Long |
| `name` | String |
| `born_date` | Date |
| `address` | String |
| `major` | Major (objek) |
| `major_id` | GUID |

**Major:**

| Properti | Tipe |
|---|---|
| `id` | GUID |
| `major_name` | String |
| `faculty` | String |
| `level` | String |

Bentuk field di JSON mengikuti `snake_case` (mis. `major_name`, `born_date`).

## API Endpoint yang Digunakan

Backend diharapkan berjalan di `http://localhost:8080` (atur pada `ApiService.vb`).

| Method | Endpoint | Keterangan |
|---|---|---|
| GET | `/api/v1/students` | List mahasiswa (query: `page`, `page_size`, `search`, `major_id`) |
| POST | `/api/v1/students` | Tambah mahasiswa |
| PUT | `/api/v1/students/{id}` | Update mahasiswa |
| DELETE | `/api/v1/students/{id}` | Hapus mahasiswa |
| GET | `/api/v1/majors` | List jurusan (query: `page`, `page_size`, `search`) |
| POST | `/api/v1/majors` | Tambah jurusan |
| PUT | `/api/v1/majors/{id}` | Update jurusan |
| DELETE | `/api/v1/majors/{id}` | Hapus jurusan |

## Cara Menjalankan

1. Pastikan backend REST API sudah berjalan di `http://localhost:8080`.
2. Buka `StudentsApp.slnx` menggunakan Visual Studio 2026+ (.NET 10).
3. Klik **Run** (F5).

Jika backend berjalan di alamat/port lain, ubah konstanta `BaseUrl` di `StudentsApp/Service/ApiService.vb`.

## Error Handling

Jika respons dari backend bukan 2xx, `ApiService` mencoba membaca properti `message` dari body JSON dan menampilkannya melalui `MessageBox`. Jika tidak bisa dibaca, pesan fallback berisi kode status HTTP akan ditampilkan.