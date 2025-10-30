import type { Cart, CartItem } from '../types/cart';

const CART_KEY = 'cart';

function readCart(): Cart {
	try {
		const raw = localStorage.getItem(CART_KEY);
		return raw ? (JSON.parse(raw) as Cart) : [];
	} catch {
		return [];
	}
}

function writeCart(cart: Cart): void {
	localStorage.setItem(CART_KEY, JSON.stringify(cart));
	// Notify same-tab listeners that the cart changed. The "storage" event
	// only fires for other tabs, so dispatch a custom event for the current
	// window to let components re-render when they mutate the cart.
	try {
		window.dispatchEvent(new Event('cart'));
	} catch {
		// If window is not available for some reason, ignore silently.
	}
}

export function getCart(): Cart {
	return readCart();
}

export function setCart(cart: Cart): void {
	writeCart(cart);
}

export function addToCart(item: CartItem): void {
	const cart = readCart();
	const existing = cart.find((c) => c.productId === item.productId);
	if (existing) {
		existing.quantity += item.quantity;
		writeCart([...cart]);
		return;
	}
	cart.push(item);
	writeCart(cart);
}

export function updateQuantity(productId: number, quantity: number): void {
	const cart = readCart();
	const existing = cart.find((c) => c.productId === productId);
	if (!existing) return;
	if (quantity <= 0) {
		writeCart(cart.filter((c) => c.productId !== productId));
		return;
	}
	existing.quantity = quantity;
	writeCart([...cart]);
}

export function removeFromCart(productId: number): void {
	const cart = readCart();
	writeCart(cart.filter((c) => c.productId !== productId));
}

export function clearCart(): void {
	writeCart([]);
}

export function getSubtotal(cart?: Cart): number {
	const items = cart ?? readCart();
	return items.reduce((sum, i) => sum + i.price * i.quantity, 0);
}


