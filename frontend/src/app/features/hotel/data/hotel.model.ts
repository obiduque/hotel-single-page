export class Hotel{
    id: number | null = null;
    nombre: string | null = null;
    ciudad: string | null = null;
    pais: string | null = null;
    direccion: string | null = null;
    telefono: string | null = null;
    email: string | null = null;
    calificacion:number | null = null;
    precioNoche: number | null = null;
    descripcion: string | null = null;
    activo: boolean= false;
    createdAt: Date | null = null;
    updatedAt: Date | null = null;
    imagen: string | null = null;
    imagenTipo: string | null = null;
}