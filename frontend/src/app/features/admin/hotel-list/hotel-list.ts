import { Component, inject, input, signal } from '@angular/core';
import { Hotel } from '../../hotel/data/hotel.model';
import { TableModule } from 'primeng/table';
import { CurrencyPipe } from '@angular/common';
import { DialogModule } from 'primeng/dialog';
import { HotelForm } from '../hotel-form/hotel-form';
import { HotelService } from '../../../core/http/hotel-service';

@Component({
  imports: [TableModule, CurrencyPipe,DialogModule,HotelForm],
  selector: 'app-hotel-list',
  styleUrl: './hotel-list.css',
  templateUrl: './hotel-list.html',
})
export class HotelList {
  public encabezados:{field:string,header:string,tipo:string}[]=[
    { field: 'nombre', header: 'Hotel', tipo: 'hotel-ciudad' },
    { field: 'calificacion', header: 'Calificación', tipo: 'calificacion' },
    { field: 'precio', header: 'Precio por noche', tipo: 'moneda' },
    { field: 'estado', header: 'Estado', tipo: 'boolean' },
    { field: 'acciones', header: 'Acciones', tipo: 'acciones' }
  ];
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
