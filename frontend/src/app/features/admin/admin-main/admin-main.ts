import { Component, inject, signal } from '@angular/core';
import { HotelService } from '../../../core/http/hotel-service';
import { Hotel } from '../../hotel/data/hotel.model';
import { HotelList } from '../hotel-list/hotel-list';
import { HotelCard } from '../hotel-card/hotel-card';
import { HotelForm } from '../hotel-form/hotel-form';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  imports: [HotelList,HotelCard,HotelForm,DialogModule,ToastModule],
  selector: 'app-admin-main',
  styleUrl: './admin-main.css',
  templateUrl: './admin-main.html',
})
export class AdminMain {
  private hotelService = inject(HotelService);
  
  public hoteles = signal<Hotel[]>([]);
  mostrarModal = signal(false);
  actualizacion = signal(false);

  ngOnInit(): void {
    this.obtenerHoteles();
  }

  obtenerHoteles(){
    this.hotelService.buscarHoteles('', 0).subscribe({
      next: (datos:Hotel[]) => {
        this.hoteles.set(datos);
      },
      error: (err:string) => {
        console.error('Error al cargar hoteles', err);
      }
    });
  }

  showForm() {
    this.mostrarModal.set(true);
  }

  hideForm() {
    this.obtenerHoteles();
    this.mostrarModal.set(false);
  }
}
