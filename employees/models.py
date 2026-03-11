from django.db import models


class Employee(models.Model):
    GENDER_CHOICES = [
        ('M', 'Nam'),
        ('F', 'Nữ'),
        ('O', 'Khác'),
    ]
    STATUS_CHOICES = [
        ('active', 'Đang làm việc'),
        ('inactive', 'Đã nghỉ việc'),
        ('probation', 'Thử việc'),
        ('maternity', 'Nghỉ thai sản'),
    ]
    COMPANY_CHOICES = [
        ('thuanviet', 'Thuận Việt'),
        ('tvc', 'TVC'),
    ]

    employee_id = models.CharField(
        max_length=20, unique=True, verbose_name="Mã nhân viên"
    )
    full_name = models.CharField(max_length=150, verbose_name="Họ và tên")
    date_of_birth = models.DateField(null=True, blank=True, verbose_name="Ngày sinh")
    gender = models.CharField(
        max_length=1, choices=GENDER_CHOICES, default='M', verbose_name="Giới tính"
    )
    id_number = models.CharField(
        max_length=20, blank=True, verbose_name="CCCD/CMND"
    )
    phone = models.CharField(max_length=20, blank=True, verbose_name="Số điện thoại")
    email = models.EmailField(blank=True, verbose_name="Email")
    address = models.TextField(blank=True, verbose_name="Địa chỉ")

    company = models.CharField(
        max_length=20,
        choices=COMPANY_CHOICES,
        default='thuanviet',
        verbose_name="Công ty",
    )
    department = models.ForeignKey(
        'departments.Department',
        null=True,
        blank=True,
        on_delete=models.SET_NULL,
        related_name='employees',
        verbose_name="Phòng ban",
    )
    position = models.CharField(max_length=100, blank=True, verbose_name="Chức vụ")
    status = models.CharField(
        max_length=20,
        choices=STATUS_CHOICES,
        default='active',
        verbose_name="Trạng thái",
    )
    start_date = models.DateField(null=True, blank=True, verbose_name="Ngày vào làm")
    end_date = models.DateField(
        null=True, blank=True, verbose_name="Ngày nghỉ việc"
    )
    basic_salary = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Lương cơ bản (VNĐ)"
    )
    avatar = models.ImageField(
        upload_to='avatars/', null=True, blank=True, verbose_name="Ảnh đại diện"
    )
    notes = models.TextField(blank=True, verbose_name="Ghi chú")
    created_at = models.DateTimeField(auto_now_add=True)
    updated_at = models.DateTimeField(auto_now=True)

    class Meta:
        verbose_name = "Nhân viên"
        verbose_name_plural = "Nhân viên"
        ordering = ['employee_id']

    def __str__(self):
        return f"{self.employee_id} - {self.full_name}"

    @property
    def age(self):
        if self.date_of_birth:
            from django.utils import timezone
            today = timezone.now().date()
            return (
                today.year
                - self.date_of_birth.year
                - (
                    (today.month, today.day)
                    < (self.date_of_birth.month, self.date_of_birth.day)
                )
            )
        return None
