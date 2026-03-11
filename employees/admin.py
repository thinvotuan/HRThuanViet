from django.contrib import admin
from .models import Employee


@admin.register(Employee)
class EmployeeAdmin(admin.ModelAdmin):
    list_display = [
        'employee_id', 'full_name', 'company', 'department',
        'position', 'status', 'start_date',
    ]
    list_filter = ['company', 'status', 'department', 'gender']
    search_fields = ['employee_id', 'full_name', 'email', 'phone', 'id_number']
    ordering = ['employee_id']
    readonly_fields = ['created_at', 'updated_at']
    fieldsets = [
        ('Thông tin cá nhân', {
            'fields': [
                'employee_id', 'full_name', 'date_of_birth', 'gender',
                'id_number', 'phone', 'email', 'address', 'avatar',
            ]
        }),
        ('Thông tin công việc', {
            'fields': [
                'company', 'department', 'position', 'status',
                'start_date', 'end_date', 'basic_salary',
            ]
        }),
        ('Khác', {
            'fields': ['notes', 'created_at', 'updated_at'],
            'classes': ['collapse'],
        }),
    ]
