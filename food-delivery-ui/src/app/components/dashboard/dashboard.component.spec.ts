import { TestBed } from '@angular/core/testing';
import { DashboardComponent } from './dashboard.component';

describe('DashboardComponent', () => {
  let component: DashboardComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardComponent]
    }).compileComponents();

    const fixture = TestBed.createComponent(DashboardComponent);
    component = fixture.componentInstance;
  });

  it('formats revenue values as currency', () => {
    component.summary = {
      totalOrders: 3,
      placedOrders: 1,
      preparingOrders: 1,
      outForDeliveryOrders: 0,
      deliveredOrders: 1,
      cancelledOrders: 0,
      totalRevenue: 42.5
    };

    expect(component.getDisplayValue('totalRevenue', component.summary)).toBe('$42.50');
  });

  it('renders simple numeric values without currency formatting', () => {
    component.summary = {
      totalOrders: 3,
      placedOrders: 1,
      preparingOrders: 1,
      outForDeliveryOrders: 0,
      deliveredOrders: 1,
      cancelledOrders: 0,
      totalRevenue: 42.5
    };

    expect(component.getDisplayValue('totalOrders', component.summary)).toBe('3');
  });
});
