from datetime import date
from decimal import Decimal
from django.test import TestCase
from employees.models import Employee
from .models import LeaveType, LeaveRequest


class LeaveModelTest(TestCase):
    def setUp(self):
        self.employee = Employee.objects.create(
            employee_id="TV002",
            full_name="Lê Văn Cường",
        )
        self.leave_type = LeaveType.objects.create(
            name="Nghỉ phép năm",
            annual_days=12,
            is_paid=True,
        )

    def test_leave_type_str(self):
        self.assertEqual(str(self.leave_type), "Nghỉ phép năm")

    def test_leave_request_str(self):
        req = LeaveRequest.objects.create(
            employee=self.employee,
            leave_type=self.leave_type,
            start_date=date(2024, 7, 1),
            end_date=date(2024, 7, 3),
            total_days=Decimal("3"),
            reason="Nghỉ phép gia đình",
        )
        self.assertIn("TV002 - Lê Văn Cường", str(req))

    def test_default_status_pending(self):
        req = LeaveRequest.objects.create(
            employee=self.employee,
            leave_type=self.leave_type,
            start_date=date(2024, 8, 1),
            end_date=date(2024, 8, 2),
            total_days=Decimal("2"),
            reason="Test",
        )
        self.assertEqual(req.status, "pending")
