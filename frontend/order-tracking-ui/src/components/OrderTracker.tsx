import React, { useEffect } from 'react';
import { useOrderStore } from '../store/orderStore';
import { api } from '../services/api';

interface OrderTrackerProps {
  orderId: string;
}

const OrderTracker: React.FC<OrderTrackerProps> = ({ orderId }) => {
  const { selectedOrder, updateOrderStatus, setSelectedOrder } = useOrderStore();

  useEffect(() => {
    const eventSource = new EventSource(`http://localhost:5000/api/orders/${orderId}/stream`);

    eventSource.onmessage = (event) => {
      const data = JSON.parse(event.data);
      updateOrderStatus(orderId, data.status, data.updatedAt);
    };

    eventSource.onerror = () => {
      console.error('SSE connection error');
    };

    return () => {
      eventSource.close();
    };
  }, [orderId, updateOrderStatus]);

  const handleStatusChange = async (newStatus: string) => {
    try {
      await api.updateOrderStatus(orderId, { status: newStatus });
    } catch (error) {
      console.error('Failed to update status:', error);
    }
  };

  if (!selectedOrder) {
    return <div>Loading...</div>;
  }

  const statusSteps = ['Created', 'Shipped', 'Delivered'];
  const currentIndex = statusSteps.indexOf(selectedOrder.status);

  return (
    <div>
      <button 
        onClick={() => setSelectedOrder(null)}
        style={{
          padding: '5px 10px',
          marginBottom: '20px',
          backgroundColor: '#6c757d',
          color: 'white',
          border: 'none',
          borderRadius: '5px',
          cursor: 'pointer'
        }}
      >
        Back to Orders
      </button>
      
      <h2>Order: {selectedOrder.orderNumber}</h2>
      <p>{selectedOrder.description}</p>
      
      <div style={{ marginBottom: '20px' }}>
        <select 
          value={selectedOrder.status}
          onChange={(e) => handleStatusChange(e.target.value)}
          style={{ padding: '5px' }}
        >
          <option value="Created">Created</option>
          <option value="Shipped">Shipped</option>
          <option value="Delivered">Delivered</option>
          <option value="Cancelled">Cancelled</option>
        </select>
      </div>

      <div style={{ display: 'flex', gap: '20px', marginBottom: '20px' }}>
        {statusSteps.map((status, index) => (
          <div
            key={status}
            style={{
              textAlign: 'center',
              opacity: index <= currentIndex && selectedOrder.status !== 'Cancelled' ? 1 : 0.3
            }}
          >
            <div style={{
              width: '40px',
              height: '40px',
              borderRadius: '50%',
              backgroundColor: index <= currentIndex && selectedOrder.status !== 'Cancelled' ? '#28a745' : '#ddd',
              color: 'white',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              margin: '0 auto'
            }}>
              {index + 1}
            </div>
            <div style={{ marginTop: '5px' }}>{status}</div>
          </div>
        ))}
        {selectedOrder.status === 'Cancelled' && (
          <div style={{ textAlign: 'center' }}>
            <div style={{
              width: '40px',
              height: '40px',
              borderRadius: '50%',
              backgroundColor: '#dc3545',
              color: 'white',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              margin: '0 auto'
            }}>
              ✕
            </div>
            <div style={{ marginTop: '5px' }}>Cancelled</div>
          </div>
        )}
      </div>

      <div>
        <p>Created: {new Date(selectedOrder.createdAt).toLocaleString()}</p>
        <p>Last Updated: {new Date(selectedOrder.updatedAt).toLocaleString()}</p>
      </div>
    </div>
  );
};

export default OrderTracker;