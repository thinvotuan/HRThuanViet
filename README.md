# HRThuanViet
Hệ thống nhân sự Thuận Việt và TVC

## Giới thiệu

Hệ thống quản lý nhân sự cho công ty Thuận Việt và TVC, bao gồm các chức năng:

- **Quản lý nhân viên**: Thông tin cá nhân, chức vụ, phòng ban, công ty (Thuận Việt / TVC)
- **Quản lý phòng ban**: Cơ cấu tổ chức, trưởng phòng
- **Chấm công**: Theo dõi giờ vào/ra, tính số giờ làm việc, tăng ca
- **Nghỉ phép**: Các loại phép, đơn xin nghỉ, duyệt phép
- **Bảng lương**: Tính lương, phụ cấp, khấu trừ BHXH/BHYT/BHTN, thuế TNCN

## Yêu cầu

- Python 3.10+
- Xem `requirements.txt` để biết các thư viện cần thiết

## Cài đặt

```bash
# Tạo môi trường ảo
python -m venv venv
source venv/bin/activate  # Linux/macOS
# hoặc
venv\Scripts\activate     # Windows

# Cài đặt thư viện
pip install -r requirements.txt

# Chạy migrations
python manage.py migrate

# Tạo tài khoản quản trị
python manage.py createsuperuser

# Khởi động server
python manage.py runserver
```

Truy cập giao diện quản trị tại: http://localhost:8000/admin/

## Cấu trúc dự án

```
HRThuanViet/
├── hrthuan/          # Cấu hình Django
├── departments/      # Quản lý phòng ban
├── employees/        # Quản lý nhân viên
├── leaves/           # Nghỉ phép
├── attendance/       # Chấm công
├── payroll/          # Bảng lương
├── manage.py
└── requirements.txt
```

## Chạy kiểm thử

```bash
python manage.py test
```
