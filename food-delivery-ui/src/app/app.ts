import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { OrderFormComponent } from './components/order-form/order-form.component';
import { OrderListComponent } from './components/order-list/order-list.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { OrderService } from './services/order.service';
import { CreateOrderRequest, Order, OrderSummary, UpdateOrderRequest, UpdateOrderStatusRequest } from './models/order.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DashboardComponent, OrderListComponent, OrderFormComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit {
  orders: Order[] = [];
  summary: OrderSummary | null = null;
  selectedOrder: Order | null = null;
  loading = false;
  errorMessage = '';
  searchControl = new FormControl('');
  statusControl = new FormControl('');

  constructor(private readonly orderService: OrderService) {}

  ngOnInit(): void {
    this.loadOrders();
    this.loadSummary();
    this.searchControl.valueChanges.subscribe(() => this.searchOrders());
    this.statusControl.valueChanges.subscribe(() => this.searchOrders());
  }

  loadOrders(): void {
    this.loading = true;
    this.errorMessage = '';
    this.orderService.getAll().subscribe({
      next: (orders) => {
        this.orders = orders;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load orders from the API.';
        this.loading = false;
      }
    });
  }

  loadSummary(): void {
    this.orderService.getSummary().subscribe({
      next: (summary) => (this.summary = summary),
      error: () => (this.errorMessage = 'Unable to load dashboard summary.')
    });
  }

  searchOrders(): void {
    const customerName = this.searchControl.value?.trim() || '';
    const status = this.statusControl.value || '';
    this.loading = true;
    this.orderService.search(customerName, status).subscribe({
      next: (orders) => {
        this.orders = orders;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Search failed.';
        this.loading = false;
      }
    });
  }

  onSave(order: CreateOrderRequest | UpdateOrderRequest): void {
    if (this.selectedOrder) {
      this.updateOrder(this.selectedOrder.id, order as UpdateOrderRequest);
      return;
    }

    this.createOrder(order as CreateOrderRequest);
  }

  createOrder(order: CreateOrderRequest): void {
    this.loading = true;
    this.orderService.create(order).subscribe({
      next: () => {
        this.loadOrders();
        this.loadSummary();
        this.selectedOrder = null;
      },
      error: () => {
        this.errorMessage = 'Unable to create the order.';
        this.loading = false;
      }
    });
  }

  updateOrder(id: number, order: UpdateOrderRequest): void {
    this.loading = true;
    this.orderService.update(id, order).subscribe({
      next: () => {
        this.loadOrders();
        this.loadSummary();
        this.selectedOrder = null;
      },
      error: () => {
        this.errorMessage = 'Unable to update the order.';
        this.loading = false;
      }
    });
  }

  onEdit(order: Order): void {
    this.selectedOrder = order;
  }

  onDelete(id: number): void {
    this.loading = true;
    this.orderService.delete(id).subscribe({
      next: () => {
        this.loadOrders();
        this.loadSummary();
      },
      error: () => {
        this.errorMessage = 'Unable to delete the order.';
        this.loading = false;
      }
    });
  }

  onUpdateStatus(event: { id: number; status: string }): void {
    const payload: UpdateOrderStatusRequest = { status: event.status };
    this.orderService.updateStatus(event.id, payload).subscribe({
      next: () => {
        this.loadOrders();
        this.loadSummary();
      },
      error: () => {
        this.errorMessage = 'Unable to update the order status.';
      }
    });
  }

  onCancel(): void {
    this.selectedOrder = null;
  }
}
