/**
 * SMS Seed Menus — Dynamic System Navigation
 * ==========================================
 * Auto-generated from backend controllers in `BE/src/API/Controllers/`.
 * Each entry maps to a backend resource and frontend route.
 *
 * Permissions are derived from `[Authorize(Roles = "...")]` attributes.
 * If no role restriction is specified, the menu is visible to all authenticated users.
 */

import { NavGroup, NavItem } from './navigation.config';

export interface SeedMenuItem {
  id: string;
  /** i18n key used by the sidebar renderer, e.g. `sidebar.items.academicYears` */
  labelKey: string;
  titleAr: string;
  titleEn: string;
  path: string;
  icon: string;
  module: string;
  parent?: string;
  order: number;
  permissions: string[];
  children?: SeedMenuItem[];
  apiEndpoint: string;
  httpMethods: string[];
}

export interface SeedMenuGroup {
  id: string;
  labelKey: string;
  titleAr: string;
  titleEn: string;
  icon: string;
  module: string;
  order: number;
  children: SeedMenuItem[];
}

export const SMS_SEED_MENUS: SeedMenuGroup[] = [
  // ─── Module 1: Authentication & Tenant Management ─────────────────────
  {
    id: 'auth',
    labelKey: 'sidebar.groups.auth',
    titleAr: 'المصادقة والمستأجرين',
    titleEn: 'Authentication & Tenants',
    icon: 'shield-check',
    module: 'Auth',
    order: 1,
    children: [
      {
        id: 'auth.login',
        labelKey: 'sidebar.items.authLogin',
        titleAr: 'تسجيل الدخول',
        titleEn: 'Login',
        path: '/login',
        icon: 'log-in',
        module: 'Auth',
        order: 1,
        permissions: [],
        apiEndpoint: '/api/v1/auth/login',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.register',
        labelKey: 'sidebar.items.authRegister',
        titleAr: 'تسجيل مستخدم جديد',
        titleEn: 'Register New User',
        path: '/register',
        icon: 'user-plus',
        module: 'Auth',
        order: 2,
        permissions: [],
        apiEndpoint: '/api/v1/auth/register',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.register-organization',
        labelKey: 'sidebar.items.authRegisterOrganization',
        titleAr: 'تسجيل مؤسسة جديدة',
        titleEn: 'Register New Organization',
        path: '/register-organization',
        icon: 'building-2',
        module: 'Auth',
        order: 3,
        permissions: [],
        apiEndpoint: '/api/v1/auth/register-institution',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.tenant-selector',
        labelKey: 'sidebar.items.authTenantSelector',
        titleAr: 'اختيار المؤسسة',
        titleEn: 'Tenant Selector',
        path: '/auth/select-tenant',
        icon: 'layers',
        module: 'Auth',
        order: 4,
        permissions: [],
        apiEndpoint: '/api/v1/auth/select-tenant',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.switch-tenant',
        labelKey: 'sidebar.items.authSwitchTenant',
        titleAr: 'تبديل المؤسسة',
        titleEn: 'Switch Tenant',
        path: '/auth/switch-tenant',
        icon: 'repeat',
        module: 'Auth',
        order: 5,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '/api/v1/auth/switch-tenant',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.link-code',
        labelKey: 'sidebar.items.authLinkCode',
        titleAr: 'ربط كود المستخدم',
        titleEn: 'Link User Code',
        path: '/auth/link-code',
        icon: 'link',
        module: 'Auth',
        order: 6,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '/api/v1/auth/link-code',
        httpMethods: ['POST'],
      },
      {
        id: 'auth.refresh',
        labelKey: 'sidebar.items.authRefresh',
        titleAr: 'تحديث الرمز',
        titleEn: 'Refresh Token',
        path: '/auth/refresh',
        icon: 'refresh-cw',
        module: 'Auth',
        order: 7,
        permissions: [],
        apiEndpoint: '/api/v1/auth/refresh',
        httpMethods: ['POST'],
      },
    ],
  },

  // ─── Module 2: Academic Setup & Configuration ─────────────────────────
  {
    id: 'academic-setup',
    labelKey: 'sidebar.groups.academicSetup',
    titleAr: 'إعدادات السنة الدراسية والنظام',
    titleEn: 'Academic Year & Setup',
    icon: 'calendar',
    module: 'AcademicSetup',
    order: 2,
    children: [
      {
        id: 'academic-years',
        labelKey: 'sidebar.items.academicYears',
        titleAr: 'إدارة السنوات الدراسية',
        titleEn: 'Academic Years Management',
        path: '/academic-years',
        icon: 'calendar',
        module: 'AcademicSetup',
        order: 1,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/academic-years',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE', 'POST (set-current)'],
      },
      {
        id: 'terms',
        labelKey: 'sidebar.items.termsSemesters',
        titleAr: 'إدارة الفصول الدراسية',
        titleEn: 'Terms / Semesters Management',
        path: '/terms',
        icon: 'layers',
        module: 'AcademicSetup',
        order: 2,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/terms',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'grade-stages',
        labelKey: 'sidebar.items.gradeStages',
        titleAr: 'المراحل الدراسية',
        titleEn: 'Grade Stages',
        path: '/grade-stages',
        icon: 'building-2',
        module: 'AcademicSetup',
        order: 3,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/grade-stages',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'grade-levels',
        labelKey: 'sidebar.items.gradeLevels',
        titleAr: 'الصفوف الدراسية',
        titleEn: 'Grade Levels',
        path: '/grade-levels',
        icon: 'list-ordered',
        module: 'AcademicSetup',
        order: 4,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/grade-levels',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'class-sections',
        labelKey: 'sidebar.items.classSections',
        titleAr: 'الفصول والشعب',
        titleEn: 'Classes & Sections',
        path: '/class-sections',
        icon: 'layout-grid',
        module: 'AcademicSetup',
        order: 5,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '/api/v1/tenants/{tenantId}/class-sections',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'system-config',
        labelKey: 'sidebar.items.systemConfig',
        titleAr: 'إعدادات النظام الأساسية',
        titleEn: 'Core System Configurations',
        path: '/system-config',
        icon: 'settings',
        module: 'AcademicSetup',
        order: 6,
        permissions: ['Admin'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 3: Admission & Students ──────────────────────────────────
  {
    id: 'admission-students',
    labelKey: 'sidebar.groups.admissionStudents',
    titleAr: 'القبول والطلاب',
    titleEn: 'Admission & Students',
    icon: 'graduation-cap',
    module: 'Admission',
    order: 3,
    children: [
      {
        id: 'admission-applications',
        labelKey: 'sidebar.items.admissionApplications',
        titleAr: 'طلبات القبول',
        titleEn: 'Admission Applications',
        path: '/admission-applications',
        icon: 'file-text',
        module: 'Admission',
        order: 1,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '/api/v1/tenants/{tenantId}/admission-applications',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'students',
        labelKey: 'sidebar.items.students',
        titleAr: 'الطلاب',
        titleEn: 'Students',
        path: '/students',
        icon: 'users',
        module: 'Admission',
        order: 2,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '/api/v1/tenants/{tenantId}/students',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'parents',
        labelKey: 'sidebar.items.parents',
        titleAr: 'أولياء الأمور',
        titleEn: 'Parents',
        path: '/parents',
        icon: 'user',
        module: 'Admission',
        order: 3,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '/api/v1/tenants/{tenantId}/parents',
        httpMethods: ['GET', 'POST', 'PUT', 'DELETE'],
      },
      {
        id: 'parent-student-links',
        labelKey: 'sidebar.items.parentStudentLinks',
        titleAr: 'ربط أولياء الأمور بالطلاب',
        titleEn: 'Parent-Student Links',
        path: '/parent-student-links',
        icon: 'link',
        module: 'Admission',
        order: 4,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/tenants/{tenantId}/parent-student-links',
        httpMethods: ['GET', 'POST', 'DELETE'],
      },
    ],
  },

  // ─── Module 4: Scheduling & Attendance ───────────────────────────────
  {
    id: 'scheduling-attendance',
    labelKey: 'sidebar.groups.schedulingAttendance',
    titleAr: 'الجدولة والحضور',
    titleEn: 'Scheduling & Attendance',
    icon: 'calendar-check',
    module: 'Scheduling',
    order: 4,
    children: [
      {
        id: 'attendance',
        labelKey: 'sidebar.items.attendance',
        titleAr: 'الحضور والغياب',
        titleEn: 'Attendance',
        path: '/attendance',
        icon: 'clock',
        module: 'Scheduling',
        order: 1,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 5: Grading & Assessments ─────────────────────────────────
  {
    id: 'grading',
    labelKey: 'sidebar.groups.grading',
    titleAr: 'الدرجات والتقييم',
    titleEn: 'Grading & Assessments',
    icon: 'award',
    module: 'Grading',
    order: 5,
    children: [
      {
        id: 'grades',
        labelKey: 'sidebar.items.grades',
        titleAr: 'الدرجات',
        titleEn: 'Grades',
        path: '/grades',
        icon: 'award',
        module: 'Grading',
        order: 1,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '',
        httpMethods: [],
      },
      {
        id: 'report-cards',
        labelKey: 'sidebar.items.reportCards',
        titleAr: 'شهادات الدرجات',
        titleEn: 'Report Cards',
        path: '/report-cards',
        icon: 'file-text',
        module: 'Grading',
        order: 2,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 6: Fees & Billing ────────────────────────────────────────
  {
    id: 'finance',
    labelKey: 'sidebar.groups.finance',
    titleAr: 'الرسوم والمالية',
    titleEn: 'Fees & Billing',
    icon: 'wallet',
    module: 'Finance',
    order: 6,
    children: [
      {
        id: 'fees',
        labelKey: 'sidebar.items.fees',
        titleAr: 'الرسوم والمالية',
        titleEn: 'Fees & Billing',
        path: '/fees',
        icon: 'credit-card',
        module: 'Finance',
        order: 1,
        permissions: ['Admin', 'Finance'],
        apiEndpoint: '',
        httpMethods: [],
      },
      {
        id: 'invoices',
        labelKey: 'sidebar.items.invoices',
        titleAr: 'الفواتير',
        titleEn: 'Invoices',
        path: '/invoices',
        icon: 'receipt',
        module: 'Finance',
        order: 2,
        permissions: ['Admin', 'Finance', 'Parent'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 7: Communications & Notifications ────────────────────────
  {
    id: 'communications',
    labelKey: 'sidebar.groups.communications',
    titleAr: 'الاتصالات والإشعارات',
    titleEn: 'Communications & Notifications',
    icon: 'bell',
    module: 'Communications',
    order: 7,
    children: [
      {
        id: 'announcements',
        labelKey: 'sidebar.items.announcements',
        titleAr: 'الإعلانات',
        titleEn: 'Announcements',
        path: '/announcements',
        icon: 'megaphone',
        module: 'Communications',
        order: 1,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '',
        httpMethods: [],
      },
      {
        id: 'notifications',
        labelKey: 'sidebar.items.notifications',
        titleAr: 'الإشعارات',
        titleEn: 'Notifications',
        path: '/notifications',
        icon: 'bell',
        module: 'Communications',
        order: 2,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 8: Reports & Analytics ───────────────────────────────────
  {
    id: 'reports',
    labelKey: 'sidebar.groups.reports',
    titleAr: 'التقارير والتحليلات',
    titleEn: 'Reports & Analytics',
    icon: 'chart-bar',
    module: 'Reports',
    order: 8,
    children: [
      {
        id: 'reports',
        labelKey: 'sidebar.items.reports',
        titleAr: 'التقارير',
        titleEn: 'Reports',
        path: '/reports',
        icon: 'bar-chart-3',
        module: 'Reports',
        order: 1,
        permissions: ['Admin', 'Teacher'],
        apiEndpoint: '',
        httpMethods: [],
      },
      {
        id: 'dashboard',
        labelKey: 'sidebar.items.dashboard',
        titleAr: 'لوحة التحكم',
        titleEn: 'Dashboard',
        path: '/dashboard',
        icon: 'layout-dashboard',
        module: 'Reports',
        order: 2,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '',
        httpMethods: [],
      },
    ],
  },

  // ─── Module 9: User & Profile ────────────────────────────────────────
  {
    id: 'user-profile',
    labelKey: 'sidebar.groups.userProfile',
    titleAr: 'الملف الشخصي والمستخدم',
    titleEn: 'User & Profile',
    icon: 'user',
    module: 'Profile',
    order: 9,
    children: [
      {
        id: 'profile',
        labelKey: 'sidebar.items.profile',
        titleAr: 'ملفي الشخصي',
        titleEn: 'My Profile',
        path: '/profile',
        icon: 'user',
        module: 'Profile',
        order: 1,
        permissions: ['Admin', 'Teacher', 'Student', 'Parent'],
        apiEndpoint: '',
        httpMethods: [],
      },
      {
        id: 'tenant-users',
        labelKey: 'sidebar.items.tenantUsers',
        titleAr: 'مستخدمو المؤسسة',
        titleEn: 'Tenant Users',
        path: '/tenant-users',
        icon: 'users',
        module: 'Profile',
        order: 2,
        permissions: ['Admin'],
        apiEndpoint: '/api/v1/tenants/{tenantId}',
        httpMethods: ['POST (users)', 'POST (codes)'],
      },
    ],
  },
];

/**
 * Flat list of all menu items (flattened from groups).
 * Useful for permission lookups and quick navigation.
 */
export function flattenMenuItems(groups: SeedMenuGroup[]): SeedMenuItem[] {
  const result: SeedMenuItem[] = [];
  for (const group of groups) {
    for (const item of group.children) {
      result.push(item);
    }
  }
  return result;
}

/**
 * Get all menu items for a specific role.
 */
export function getMenuItemsForRole(
  groups: SeedMenuGroup[],
  role: string,
): SeedMenuItem[] {
  const all = flattenMenuItems(groups);
  return all.filter(
    (item) => item.permissions.length === 0 || item.permissions.includes(role),
  );
}

/**
 * Get all menu items for a specific module.
 */
export function getMenuItemsByModule(
  groups: SeedMenuGroup[],
  module: string,
): SeedMenuItem[] {
  const all = flattenMenuItems(groups);
  return all.filter((item) => item.module === module);
}

/**
 * Convert the seed menu groups into the sidebar navigation model,
 * filtered by the active user's role.
 *
 * The public/auth flow groups are excluded from the app sidebar.
 */
export function toNavGroupsForRole(
  groups: SeedMenuGroup[],
  role: string | null,
): NavGroup[] {
  const activeRole = role ?? '';
  const navGroups: NavGroup[] = [];

  const sorted = [...groups].sort((a, b) => a.order - b.order);
  for (const group of sorted) {
    // Public-flow groups (login / register / tenant selection) are not app navigation.
    if (group.module === 'Auth') continue;

    const items: NavItem[] = [];
    const visibleChildren = group.children.filter(
      (child) =>
        child.permissions.length === 0 || child.permissions.includes(activeRole),
    );
    for (const child of visibleChildren) {
      items.push({
        labelKey: child.labelKey,
        icon: child.icon,
        route: child.path,
        exact: child.id.includes('.'),
      });
    }

    if (items.length > 0) {
      navGroups.push({ labelKey: group.labelKey, items });
    }
  }

  return navGroups;
}
