from decimal import Decimal
from django.test import TestCase
from employees.models import Employee
from .models import PayrollRecord


class PayrollModelTest(TestCase):
    def setUp(self):
        self.employee = Employee.objects.create(
            employee_id="TV004",
            full_name="Hoàng Văn Em",
            basic_salary=Decimal("15000000"),
        )

    def test_str(self):
        record = PayrollRecord.objects.create(
            employee=self.employee,
            month=7,
            year=2024,
            basic_salary=Decimal("15000000"),
        )
        self.assertEqual(str(record), "TV004 - Hoàng Văn Em - 07/2024")

    def test_calculate(self):
        record = PayrollRecord(
            employee=self.employee,
            month=8,
            year=2024,
            basic_salary=Decimal("15000000"),
            allowance=Decimal("2000000"),
            overtime_pay=Decimal("500000"),
            bonus=Decimal("1000000"),
            social_insurance=Decimal("1050000"),
            health_insurance=Decimal("225000"),
            unemployment_insurance=Decimal("150000"),
            personal_income_tax=Decimal("500000"),
        )
        record.calculate()
        self.assertEqual(record.gross_salary, Decimal("18500000"))
        self.assertEqual(record.total_deductions, Decimal("1925000"))
        self.assertEqual(record.net_salary, Decimal("16575000"))
        self.assertEqual(record.status, "calculated")

    def test_unique_employee_month_year(self):
        from django.db import IntegrityError
        PayrollRecord.objects.create(
            employee=self.employee, month=9, year=2024
        )
        with self.assertRaises(IntegrityError):
            PayrollRecord.objects.create(
                employee=self.employee, month=9, year=2024
            )
