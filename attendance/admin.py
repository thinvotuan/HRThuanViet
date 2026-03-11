from django.contrib import admin
from .models import AttendanceRecord


@admin.register(AttendanceRecord)
class AttendanceRecordAdmin(admin.ModelAdmin):
    list_display = [
        'employee', 'date', 'check_in', 'check_out',
        'work_hours', 'overtime_hours', 'status',
    ]
    list_filter = ['status', 'date']
    search_fields = ['employee__full_name', 'employee__employee_id']
    ordering = ['-date', 'employee']
    readonly_fields = ['created_at', 'updated_at', 'work_hours']
    date_hierarchy = 'date'
