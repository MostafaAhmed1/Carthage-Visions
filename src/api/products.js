import client from './client'

// Backend query names are pageIndex / searchTerm / categoryIds (repeated).
const listParams = (params = {}) => ({
  pageIndex: params.pageIndex ?? 1,
  pageSize: params.pageSize ?? 12,
  ...params,
})

export const productsApi = {
  getAll: (params) => client.get('/Product', { params: listParams(params) }),
  getById: (id) => client.get(`/Product/${id}`),
  getBySlug: (slug) => client.get(`/Product/by-slug/${encodeURIComponent(slug)}`),
  getByCategory: (categoryId, params) =>
    client.get(`/Product/category/${categoryId}`, { params: listParams(params) }),
  search: (searchTerm, params) =>
    client.get('/Product/search', { params: listParams({ ...params, searchTerm }) }),
  filter: (params) =>
    client.get('/Product/filter', {
      params: listParams(params),
      paramsSerializer: {
        indexes: null, // categoryIds=id1&categoryIds=id2 (not categoryIds[]=...)
      },
    }),
}

export default productsApi
