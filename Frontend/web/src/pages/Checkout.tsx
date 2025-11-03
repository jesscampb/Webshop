import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { clearCart, getCart, getSubtotal } from '../utils/cart';
import { createOrder } from '../api/orders';
import { validateDiscountCode } from '../api/discounts';

export default function Checkout() {
	const navigate = useNavigate();
	const [customerName, setCustomerName] = useState('');
	const [customerEmail, setCustomerEmail] = useState('');
	const [discountCode, setDiscountCode] = useState('');
	const [discountAmount, setDiscountAmount] = useState(0);
	const [discountError, setDiscountError] = useState('');
	const [validatingDiscount, setValidatingDiscount] = useState(false);
	const [submitting, setSubmitting] = useState(false);

	async function handleApplyDiscount() {
		if (!discountCode.trim()) return;
		setValidatingDiscount(true);
		setDiscountError('');
		try {
			const result = await validateDiscountCode(discountCode, subtotal);
			if (result.valid) {
				setDiscountAmount(result.discountAmount);
			} else {
				setDiscountError(result.error || 'Invalid code');
				setDiscountAmount(0);
			}
		} catch {
			setDiscountError('Failed to validate code');
			setDiscountAmount(0);
		} finally {
			setValidatingDiscount(false);
		}
	}

	async function onSubmit(e: React.FormEvent) {
		e.preventDefault();
		setSubmitting(true);
		const cart = getCart();
		try {
			const order = await createOrder({
				customerName,
				customerEmail,
				items: cart.map((c) => ({ productId: c.productId, quantity: c.quantity })),
				discountCode: discountCode.trim() || undefined,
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
		} catch (error) {
			console.error('Order submission failed', error);
			// Error is handled - user stays on checkout page to retry
		} finally {
			setSubmitting(false);
		}
	}

	const subtotal = getSubtotal();
	const total = subtotal - discountAmount;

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
			
			<div style={{ display: 'grid', gap: 8, marginTop: 12 }}>
				<label>
					Discount Code (optional)
					<div style={{ display: 'flex', gap: 8 }}>
						<input 
							value={discountCode} 
							onChange={(e) => setDiscountCode(e.target.value.toUpperCase())} 
							placeholder="WELCOME10"
							style={{ flex: 1 }}
						/>
						<button 
							type="button" 
							onClick={handleApplyDiscount}
							disabled={validatingDiscount || !discountCode.trim()}
						>
							Apply
						</button>
					</div>
				</label>
				{discountError && <div style={{ color: 'red', fontSize: '0.9em' }}>{discountError}</div>}
				{discountAmount > 0 && (
					<div style={{ color: 'green', fontSize: '0.9em' }}>
						Discount applied: -{discountAmount.toFixed(2)} kr
					</div>
				)}
			</div>

			<div style={{ marginTop: 12 }}>
				<div>Subtotal: <strong>{subtotal.toFixed(2)} kr</strong></div>
				{discountAmount > 0 && (
					<div style={{ color: 'green' }}>Discount: <strong>-{discountAmount.toFixed(2)} kr</strong></div>
				)}
				<div style={{ fontSize: '1.2em', marginTop: 8 }}>
					Total: <strong>{total.toFixed(2)} kr</strong>
				</div>
			</div>
			
			<button type="submit" disabled={submitting || subtotal <= 0}>
				{submitting ? 'Processing...' : 'Place order'}
			</button>
		</form>
	);
}


