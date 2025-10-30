import httpClient from './http';
import type { DiscountValidationResponse } from '../types/dto';

export async function validateDiscountCode(code: string, subtotal: number): Promise<DiscountValidationResponse> {
	try {
		const { data } = await httpClient.post<DiscountValidationResponse>(
			`/api/Discounts/validate?code=${encodeURIComponent(code)}&subtotal=${subtotal}`
		);
		return data;
	} catch (error: unknown) {
		if (error && typeof error === 'object' && 'response' in error) {
			const axiosError = error as { response?: { data?: { error?: string } } };
			return {
				valid: false,
				discountAmount: 0,
				code: '',
				error: axiosError.response?.data?.error || 'Invalid discount code'
			};
		}
		return {
			valid: false,
			discountAmount: 0,
			code: '',
			error: 'Failed to validate discount code'
		};
	}
}
