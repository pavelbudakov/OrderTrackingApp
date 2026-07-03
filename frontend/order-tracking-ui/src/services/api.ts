import axios from 'axios';
import { Order } from '../store/orderStore';

const API_BASE_URL = process.env.REACT_APP_API_URL || 'http://localhost:5000';

const axiosInstance = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const api = {
  fetchOrders: async (): Promise<Order[]> => {
    const response = await axiosInstance.get('/api/orders');
    return response.data;
  },

  createOrder: async (request: { orderNumber: string; description: string }): Promise<Order> => {
    const response = await axiosInstance.post('/api/orders', request);
    return response.data;
  },

  updateOrderStatus: async (orderId: string, request: { status: string }): Promise<Order> => {
    const response = await axiosInstance.put(`/api/orders/${orderId}/status`, request);
    return response.data;
  },
};