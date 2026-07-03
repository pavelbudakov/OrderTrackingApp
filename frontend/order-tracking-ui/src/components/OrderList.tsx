import React from 'react';
import { useOrderStore } from '../store/orderStore';

const OrderList: React.FC = () => {
  const { orders, setSelectedOrder } = useOrderStore();

  if (orders.length === 0) {
    return <div>No orders found</div>;
  }

  return (
    <div>
      <h2>Orders</h2>
      <table style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr style={{ backgroundColor: '#f5f5f5' }}>
            <th style={{ padding: '10px', border: '1px solid #ddd' }}>Order Number</th>
            <th style={{ padding: '10px', border: '1px solid #ddd' }}>Description</th>
            <th style={{ padding: '10px', border: '1px solid #ddd' }}>Status</th>
            <th style={{ padding: '10px', border: '1px solid #ddd' }}>Created</th>
          </tr>
        </thead>
        <tbody>
          {orders.map((order) => (
            <tr 
              key={order.id} 
              onClick={() => setSelectedOrder(order)}
              style={{ cursor: 'pointer' }}
            >
              <td style={{ padding: '10px', border: '1px solid #ddd' }}>{order.orderNumber}</td>
              <td style={{ padding: '10px', border: '1px solid #ddd' }}>{order.description}</td>
              <td style={{ padding: '10px', border: '1px solid #ddd' }}>{order.status}</td>
              <td style={{ padding: '10px', border: '1px solid #ddd' }}>
                {new Date(order.createdAt).toLocaleDateString()}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default OrderList;