import client from './client'

export const authApi = {
  login: (credentials) => client.post('/Auth/login', credentials),
  register: (dto) => client.post('/Auth/register', dto),
  // Backend accepts [FromBody] string for both endpoints.
  refreshToken: (refreshToken) => client.post('/Auth/refresh-token', refreshToken),
  revokeToken: (refreshToken) => client.post('/Auth/revoke-token', refreshToken),
  revokeSession: () => client.post('/Auth/session/revoke'),
  forgotPassword: (emailDto) => client.post('/Auth/forgot-password', emailDto),
  verifyResetCode: (dto) => client.post('/Auth/verify-reset-code', dto),
  resetPassword: (dto) => client.post('/Auth/reset-password', dto),
  resetPasswordWithToken: (dto) => client.post('/Auth/reset-password-with-token', dto),
}

export default authApi
