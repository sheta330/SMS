const fs = require('fs');

// Read English file
let enContent = fs.readFileSync('C:/Users/DELL/source/repos/SMS/FE/public/assets/i18n/en.json', 'utf8');
enContent = enContent.replace(/^\uFEFF/, '');
let enJson = JSON.parse(enContent);

// Proper Arabic translations for all English keys
const arabicTranslations = {
  "common": {
    "save": "حفظ",
    "cancel": "إلغاء",
    "delete": "حذف",
    "edit": "تعديل",
    "search": "بحث",
    "loading": "جاري التحميل...",
    "error": "خطأ",
    "next": "التالي",
    "back": "عودة",
    "submitting": "جاري الإرسال...",
    "goToDashboard": "انتقل إلى لوحة القيادة",
    "dashboard": "لوحة القيادة",
    "profile": "الملف الشخصي",
    "language": "اللغة",
    "addNew": "إضافة جديدة",
    "showing": "عرض",
    "to": "إلى",
    "of": "من",
    "records": "سجلات",
    "perPage": "في الصفحة",
    "prev": "سابق",
    "noRecords": "لا توجد سجلات",
    "actions": "إجراءات",
    "active": "نشط",
    "inactive": "غير نشط",
    "close": "إغلاق",
    "remove": "إزالة",
    "selectPlaceholder": "حدد..."
  },
  "app": {
    "title": "نظام إدارة الطلاب - SMS"
  },
  "auth": {
    "login": "تسجيل الدخول",
    "register": "التسجيل",
    "registerNew": "تسجيل مستخدم جديد",
    "registerOrganization": "تسجيل منظمة",
    "registerSuccess": "تم التسجيل بنجاح",
    "backToLogin": "عودة إلى تسجيل الدخول",
    "email": "البريد الإلكتروني",
    "password": "كلمة المرور",
    "fullName": "الاسم الكامل",
    "phoneNumber": "رقم الهاتف",
    "role": "الدور",
    "roleTeacher": "معلم",
    "roleStudent": "طالب",
    "roleParent": "ولي الأمر",
    "selectTenant": "حدد المستأجر",
    "switchTenant": "التبديل للمستأجر"
  },
  "organizations": {
    "createTitle": "إنشاء منظمة",
    "steps": {
      "organizationDetails": "تفاصيل المنظمة",
      "adminDetails": "تفاصيل المسؤول"
    },
    "fields": {
      "institutionName": "اسم المؤسسة",
      "slug": "المعرف (حروف رقمية وشرطات فقط)",
      "slugHint": "مثال: my-school",
      "adminFullName": "اسم المسؤول الكامل",
      "adminEmail": "بريد المسؤول الإلكتروني",
      "adminPassword": "كلمة مرور المسؤول"
    },
    "actions": {
      "createOrganization": "إنشاء منظمة"
    },
    "success": {
      "title": "منظمة مُنشأة",
      "message": "تم إنشاء المنظمة بنجاح."
    },
    "errors": {
      "required": "هذا الحقل مطلوب",
      "maxLength": "الحد الأقصى للطول 200 حرف",
      "invalidSlug": "المعرف يجب أن يكون حروفاً رقمية وشرطات فقط (مثال: my-school)",
      "invalidEmail": "تنسيق البريد الإلكتروني غير صالح"
    }
  },
  "sidebar": {
    "groups": {
      "auth": "الأuthentication & Tenants",
      "academicSetup": "ال Setup الأكاديمي",
      "admissionStudents": "قبول والطلبة",
      "finance": "المالية",
      "communications": "التواصل",
      "reports": "التقارير",
      "userProfile": "ملف المستخدم"
    },
    "items": {
      "authLogin": "تسجيل الدخول",
      "dashboard": "لوحة القيادة",
      "profile": "الملف الشخصي",
      "login": "تسجيل الدخول",
      "register": "التسجيل",
      "registerOrganization": "تسجيل منظمة",
      "academicYears": "السنوات الأكاديمية",
      "termsSemesters": "الفصول الدرامية",
      "classroomsGrades": "الصفوف والدرجات",
      "systemConfig": "إعدادات النظام الأساسية",
      "systemSettings": "الإعدادات الأساسية",
      "students": "الطلبة",
      "attendance": "الحضور",
      "fees": "الرسوم",
      "staff": "الموظفون",
      "reports": "التقارير",
      "systemSettings": "إعدادات النظام"
    }
  },
  "system": {
    "title": "نظام إدارة الطلاب - SMS"
  }
};

const fixedContent = JSON.stringify(arabicTranslations, null, 2) + '\n';
fs.writeFileSync('C:/Users/DELL/source/repos/SMS/FE/public/assets/i18n/ar.json', fixedContent, 'utf8');
console.log('Arabic JSON file recreated successfully!');