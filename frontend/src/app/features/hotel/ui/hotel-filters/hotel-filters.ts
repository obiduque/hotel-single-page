import { Component, inject, output } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule } from '@angular/forms';

export interface FiltroHotel {
  nombre: string;
  calificacionMinima: number;
}

@Component({
  standalone: true,
  selector: 'app-hotel-filters',
  styleUrl: './hotel-filters.css',
  imports: [ReactiveFormsModule],
  templateUrl: './hotel-filters.html',
})
export class HotelFilters {
  public calificaciones: { nota: number, selecto: boolean }[] = [
    { nota: 0.0, selecto: true },
    { nota: 3.0, selecto: false },
    { nota: 3.5, selecto: false },
    { nota: 4.0, selecto: false },
    { nota: 4.5, selecto: false }];

  cambioFiltro = output<FiltroHotel>();
  private fb = inject(NonNullableFormBuilder);
  filtroForm = this.fb.group({
    busqueda: [''],
    calificacion: [0]
  });

  filtrar(): void {
    this.emitirValores();
  }

  setCalificacion(nota: number): void {
    this.actualizarSelecto(nota);
    this.emitirValores();
  }

  private actualizarSelecto(notaBuscada: number): void {
    this.calificaciones = this.calificaciones.map(item => ({
      ...item,
      selecto: item.nota === notaBuscada
    }));
  }

  private emitirValores(): void {
    const calificacionActiva = this.calificaciones.find(c => c.selecto)?.nota ?? 0.0;
    this.cambioFiltro.emit({
      nombre: this.filtroForm.controls.busqueda.value.trim(),
      calificacionMinima: calificacionActiva
    });
  }
}
