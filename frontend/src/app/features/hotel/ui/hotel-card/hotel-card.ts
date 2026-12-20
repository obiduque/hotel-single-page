import { Component, input } from '@angular/core';
import { Hotel } from '../../data/hotel.model';
import { CurrencyPipe } from '@angular/common';

@Component({
  imports: [CurrencyPipe],
  standalone: true,
  selector: 'app-hotel-card',
  styleUrl: './hotel-card.css',
  templateUrl: './hotel-card.html',
})
export class HotelCard {
  hotelInfo = input<Hotel>();
}
