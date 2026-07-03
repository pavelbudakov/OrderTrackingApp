import { create } from 'zustand';

export interface Order {
  id: string;
  orderNumber: string;
  description: string;
  status: string;
  createdAt: string;
  updatedAt: string;
}

interface OrderStore {
  orders: Order[];
  selectedOrder: Order | null;
  setOrders: (orders: Order[]) => void;
  addOrder: (order: Order) => void;
  updateOrderStatus: (id: string, status: string, updatedAt: string) => void;
  setSelectedOrder: (order: Order | null) => void;
}

export const useOrderStore = create<OrderStore>((set) => ({
  orders: [],
  selectedOrder: null,
  setOrders: (orders) => set({ orders }),
  addOrder: (order) => set((state) => ({ orders: [...state.orders, order] })),
  updateOrderStatus: (id, status, updatedAt) =>
    set((state) => ({
      orders: state.orders.map((o) =>
        o.id === id ? { ...o, status, updatedAt } : o
      ),
      selectedOrder:
        state.selectedOrder?.id === id
          ? { ...state.selectedOrder, status, updatedAt }
          : state.selectedOrder,
    })),
  setSelectedOrder: (order) => set({ selectedOrder: order }),
}));