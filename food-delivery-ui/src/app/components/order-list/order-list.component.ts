import { CommonModule, CurrencyPipe, DatePipe } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule],
  providers: [CurrencyPipe, DatePipe],
  templateUrl: './order-list.component.html',
  styleUrls: ['./order-list.component.scss']
})
export class OrderListComponent {
  @Input() orders: Order[] = [];
  @Input() loading = false;
  @Output() edit = new EventEmitter<Order>();
  @Output() delete = new EventEmitter<number>();
  @Output() updateStatus = new EventEmitter<{ id: number; status: string }>();

  statusOptions = ['Placed', 'Preparing', 'OutForDelivery', 'Delivered', 'Cancelled'];
}
