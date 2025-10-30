import { Link } from 'react-router-dom';
import { getCart } from '../utils/cart';
import { useMemo, useSyncExternalStore } from 'react';
import type { CartItem } from '../types/cart';

function useCartStore() {
	return useSyncExternalStore(
		(cb) => {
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

export default function Navbar() {
	const cartJson = useCartStore();
	const cart = useMemo(() => JSON.parse(cartJson) as CartItem[], [cartJson]);
	const itemCount = cart.reduce((sum, i) => sum + i.quantity, 0);

	return (
		<nav style={{ 
			display: 'flex', 
			gap: 16, 
			padding: 12, 
			borderBottom: '1px solid #eee',
			position: 'sticky',
			top: 0,
			backgroundColor: 'white',
			zIndex: 100
		}}>
			<Link to="/">Home</Link>
			<Link to="/cart">Cart ({itemCount})</Link>
		</nav>
	);
}


