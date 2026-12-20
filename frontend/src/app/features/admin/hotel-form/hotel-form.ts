import { Component, inject, input, output, signal } from '@angular/core';
import { Hotel } from '../../hotel/data/hotel.model';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { HotelService } from '../../../core/http/hotel-service';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
  imports: [ReactiveFormsModule,ToastModule],
  selector: 'app-hotel-form',
  styleUrl: './hotel-form.css',
  templateUrl: './hotel-form.html',
})
export class HotelForm {
  hotel = input<Hotel>();
  private fb = inject(FormBuilder);
  private hotelService = inject(HotelService);
  private messageService = inject(MessageService);

  cerrar = output<void>();
  hotelGuardado = output<Hotel>();

  imagenPreview = signal<string | null>(null);
  errorImagen = signal<string | null>(null);
  guardando = signal<boolean>(false);
  errorServidor = signal<string | null>(null);

  fileType: string = "";

   hotelForm = this.fb.nonNullable.group({
    nombre: ['', [Validators.required]],
    ciudad: ['', [Validators.required]],
    pais: ['', [Validators.required]],
    direccion: [''],
    telefono: [''],
    email: ['', [Validators.email]],
    calificacion: [0, [Validators.min(0), Validators.max(5), Validators.pattern(/^\d(\.\d)?$/)]],
    precioNoche: [0, [Validators.min(0)]],
    descripcion: [''],
    activo: [true]
  });

  ngOnInit(): void {
    const h = this.hotel();
    if (h && h.id) {
      this.hotelForm.patchValue({
        nombre: h.nombre ?? '',
        ciudad: h.ciudad ?? '',
        pais: h.pais ?? '',
        direccion: h.direccion ?? '',
        telefono: h.telefono ?? '',
        email: h.email ?? '',
        calificacion: h.calificacion ?? 0,
        precioNoche: h.precioNoche ?? 0,
        descripcion: h.descripcion ?? '',
        activo: h.activo
      });

      if (h.imagen) {
        this.imagenPreview.set(h.imagenTipo+','+h.imagen);
      }
    }
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];
    this.errorImagen.set(null);

    const formatosPermitidos = ['image/jpeg', 'image/png', 'image/webp'];
    if (!formatosPermitidos.includes(file.type)) {
      this.errorImagen.set('Formato inválido. Solo se permite JPG, PNG o WebP.');
      return;
    }

    if (file.size > 400 * 1024) {
      this.errorImagen.set('La imagen supera el tamaño máximo de 400 KB.');
      return;
    }

    const reader = new FileReader();
    reader.onload = () => this.imagenPreview.set(reader.result as string);
    this.fileType = file.type;
    reader.readAsDataURL(file);
  }

  crear() {
    if (this.hotelForm.invalid) {
      this.hotelForm.markAllAsDirty();
      return;
    }

    this.guardando.set(true);
    this.errorServidor.set(null);

    const valores = this.hotelForm.getRawValue();

    const infoHotel = new Hotel();
    infoHotel.id = this.hotel() ? this.hotel()?.id ?? 0 : 0;
    infoHotel.nombre = valores.nombre;
    infoHotel.ciudad = valores.ciudad;
    infoHotel.pais = valores.pais;
    infoHotel.direccion = valores.direccion || null;
    infoHotel.telefono = valores.telefono || null;
    infoHotel.email = valores.email || null;
    infoHotel.calificacion = valores.calificacion;
    infoHotel.precioNoche = valores.precioNoche;
    infoHotel.descripcion = valores.descripcion || null;
    infoHotel.activo = valores.activo;
    infoHotel.imagen = this.imagenPreview()?.split(',')[1] ?? '';
    infoHotel.imagenTipo = this.imagenPreview()?.split(',')[0] ?? '';

    if (!this.hotel()){
    this.hotelService.crearHotel(infoHotel).subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarAviso('success','Listo','Hotel creado exitosamente.');
        this.cerrar.emit();
      },
      error: (err) => {
        this.guardando.set(false);
        this.mostrarAviso('error','Oh Oh','Ocurrió un error al guardar el hotel. Intenta nuevamente.');
      }
    });
  }else{
    this.hotelService.actualizarHotel(infoHotel).subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarAviso('success','Listo','Hotel actualizado exitosamente.');
        this.cerrar.emit();
      },
      error: (err) => {
        this.guardando.set(false);
        this.mostrarAviso('error','Oh Oh','Ocurrió un error al actualizar el hotel. Intenta nuevamente.');
        this.cerrar.emit();
      }
    });
  }
  }

  mostrarAviso(sev:string,sum:string,det:string) {
    this.messageService.add({
      severity: sev, // Opciones: 'success', 'info', 'warn', 'error'
      summary: sum,
      detail: det,
      life: 3000 // Tiempo en milisegundos antes de cerrarse (3000 ms = 3 segundos)
    });
  }
}