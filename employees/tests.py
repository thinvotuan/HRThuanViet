from decimal import Decimal
from django.test import TestCase
from departments.models import Department
from .models import Employee


class EmployeeModelTest(TestCase):
    def setUp(self):
        self.dept = Department.objects.create(name="Phòng Kỹ thuật", code="IT")
        self.employee = Employee.objects.create(
            employee_id="TV001",
            full_name="Nguyễn Văn An",
            company="thuanviet",
            department=self.dept,
            position="Kỹ sư phần mềm",
            basic_salary=Decimal("15000000"),
        )

    def test_str(self):
        self.assertEqual(str(self.employee), "TV001 - Nguyễn Văn An")

    def test_default_status(self):
        self.assertEqual(self.employee.status, "active")

    def test_age_without_dob(self):
        self.assertIsNone(self.employee.age)

    def test_age_with_dob(self):
        from datetime import date
        self.employee.date_of_birth = date(1990, 1, 1)
        self.employee.save()
        self.assertIsNotNone(self.employee.age)
        self.assertGreater(self.employee.age, 0)

    def test_company_choices(self):
        tvc_employee = Employee.objects.create(
            employee_id="TVC001",
            full_name="Trần Thị Bình",
            company="tvc",
        )
        self.assertEqual(tvc_employee.company, "tvc")
