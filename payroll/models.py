from django.db import models


class PayrollRecord(models.Model):
    STATUS_CHOICES = [
        ('draft', 'Nháp'),
        ('calculated', 'Đã tính'),
        ('approved', 'Đã duyệt'),
        ('paid', 'Đã trả lương'),
    ]

    employee = models.ForeignKey(
        'employees.Employee',
        on_delete=models.CASCADE,
        related_name='payroll_records',
        verbose_name="Nhân viên",
    )
    month = models.PositiveSmallIntegerField(verbose_name="Tháng")
    year = models.PositiveSmallIntegerField(verbose_name="Năm")

    # Work summary
    working_days = models.DecimalField(
        max_digits=4, decimal_places=1, default=0, verbose_name="Số ngày công"
    )
    overtime_hours = models.DecimalField(
        max_digits=6, decimal_places=2, default=0, verbose_name="Giờ tăng ca"
    )

    # Earnings
    basic_salary = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Lương cơ bản"
    )
    allowance = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Phụ cấp"
    )
    overtime_pay = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Lương tăng ca"
    )
    bonus = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Thưởng"
    )
    gross_salary = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Tổng thu nhập"
    )

    # Deductions
    social_insurance = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="BHXH"
    )
    health_insurance = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="BHYT"
    )
    unemployment_insurance = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="BHTN"
    )
    personal_income_tax = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Thuế TNCN"
    )
    other_deductions = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Khấu trừ khác"
    )
    total_deductions = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Tổng khấu trừ"
    )

    net_salary = models.DecimalField(
        max_digits=15, decimal_places=0, default=0, verbose_name="Lương thực nhận"
    )
    status = models.CharField(
        max_length=20,
        choices=STATUS_CHOICES,
        default='draft',
        verbose_name="Trạng thái",
    )
    notes = models.TextField(blank=True, verbose_name="Ghi chú")
    created_at = models.DateTimeField(auto_now_add=True)
    updated_at = models.DateTimeField(auto_now=True)

    class Meta:
        verbose_name = "Bảng lương"
        verbose_name_plural = "Bảng lương"
        ordering = ['-year', '-month', 'employee']
        unique_together = [['employee', 'month', 'year']]

    def __str__(self):
        return f"{self.employee} - {self.month:02d}/{self.year}"

    def calculate(self):
        """Calculate gross and net salary."""
        self.gross_salary = (
            self.basic_salary
            + self.allowance
            + self.overtime_pay
            + self.bonus
        )
        self.total_deductions = (
            self.social_insurance
            + self.health_insurance
            + self.unemployment_insurance
            + self.personal_income_tax
            + self.other_deductions
        )
        self.net_salary = self.gross_salary - self.total_deductions
        self.status = 'calculated'
