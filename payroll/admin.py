from django.contrib import admin
from .models import PayrollRecord


@admin.register(PayrollRecord)
class PayrollRecordAdmin(admin.ModelAdmin):
    list_display = [
        'employee', 'month', 'year', 'basic_salary',
        'gross_salary', 'net_salary', 'status',
    ]
    list_filter = ['status', 'year', 'month']
    search_fields = ['employee__full_name', 'employee__employee_id']
    ordering = ['-year', '-month', 'employee']
    readonly_fields = ['created_at', 'updated_at']
    fieldsets = [
        ('Thông tin', {
            'fields': ['employee', 'month', 'year', 'working_days', 'overtime_hours']
        }),
        ('Thu nhập', {
            'fields': [
                'basic_salary', 'allowance', 'overtime_pay', 'bonus', 'gross_salary'
            ]
        }),
        ('Khấu trừ', {
            'fields': [
                'social_insurance', 'health_insurance', 'unemployment_insurance',
                'personal_income_tax', 'other_deductions', 'total_deductions',
            ]
        }),
        ('Kết quả', {
            'fields': ['net_salary', 'status', 'notes', 'created_at', 'updated_at']
        }),
    ]
