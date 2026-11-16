import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';

import { AuthService } from '../features/auth/services/auth.service';
import { AuthStore } from '../store/auth.store';

let isRefreshing = false;
let refreshSubscriber: ((token: string | null) => void) | null = null;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authStore = inject(AuthStore);
  const authService = inject(AuthService);

  const token = authStore.accessToken();
  const tenantId = authStore.activeTenantId();

  let authReq = req;
  if (token && !req.url.includes('/auth/')) {
    authReq = authReq.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
        ...(tenantId ? { 'X-Tenant-Id': tenantId } : {}),
      },
    });
  } else if (tenantId && !req.url.includes('/auth/')) {
    authReq = authReq.clone({ setHeaders: { 'X-Tenant-Id': tenantId } });
  }

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !req.url.includes('/auth/refresh') && !req.url.includes('/auth/login')) {
        if (!isRefreshing) {
          isRefreshing = true;
          const rt = authStore.refreshToken();
          if (!rt) {
            authStore.logout();
            isRefreshing = false;
            return throwError(() => error);
          }
          return authService.refresh(rt).pipe(
            switchMap((res) => {
              isRefreshing = false;
              const data = res.data;
              authStore.updateTokens(data.accessToken, data.refreshToken);
              // retry original request with new token
              const retryReq = req.clone({
                setHeaders: {
                  Authorization: `Bearer ${data.accessToken}`,
                  ...(authStore.activeTenantId() ? { 'X-Tenant-Id': authStore.activeTenantId()! } : {}),
                },
              });
              return next(retryReq);
            }),
            catchError((refreshError) => {
              isRefreshing = false;
              authStore.logout();
              return throwError(() => refreshError);
            }),
          );
        }
      }
      if (error.status === 403) {
        // Access denied; surface to caller
      }
      return throwError(() => error);
    }),
  );
};