import apiClient from './apiClient';

export const login = async (credentials: any) => {
  // First validate credentials to get specific error messages (e.g., user not registered, incorrect password)
  await apiClient.post('/api/Auth/validate-credentials', credentials);
  // If valid, proceed with actual login to get token
  const response = await apiClient.post('/login', credentials);
  return response.data;
};

export const register = async (userData: any) => {
  const response = await apiClient.post('/api/Auth/register', userData);
  return response.data;
};

export const getMe = async () => {
  const response = await apiClient.get('/api/Auth/me');
  return response.data;
};
