import React, { useEffect, useState } from 'react';
import { useOrderStore } from './store/orderStore';
import { api } from './services/api';
import OrderList from './components/OrderList';
import OrderTracker from './components/OrderTracker';

const App: React.FC = () => {
  const { orders, setOrders, selectedOrder } = useOrderStore();
  const [showCreateForm, setShowCreateForm] = useState(false);
  const [newOrder, setNewOrder] = useState({ orderNumber: '', description: '' });

  useEffect(() => {
    loadOrders();
  }, []);

  const loadOrders = async () => {
    try {
      const data = await api.fetchOrders();
      setOrders(data);
    } catch (error) {
      console.error('Failed to load orders:', error);
    }
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createOrder(newOrder);
      setNewOrder({ orderNumber: '', description: '' });
      setShowCreateForm(false);
      loadOrders();
    } catch (error) {
      console.error('Failed to create order:', error);
    }
  };

  return (
    <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif' }}>
      <header>
        <h1>Order Tracking System</h1>
      </header>
      
      <main>
        {selectedOrder ? (
          <OrderTracker orderId={selectedOrder.id} />
        ) : (
          <>
            <div style={{ marginBottom: '20px' }}>
              <button 
                onClick={() => setShowCreateForm(!showCreateForm)}
                style={{
                  padding: '10px 20px',
                  backgroundColor: '#007bff',
                  color: 'white',
                  border: 'none',
                  borderRadius: '5px',
                  cursor: 'pointer'
                }}
              >
                {showCreateForm ? 'Cancel' : 'Create New Order'}
              </button>
            </div>

            {showCreateForm && (
              <form onSubmit={handleCreateOrder} style={{ marginBottom: '20px' }}>
                <input
                  type="text"
                  placeholder="Order Number"
                  value={newOrder.orderNumber}
                  onChange={(e) => setNewOrder({ ...newOrder, orderNumber: e.target.value })}
                  required
                  style={{ marginRight: '10px', padding: '5px' }}
                />
                <input
                  type="text"
                  placeholder="Description"
                  value={newOrder.description}
                  onChange={(e) => setNewOrder({ ...newOrder, description: e.target.value })}
                  required
                  style={{ marginRight: '10px', padding: '5px' }}
                />
                <button 
                  type="submit"
                  style={{
                    padding: '5px 15px',
                    backgroundColor: '#28a745',
                    color: 'white',
                    border: 'none',
                    borderRadius: '5px',
                    cursor: 'pointer'
                  }}
                >
                  Create Order
                </button>
              </form>
            )}

            <OrderList />
          </>
        )}
      </main>
    </div>
  );
};

export default App;