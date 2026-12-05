export interface User { id: number; email: string; firstName: string; lastName: string; phone: string; role: 'User' | 'Admin' }
export interface Category { id: number; name: string; productCount: number }
export interface Product {
  id: number; name: string; description: string; brand: string; price: number; stock: number; image: string;
  sizes: string[]; colors: string[]; characteristics: string; rating: number; reviewsCount: number;
  isPopular: boolean; categoryId: number; categoryName: string;
}
export interface Paged<T> { items: T[]; total: number; page: number; pageSize: number }
export type OrderStatus = 'New' | 'Processing' | 'Shipping' | 'Completed' | 'Cancelled';
export interface OrderItem { productId: number | null; productName: string; unitPrice: number; quantity: number; size: string | null; color: string | null }
export interface Order {
  id: number; createdAt: string; status: OrderStatus; firstName: string; lastName: string; phone: string; email: string;
  deliveryMethod: string; city: string; address: string; paymentMethod: string; deliveryCost: number; total: number; items: OrderItem[];
}
export interface AdminUser { id: number; email: string; firstName: string; lastName: string; phone: string; role: string; createdAt: string; ordersCount: number }
export interface Stats {
  ordersCount: number; revenue: number; usersCount: number; productsCount: number; itemsSold: number;
  last7Days: { date: string; orders: number; revenue: number }[]; recentOrders: Order[];
}
export interface CartItem { productId: number; name: string; price: number; image: string; size: string | null; color: string | null; quantity: number; stock: number }

export const STATUS_LABELS: Record<OrderStatus, string> = {
  New: 'Нове', Processing: 'В обробці', Shipping: 'Доставляється', Completed: 'Завершено', Cancelled: 'Скасовано'
};
export const STATUSES = Object.keys(STATUS_LABELS) as OrderStatus[];

// Має збігатися зі значеннями в OrdersController.cs
export const DELIVERY = [
  { id: 'nova', label: 'Нова пошта — відділення', cost: 80 },
  { id: 'courier', label: "Кур'єрська доставка", cost: 150 },
  { id: 'pickup', label: 'Самовивіз із магазину', cost: 0 }
];
export const PAYMENT = [
  { id: 'card', label: 'Оплата карткою' },
  { id: 'cod', label: 'Післяплата' }
];

export const money = (n: number) => n.toLocaleString('uk-UA') + ' ₴';
export const fmtDate = (s: string) => new Date(s).toLocaleDateString('uk-UA');
export const emailRe = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
export const phoneRe = /^\+?[0-9\s()-]{10,18}$/;
