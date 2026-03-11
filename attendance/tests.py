from datetime import date, time
from django.test import TestCase
from employees.models import Employee
from .models import AttendanceRecord


class AttendanceModelTest(TestCase):
    def setUp(self):
        self.employee = Employee.objects.create(
            employee_id="TV003",
            full_name="Phạm Thị Dung",
        )

    def test_str(self):
        record = AttendanceRecord.objects.create(
            employee=self.employee,
            date=date(2024, 7, 15),
            status='present',
        )
        self.assertIn("TV003 - Phạm Thị Dung", str(record))
        self.assertIn("2024-07-15", str(record))

    def test_work_hours_calculated_on_save(self):
        record = AttendanceRecord.objects.create(
            employee=self.employee,
            date=date(2024, 7, 16),
            check_in=time(8, 0),
            check_out=time(17, 0),
            status='present',
        )
        self.assertEqual(float(record.work_hours), 9.0)

    def test_unique_employee_date(self):
        from django.db import IntegrityError
        AttendanceRecord.objects.create(
            employee=self.employee,
            date=date(2024, 7, 17),
            status='present',
        )
        with self.assertRaises(IntegrityError):
            AttendanceRecord.objects.create(
                employee=self.employee,
                date=date(2024, 7, 17),
                status='absent',
            )
