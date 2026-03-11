from django.db import models


class AttendanceRecord(models.Model):
    STATUS_CHOICES = [
        ('present', 'Có mặt'),
        ('absent', 'Vắng mặt'),
        ('late', 'Đi trễ'),
        ('early_leave', 'Về sớm'),
        ('leave', 'Nghỉ phép'),
        ('holiday', 'Ngày lễ'),
        ('remote', 'Làm từ xa'),
    ]

    employee = models.ForeignKey(
        'employees.Employee',
        on_delete=models.CASCADE,
        related_name='attendance_records',
        verbose_name="Nhân viên",
    )
    date = models.DateField(verbose_name="Ngày")
    check_in = models.TimeField(null=True, blank=True, verbose_name="Giờ vào")
    check_out = models.TimeField(null=True, blank=True, verbose_name="Giờ ra")
    status = models.CharField(
        max_length=20,
        choices=STATUS_CHOICES,
        default='present',
        verbose_name="Trạng thái",
    )
    work_hours = models.DecimalField(
        max_digits=4,
        decimal_places=2,
        null=True,
        blank=True,
        verbose_name="Số giờ làm việc",
    )
    overtime_hours = models.DecimalField(
        max_digits=4,
        decimal_places=2,
        default=0,
        verbose_name="Số giờ tăng ca",
    )
    notes = models.TextField(blank=True, verbose_name="Ghi chú")
    created_at = models.DateTimeField(auto_now_add=True)
    updated_at = models.DateTimeField(auto_now=True)

    class Meta:
        verbose_name = "Chấm công"
        verbose_name_plural = "Chấm công"
        ordering = ['-date', 'employee']
        unique_together = [['employee', 'date']]

    def __str__(self):
        return f"{self.employee} - {self.date} ({self.get_status_display()})"

    def save(self, *args, **kwargs):
        if self.check_in and self.check_out:
            from datetime import datetime, date
            check_in_dt = datetime.combine(date.today(), self.check_in)
            check_out_dt = datetime.combine(date.today(), self.check_out)
            delta = check_out_dt - check_in_dt
            if delta.total_seconds() > 0:
                self.work_hours = round(delta.total_seconds() / 3600, 2)
        super().save(*args, **kwargs)
