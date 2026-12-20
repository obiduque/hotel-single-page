import { Routes } from '@angular/router';

export const routes: Routes = [
    {
        path: '',
        loadComponent: () =>
            import('./features/hotel/ui/hotel-main/hotel-main').then(m => m.HotelMain),
    },
    {
        path: 'admin',
        loadComponent: () =>
            import('./features/admin/admin-main/admin-main').then(m => m.AdminMain),
    },
];
