// Các hàm gọi API backend C#
// Gọi qua proxy của Vite (xem vite.config.js), nên chạy được cả ở máy local lẫn Codespaces
const BASE_URL = '/api/products'

async function request(url, options = {}) {
  const res = await fetch(url, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  })
  if (!res.ok) {
    const body = await res.json().catch(() => ({}))
    throw new Error(body.message || `Lỗi ${res.status}`)
  }
  return res.status === 204 ? null : res.json()
}

export const productApi = {
  getAll: () => request(BASE_URL),
  create: (product) => request(BASE_URL, { method: 'POST', body: JSON.stringify(product) }),
  update: (id, product) => request(`${BASE_URL}/${id}`, { method: 'PUT', body: JSON.stringify(product) }),
  remove: (id) => request(`${BASE_URL}/${id}`, { method: 'DELETE' }),
}
