import { CommonModule } from '@angular/common';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { OrderSummary } from '../../models/order.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent {
  @Input() summary: OrderSummary | null = null;
  @Input() loading = false;
  @Output() refresh = new EventEmitter<void>();

  readonly statusLabels = [
    { key: 'totalOrders', label: 'Total Orders' },
    { key: 'placedOrders', label: 'Placed' },
    { key: 'preparingOrders', label: 'Preparing' },
    { key: 'outForDeliveryOrders', label: 'Out For Delivery' },
    { key: 'deliveredOrders', label: 'Delivered' },
    { key: 'cancelledOrders', label: 'Cancelled' },
    { key: 'totalRevenue', label: 'Revenue' }
  ];

  getValue(key: keyof OrderSummary): number {
    return this.summary?.[key] ?? 0;
  }

  getDisplayValue(key: string, summary: OrderSummary | null = this.summary): string {
    const summaryKey = key as keyof OrderSummary;
    const value = summary?.[summaryKey] ?? 0;

    if (key === 'totalRevenue') {
      return `$${Number(value).toFixed(2)}`;
    }

    return String(value);
  }
}
