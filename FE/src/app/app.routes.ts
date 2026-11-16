import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  // Public routes (no header)
  {
    path: 'login',
    loadComponent: () => import('../features/auth/components/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    loadComponent: () => import('../features/auth/components/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'register-organization',
    loadComponent: () =>
      import('../features/organizations/components/organization-onboarding.component').then(
        (m) => m.OrganizationOnboardingComponent,
      ),
  },
  {
    path: 'auth/select-tenant',
    loadComponent: () =>
      import('../features/auth/components/tenant-selector.component').then((m) => m.TenantSelectorComponent),
  },
  // Protected routes (with authenticated layout)
  {
    path: '',
    loadComponent: () => import('./layout/auth-layout.component').then((m) => m.AuthLayoutComponent),
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('../features/dashboard/components/dashboard.component').then((m) => m.DashboardComponent),
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('../features/profile/components/profile-screen.component').then((m) => m.ProfileScreenComponent),
      },
      // Academic Year & Setup module
      {
        path: 'academic-years',
        loadComponent: () =>
          import('../features/academic-years/components/academic-years-list.component').then(
            (m) => m.AcademicYearsListComponent,
          ),
      },
      {
        path: 'terms',
        loadComponent: () =>
          import('../features/terms/components/terms-list.component').then(
            (m) => m.TermsListComponent,
          ),
      },
      {
        path: 'grade-stages',
        loadComponent: () =>
          import('../features/grade-stages/components/grade-stages-list.component').then(
            (m) => m.GradeStagesListComponent,
          ),
      },
      {
        path: 'grade-levels',
        loadComponent: () =>
          import('../features/grade-levels/components/grade-levels-list.component').then(
            (m) => m.GradeLevelsListComponent,
          ),
      },
      {
        path: 'class-sections',
        loadComponent: () =>
          import('../features/class-sections/components/class-sections-list.component').then(
            (m) => m.ClassSectionsListComponent,
          ),
      },
      {
        path: 'classrooms',
        loadComponent: () =>
          import('../features/classrooms/components/classrooms.component').then(
            (m) => m.ClassroomsComponent,
          ),
      },
      {
        path: 'system-config',
        loadComponent: () =>
          import('../features/system-config/components/system-config.component').then(
            (m) => m.SystemConfigComponent,
          ),
      },
      // Core modules
      {
        path: 'students',
        loadComponent: () =>
          import('../features/students/components/students.component').then((m) => m.StudentsComponent),
      },
      {
        path: 'attendance',
        loadComponent: () =>
          import('../features/attendance/components/attendance.component').then(
            (m) => m.AttendanceComponent,
          ),
      },
      {
        path: 'fees',
        loadComponent: () =>
          import('../features/fees/components/fees.component').then((m) => m.FeesComponent),
      },
      {
        path: 'staff',
        loadComponent: () =>
          import('../features/staff/components/staff.component').then((m) => m.StaffComponent),
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('../features/reports/components/reports.component').then((m) => m.ReportsComponent),
      },
    ],
  },
  { path: '**', redirectTo: 'login' },
];