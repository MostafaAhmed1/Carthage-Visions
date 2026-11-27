import { useQuery } from '@tanstack/react-query'
import ordersApi from '../api/orders'
import { useAuthStore } from '../stores/authStore'

/**
 * Order history is always read from the server. Payment state comes from the
 * embedded OrderDto.Payment/PaymentStatus — never from the stubbed payments list.
 */
export function useOrdersQuery() {
  const userId = useAuthStore((state) => state.user?.id)

  return useQuery({
    queryKey: ['orders', 'user', userId],
    queryFn: () => ordersApi.getUserOrders(userId),
    enabled: Boolean(userId),
    retry: 1,
    select: (orders) => [...(orders || [])].sort((a, b) => new Date(b.createdAt) - new Date(a.createdAt)),
  })
}

export default useOrdersQuery
