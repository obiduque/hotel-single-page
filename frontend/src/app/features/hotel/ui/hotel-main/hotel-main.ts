import { Component, computed, inject, signal } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { HotelService } from '../../../../core/http/hotel-service';
import { Hotel } from '../../data/hotel.model';
import { HotelCard } from '../hotel-card/hotel-card';
import { HotelFilters, FiltroHotel } from '../hotel-filters/hotel-filters';

@Component({
  selector: 'app-hotel-main',
  styleUrl: './hotel-main.css',
  templateUrl: './hotel-main.html',
  imports: [
    ReactiveFormsModule,
    HotelFilters,
    HotelCard
  ]
})
export class HotelMain {
  private hotelService = inject(HotelService);
  protected readonly title = signal('sp-hotel');
  public hoteles = signal<Hotel[]>([]);
  filtroActual = signal<FiltroHotel>({
    nombre: '',
    calificacionMinima: 0.0
  });

  ngOnInit(): void {
    this.obtenerHoteles();
  }

  obtenerHoteles(nombre?:string, calificacion?:number){
    this.hotelService.buscarHoteles(nombre ?? '',calificacion ?? 0).subscribe({
      next: (datos:Hotel[]) => {
        this.hoteles.set(datos);
      },
      error: (err:string) => {
        console.error('Error al cargar hoteles', err);
      }
    });
  }

  hotelesFiltrados = computed(() => {
    const { nombre, calificacionMinima } = this.filtroActual();
    const texto = nombre.toLowerCase().trim();
    return this.hoteles().filter(hotel => {
      const calificacion = hotel.calificacion ?? 0;
      if (texto !== '' && !hotel.nombre?.toLowerCase().includes(texto)) {
        return false;
      }
      if (calificacionMinima > 0 &&  calificacion < calificacionMinima) {
        return false;
      }
      return true;
    });
  });

  filtrar(nuevoFiltro: FiltroHotel): void {
    this.filtroActual.set(nuevoFiltro);
    this.obtenerHoteles(nuevoFiltro.nombre, nuevoFiltro.calificacionMinima);
  }
  
}
