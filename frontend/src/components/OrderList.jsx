function OrderList({ orders, onSelect, onCreate }) {
    return (
        <div className="orders-page">
            <div className="page-header">
                <div>
                    <h1>Заказы</h1>
                    <p className="subtitle">
                        Все созданные заказы
                    </p>
                </div>

                <button className="button button-primary" onClick={onCreate}>
                    + Новый заказ
                </button>
            </div>

            {orders.length === 0 ? (
                <div className="empty-state">
                    <p>Заказов пока нет</p>

                    <button
                        className="button button-secondary"
                        onClick={onCreate}
                    >
                        Создать первый заказ
                    </button>
                </div>
            ) : (
                <div className="order-list">
                    {orders.map(order => (
                        <button
                            key={order.id}
                            className="order-card"
                            onClick={() => onSelect(order.id)}
                        >
                            <div className="order-card-header">
                                <span className="order-number">
                                    Заказ #{order.number}
                                </span>

                                <span className="order-arrow">
                                    →
                                </span>
                            </div>

                            <div className="route">
                                <div>
                                    <span className="label">
                                        ОТКУДА
                                    </span>

                                    <strong>
                                        {order.senderCity?.name}
                                    </strong>

                                    <span className="address">
                                        {order.senderAddress}
                                    </span>
                                </div>

                                <div>
                                    <span className="label">
                                        КУДА
                                    </span>

                                    <strong>
                                        {order.recipientCity?.name}
                                    </strong>

                                    <span className="address">
                                        {order.recipientAddress}
                                    </span>
                                </div>
                            </div>

                            <div className="order-card-footer">
                                <span>
                                    Вес: <strong>{order.loadWeight} кг</strong>
                                </span>

                                <span>
                                    Забор:{' '}
                                    <strong>
                                        {new Intl.DateTimeFormat('ru-RU', {
                                            day: 'numeric',
                                            month: 'long',
                                            year: 'numeric',
                                        }).format(new Date(order.loadPickupDate))}
                                    </strong>
                                </span>
                            </div>
                        </button>
                    ))}
                </div>
            )}
        </div>
    );
}

export default OrderList;