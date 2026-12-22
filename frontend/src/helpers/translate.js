export function translate(status) {
	switch (status) {
		case 'Cancelled':
			return 'Отменен';
		case 'Closed':
			return 'Закрыт';
		case 'InProgress':
			return 'В работе';
		case 'New':
			return 'Новый';
		default:
			return status ?? '';
	}
}