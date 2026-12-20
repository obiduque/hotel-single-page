import { Component, inject, input, signal } from '@angular/core';
import { Hotel } from '../../hotel/data/hotel.model';
import { CurrencyPipe } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { ToastModule } from 'primeng/toast';
import { HotelForm } from '../hotel-form/hotel-form';
import { HotelService } from '../../../core/http/hotel-service';

@Component({
  imports: [CurrencyPipe,DialogModule,ToastModule,HotelForm],
  selector: 'app-hotel-card',
  styleUrl: './hotel-card.css',
  templateUrl: './hotel-card.html',
})
export class HotelCard {
  hotelService = inject(HotelService);
  public hoteles = input<Hotel[]>();
  hotelSeleccionado!: Hotel;
  mostrarModal = signal(false);

  showForm(hotel:Hotel) {
    this.hotelSeleccionado = hotel;
    this.mostrarModal.set(true);
  }

  hideForm() {
    this.mostrarModal.set(false);
  }

  borrarHotel(hotel:Hotel){
    hotel.activo = false;
    this.hotelService.actualizarHotel(hotel).subscribe({
      error: (err:string) => {
        console.error('Error al cargar hoteles', err);
      }
    });
  }
}
