import { useEffect, useState } from 'react';
import './App.css';

import OrderList from './components/OrderList';
import OrderForm from './components/OrderForm';
import OrderDetails from './components/OrderDetails';

import { getOrders, getOrderById } from './services/orderService';
import { getCities } from './services/cityService';

function App() {
    const [page, setPage] = useState('list');
    const [orders, setOrders] = useState([]);
    const [cities, setCities] = useState([]);
    const [selectedOrder, setSelectedOrder] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        loadData();
    }, []);

    async function loadData() {
        try {
            setLoading(true);

            const [ordersData, citiesData] = await Promise.all([
                getOrders(),
                getCities(),
            ]);

            setOrders(ordersData);
            setCities(citiesData);
        } catch (error) {
            setError(error.message);
        } finally {
            setLoading(false);
        }
    }

    async function handleSelectOrder(id) {
        try {
            setError('');

            const order = await getOrderById(id);

            setSelectedOrder(order);
            setPage('details');
        } catch (error) {
            setError(error.message);
        }
    }

    function handleCreated(order) {
        setOrders(prev => [...prev, order]);
        setPage('list');
    }

    if (loading) {
        return <div className="app">Загрузка...</div>;
    }

    return (
        <div className="app">
            {error && (
                <div className="error">
                    {error}
                </div>
            )}

            {page === 'list' && (
                <OrderList
                    orders={orders}
                    onSelect={handleSelectOrder}
                    onCreate={() => setPage('create')}
                />
            )}

            {page === 'create' && (
                <OrderForm
                    cities={cities}
                    onCreated={handleCreated}
                    onCancel={() => setPage('list')}
                />
            )}

            {page === 'details' && selectedOrder && (
                <OrderDetails
                    order={selectedOrder}
                    onBack={() => {
                        setSelectedOrder(null);
                        setPage('list');
                    }}
                />
            )}
        </div>
    );
}

export default App;