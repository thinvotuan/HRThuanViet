from django.contrib import admin
from .models import LeaveType, LeaveRequest


@admin.register(LeaveType)
class LeaveTypeAdmin(admin.ModelAdmin):
    list_display = ['name', 'annual_days', 'is_paid']
    search_fields = ['name']


@admin.register(LeaveRequest)
class LeaveRequestAdmin(admin.ModelAdmin):
    list_display = [
        'employee', 'leave_type', 'start_date', 'end_date',
        'total_days', 'status', 'approved_by',
    ]
    list_filter = ['status', 'leave_type', 'start_date']
    search_fields = ['employee__full_name', 'employee__employee_id']
    ordering = ['-created_at']
    readonly_fields = ['created_at', 'updated_at']
