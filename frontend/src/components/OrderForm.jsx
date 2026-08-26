import { useState } from 'react';
import { createOrder } from '../services/orderService';

function OrderForm({ cities, onCreated, onCancel }) {
    const [form, setForm] = useState({
        senderCityId: '',
        senderAddress: '',
        recipientCityId: '',
        recipientAddress: '',
        loadWeight: '',
        loadPickupDate: '',
    });

    const [error, setError] = useState('');

    function handleChange(event) {
        const { name, value } = event.target;

        setForm(prev => ({
            ...prev,
            [name]: value,
        }));
    }

    async function handleSubmit(event) {
        event.preventDefault();
        setError('');

        try {
            const order = await createOrder({
                senderCityId: Number(form.senderCityId),
                senderAddress: form.senderAddress,
                recipientCityId: Number(form.recipientCityId),
                recipientAddress: form.recipientAddress,
                loadWeight: Number(form.loadWeight),
                loadPickupDate: form.loadPickupDate,
            });

            onCreated(order);
        } catch (error) {
            setError(error.message);
        }
    }

    return (
        <div className="form-container">
            <h2>Новый заказ</h2>

            {error && (
                <div className="error">
                    {error}
                </div>
            )}

            <form onSubmit={handleSubmit}>
                <label>
                    Город отправителя

                    <select
                        name="senderCityId"
                        value={form.senderCityId}
                        onChange={handleChange}
                        required
                    >
                        <option value="">
                            Выберите город
                        </option>

                        {cities.map(city => (
                            <option
                                key={city.id}
                                value={city.id}
                            >
                                {city.name}
                            </option>
                        ))}
                    </select>
                </label>

                <label>
                    Адрес отправителя

                    <input
                        type="text"
                        name="senderAddress"
                        value={form.senderAddress}
                        onChange={handleChange}
                        placeholder="Введите адрес"
                        required
                    />
                </label>

                <label>
                    Город получателя

                    <select
                        name="recipientCityId"
                        value={form.recipientCityId}
                        onChange={handleChange}
                        required
                    >
                        <option value="">
                            Выберите город
                        </option>

                        {cities.map(city => (
                            <option
                                key={city.id}
                                value={city.id}
                            >
                                {city.name}
                            </option>
                        ))}
                    </select>
                </label>

                <label>
                    Адрес получателя

                    <input
                        type="text"
                        name="recipientAddress"
                        value={form.recipientAddress}
                        onChange={handleChange}
                        placeholder="Введите адрес"
                        required
                    />
                </label>

                <label>
                    Вес груза

                    <input
                        type="number"
                        name="loadWeight"
                        value={form.loadWeight}
                        onChange={handleChange}
                        min="0.01"
                        step="0.01"
                        placeholder="кг"
                        required
                    />
                </label>

                <label>
                    Дата забора груза

                    <input
                        className="date-input"
                        type="datetime-local"
                        name="loadPickupDate"
                        value={form.loadPickupDate}
                        onChange={handleChange}
                        required
                    />
                </label>

                <div className="buttons">
                    <button
                        type="submit"
                        className="button button-primary"
                    >
                        Создать заказ
                    </button>

                    <button
                        type="button"
                        className="button button-secondary"
                        onClick={onCancel}
                    >
                        Отмена
                    </button>
                </div>
            </form>
        </div>
    );
}

export default OrderForm;