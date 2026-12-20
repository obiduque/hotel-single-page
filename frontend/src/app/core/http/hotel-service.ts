import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { catchError, Observable, throwError, map } from 'rxjs';
import { Hotel } from '../../features/hotel/data/hotel.model';
import { environment } from '../../../environments/environment';
import { Response } from '../../shared/Response';

@Injectable({ providedIn: 'root' })
export class HotelService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}`;

  buscarHoteles(nombre: string, calificacionMinima: number): Observable<Hotel[]> {
    let params = new HttpParams();

    if (nombre.trim()) {
      params = params.set('nombre', nombre.trim());
    }
    if (calificacionMinima > 0) {
      params = params.set('calificacion', calificacionMinima);
    }

    return this.http.get<{data:Hotel[]}>(this.apiUrl, { params }).pipe(
      map(res=>res.data)
    );
  }

  crearHotel(request: Hotel){
    return this.http.post<{data:Response}>(this.apiUrl, request).pipe(
      map(res=>res)
    );
  }

  actualizarHotel(request: Hotel){
    return this.http.put<{data:Response}>(this.apiUrl, request).pipe(
      map(res=>res)
    );
  }

  private handleError(error: any) {
      console.error('Ocurrió un error en la petición HTTP:', error);
      return throwError(() => new Error('Error en la comunicación con el servidor. Intente más tarde.'));
  }
}