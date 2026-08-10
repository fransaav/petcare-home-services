import apiClient from './apiClient';

export interface ProviderData {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phoneNumber: string;
  city: string;
  providerType: string;
  address?: string;
}

export const getProviders = async (): Promise<ProviderData[]> => {
  const response = await apiClient.get('/api/Admin/providers');
  return response.data;
};

export const createProvider = async (providerData: any) => {
  const response = await apiClient.post('/api/Admin/providers', providerData);
  return response.data;
};

export const updateProvider = async (id: string, providerData: any) => {
  const response = await apiClient.put(`/api/Admin/providers/${id}`, providerData);
  return response.data;
};
