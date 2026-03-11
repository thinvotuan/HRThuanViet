from django.test import TestCase
from .models import Department


class DepartmentModelTest(TestCase):
    def setUp(self):
        self.dept = Department.objects.create(
            name="Phòng Nhân sự",
            code="HR",
            description="Quản lý nhân sự",
        )

    def test_str(self):
        self.assertEqual(str(self.dept), "HR - Phòng Nhân sự")

    def test_unique_code(self):
        from django.db import IntegrityError
        with self.assertRaises(IntegrityError):
            Department.objects.create(name="Duplicate", code="HR")

    def test_unique_name(self):
        from django.db import IntegrityError
        with self.assertRaises(IntegrityError):
            Department.objects.create(name="Phòng Nhân sự", code="HR2")
