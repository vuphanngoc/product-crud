# Product CRUD — Vue 3 + ASP.NET Core (C#)

Ứng dụng quản lý sản phẩm: thêm, xem, sửa, xoá.

```
product-crud/
├── backend/                 # ASP.NET Core 8 Minimal API + EF Core + SQLite
│   ├── Models/Product.cs    # Định nghĩa bảng Product
│   ├── Data/AppDbContext.cs # Kết nối database
│   └── Program.cs           # Cấu hình + các API CRUD
└── frontend/                # Vue 3 + Vite
    └── src/
        ├── api/productApi.js # Hàm gọi API
        └── App.vue           # Giao diện
```

## Chạy

Cần cài: .NET 8 SDK và Node.js.

Terminal 1, chạy backend (http://localhost:5000):

    cd backend
    dotnet run

Terminal 2, chạy frontend (http://localhost:5173):

    cd frontend
    npm install
    npm run dev

Mở http://localhost:5173 trên trình duyệt. Frontend gọi `/api/...`, Vite tự chuyển tiếp sang backend (xem `frontend/vite.config.js`).

## Chạy trên GitHub Codespaces

1. Trên trang repo GitHub: **Code → Codespaces → Create codespace on main**.
2. Đợi vài phút để Codespaces cài .NET 8, Node và các package (cấu hình trong `.devcontainer/`).
3. Mở 2 terminal trong Codespaces, chạy backend và frontend giống như trên.
4. Khi Vite chạy, Codespaces tự mở link dạng `https://<tên>-5173.app.github.dev`. Nếu không tự mở: tab **PORTS** → cổng 5173 → bấm biểu tượng quả địa cầu.

## API

| Method | URL                 | Chức năng        |
|--------|---------------------|------------------|
| GET    | /api/products       | Lấy danh sách    |
| GET    | /api/products/{id}  | Lấy 1 sản phẩm   |
| POST   | /api/products       | Thêm sản phẩm    |
| PUT    | /api/products/{id}  | Sửa sản phẩm     |
| DELETE | /api/products/{id}  | Xoá sản phẩm     |

Database SQLite (`backend/app.db`) được tự tạo khi chạy lần đầu, có sẵn 2 sản phẩm mẫu.
