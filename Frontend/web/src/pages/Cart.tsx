import { Link, useNavigate } from 'react-router-dom';
import { getCart, updateQuantity, removeFromCart, getSubtotal } from '../utils/cart';
import { useMemo, useSyncExternalStore } from 'react';
import type { CartItem } from '../types/cart';

function useCartStore() {
	// Simple subscription to storage events to re-render when other tabs update
	return useSyncExternalStore(
		(cb) => {
			// Listen for both the cross-tab "storage" event and a local
			// "cart" event we dispatch when we update localStorage in the
			// same tab.
			const onStorage = () => cb();
			window.addEventListener('storage', onStorage);
			window.addEventListener('cart', onStorage);
			return () => {
				window.removeEventListener('storage', onStorage);
				window.removeEventListener('cart', onStorage);
			};
		},
		() => JSON.stringify(getCart()),
		() => JSON.stringify(getCart()),
	);
}

export default function Cart() {
	const cartJson = useCartStore();
	const cart = useMemo(() => JSON.parse(cartJson) as CartItem[], [cartJson]);
	const navigate = useNavigate();

	const subtotal = getSubtotal(cart);

	if (!cart.length) {
		return (
			<div>
				<p>Your cart is empty.</p>
				<Link to="/">Go shopping</Link>
			</div>
		);
	}

	return (
		<div style={{ display: 'grid', gap: 12 }}>
			{cart.map((item: CartItem) => (
				<div key={item.productId} style={{ display: 'flex', gap: 12, alignItems: 'center' }}>
					<div style={{ flex: 1 }}>
						<strong>{item.name}</strong>
						<div>{item.price.toFixed(2)} kr</div>
					</div>
					<input
						type="number"
						min={1}
						value={item.quantity}
						onChange={(e) => updateQuantity(item.productId, Number(e.target.value))}
						style={{ width: 64 }}
					/>
					<button onClick={() => removeFromCart(item.productId)}>Remove</button>
				</div>
			))}
			<hr />
			<div>
				Subtotal: <strong>{subtotal.toFixed(2)} kr</strong>
			</div>
			<button onClick={() => navigate('/checkout')}>Checkout</button>
		</div>
	);
}


