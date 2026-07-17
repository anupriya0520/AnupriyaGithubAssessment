import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule],
  templateUrl: './order-form.component.html',
  styleUrls: ['./order-form.component.scss']
})
export class OrderFormComponent implements OnChanges {
  @Input() selectedOrder: Order | null = null;
  @Input() loading = false;
  @Output() save = new EventEmitter<any>();
  @Output() cancel = new EventEmitter<void>();

  form: FormGroup;
  statusOptions = ['Placed', 'Preparing', 'OutForDelivery', 'Delivered', 'Cancelled'];

  constructor(private readonly fb: FormBuilder) {
    this.form = this.fb.group({
      customerName: ['', Validators.required],
      customerPhone: ['', Validators.required],
      foodItem: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      price: [0, [Validators.required, Validators.min(0.01)]],
      deliveryAddress: ['', Validators.required],
      status: ['Placed', Validators.required]
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['selectedOrder'] && this.selectedOrder) {
      this.form.patchValue(this.selectedOrder);
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.save.emit(this.form.value);
  }

  reset(): void {
    this.form.reset({
      customerName: '',
      customerPhone: '',
      foodItem: '',
      quantity: 1,
      price: 0,
      deliveryAddress: '',
      status: 'Placed'
    });
    this.cancel.emit();
  }
}
