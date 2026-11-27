import client from './client'

export const emailApi = {
  sendContact: (dto) => client.post('/Email/contact', dto),
}

export default emailApi
