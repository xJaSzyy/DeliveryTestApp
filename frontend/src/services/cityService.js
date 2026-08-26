import { API_URL } from './config';

export async function getCities() {
    const response = await fetch(`${API_URL}/city`);

    if (!response.ok) {
        throw new Error('Не удалось получить список городов');
    }

    return response.json();
}