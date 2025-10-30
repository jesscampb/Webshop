import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { clearCart, getCart, getSubtotal } from '../utils/cart';
import { createOrder } from '../api/orders';

export default function Checkout() {
	const navigate = useNavigate();
	const [customerName, setCustomerName] = useState('');
	const [customerEmail, setCustomerEmail] = useState('');
	const [submitting, setSubmitting] = useState(false);

	async function onSubmit(e: React.FormEvent) {
		e.preventDefault();
		setSubmitting(true);
		const cart = getCart();
		try {
			const order = await createOrder({
				customerName,
				customerEmail,
				items: cart.map((c) => ({ productId: c.productId, quantity: c.quantity })),
			});
			clearCart();
			// backend returns a confirmation object with orderId (camelCase).
			// Be tolerant and extract id from possible shapes.
			function extractOrderId(obj: unknown): number | undefined {
				if (!obj || typeof obj !== 'object') return undefined;
				const record = obj as Record<string, unknown>;
				const byOrderId = record['orderId'];
				if (typeof byOrderId === 'number') return byOrderId;
				const byOrderIdPascal = record['OrderId'];
				if (typeof byOrderIdPascal === 'number') return byOrderIdPascal;
				const byId = record['id'];
				if (typeof byId === 'number') return byId;
				return undefined;
			}

			const maybeId = extractOrderId(order);
			if (typeof maybeId !== 'number') {
				console.error('Order creation did not return an order id', order);
				// fallback: go back home
				navigate('/', { replace: true });
			} else {
				navigate(`/order/${maybeId}/confirmation`, { replace: true });
			}
		} finally {
			setSubmitting(false);
		}
	}

	const subtotal = getSubtotal();

	return (
		<form onSubmit={onSubmit} style={{ display: 'grid', gap: 12, maxWidth: 420 }}>
			<h2>Checkout</h2>
			<label>
				Name
				<input value={customerName} onChange={(e) => setCustomerName(e.target.value)} required />
			</label>
			<label>
				Email
				<input type="email" value={customerEmail} onChange={(e) => setCustomerEmail(e.target.value)} required />
			</label>
			<div>Subtotal: <strong>{subtotal.toFixed(2)} kr</strong></div>
			<button type="submit" disabled={submitting || subtotal <= 0}>Place order</button>
		</form>
	);
}


