function OrderDetails({ order, onBack }) {
    return (
        <div className="details-page">
            <button
                className="back-button"
                onClick={onBack}
            >
                ← Назад к заказам
            </button>

            <div className="details-header">
                <div>
                    <p className="label">ЗАКАЗ</p>
                    <h1>#{order.number}</h1>
                </div>
            </div>

            <div className="details-card">
                <div className="details-section">
                    <p className="label">ОТПРАВИТЕЛЬ</p>

                    <h2>{order.senderCity?.name}</h2>

                    <p>{order.senderAddress}</p>
                </div>

                <div className="details-divider" />

                <div className="details-section">
                    <p className="label">ПОЛУЧАТЕЛЬ</p>

                    <h2>{order.recipientCity?.name}</h2>

                    <p>{order.recipientAddress}</p>
                </div>

                <div className="details-divider" />

                <div className="details-info">
                    <div>
                        <span className="label">
                            ВЕС ГРУЗА
                        </span>

                        <strong>
                            {order.loadWeight} кг
                        </strong>
                    </div>

                    <div>
                        <span className="label">
                            ДАТА ЗАБОРА
                        </span>

                        <strong>
                            {new Date(
                                order.loadPickupDate
                            ).toLocaleString()}
                        </strong>
                    </div>
                </div>
            </div>
        </div>
    );
}

export default OrderDetails;