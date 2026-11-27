import client from './client'

export const categoriesApi = {
  getAll: () => client.get('/Category'),
  getById: (id) => client.get(`/Category/${id}`),
  getBySlug: (slug) => client.get(`/Category/by-slug/${encodeURIComponent(slug)}`),
  getMain: () => client.get('/Category/main'),
  getMainWithProducts: (count = 4) => client.get(`/Category/mainWithProducts/${count}`),
  getSubCategories: (parentId) => client.get(`/Category/sub/${parentId}`),
}

export default categoriesApi
