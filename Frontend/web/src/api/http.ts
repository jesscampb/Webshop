import axios, { type AxiosInstance } from 'axios';

const baseURL = import.meta.env.VITE_API_BASE_URL as string | undefined;

export const httpClient: AxiosInstance = axios.create({
	baseURL: baseURL ?? '/',
	headers: {
		'Content-Type': 'application/json',
	},
});

export default httpClient;


