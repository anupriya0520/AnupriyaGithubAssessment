export interface Order {
  id: number;
  customerName: string;
  customerPhone: string;
  foodItem: string;
  quantity: number;
  price: number;
  deliveryAddress: string;
  status: string;
  orderDate: string;
}

export interface OrderSummary {
  totalOrders: number;
  placedOrders: number;
  preparingOrders: number;
  outForDeliveryOrders: number;
  deliveredOrders: number;
  cancelledOrders: number;
  totalRevenue: number;
}

export interface CreateOrderRequest {
  customerName: string;
  customerPhone: string;
  foodItem: string;
  quantity: number;
  price: number;
  deliveryAddress: string;
  status: string;
}

export interface UpdateOrderRequest extends CreateOrderRequest {}

export interface UpdateOrderStatusRequest {
  status: string;
}
