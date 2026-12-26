import { HttpInterceptorFn } from '@angular/common/http';

const apiUrl = 'https://localhost:7216/api';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  if (!req.url.startsWith(apiUrl)) {
    return next(req);
  }

  const token = localStorage.getItem('auth_token');

  if (token) {
    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(clonedRequest);
  }

  return next(req);
};