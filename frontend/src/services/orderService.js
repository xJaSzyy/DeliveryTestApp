const API_URL = 'http://localhost:5000';

export async function getCities() {
    const response = await fetch(`${API_URL}/city`);

    if (!response.ok) {
        throw new Error('Не удалось получить список городов');
    }

    return response.json();
}

export async function getOrders() {
    const response = await fetch(`${API_URL}/order`);

    if (!response.ok) {
        throw new Error('Не удалось получить список заказов');
    }

    return response.json();
}

export async function getOrderById(id) {
    const response = await fetch(`${API_URL}/order/${id}`);

    if (!response.ok) {
        throw new Error('Не удалось получить заказ');
    }

    return response.json();
}

export async function createOrder(order) {
    const response = await fetch(`${API_URL}/order`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(order),
    });

    if (!response.ok) {
        const message = await response.text();

        throw new Error(
            message || 'Не удалось создать заказ'
        );
    }

    return response.json();
}