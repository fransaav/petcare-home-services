import apiClient from './apiClient';

export interface ProviderProfile {
  providerType: string | null;
  city: string | null;
}

export const getProfile = async (): Promise<ProviderProfile> => {
  const response = await apiClient.get('/api/ProviderProfile');
  return response.data;
};

export const updateProfile = async (profile: ProviderProfile): Promise<void> => {
  await apiClient.put('/api/ProviderProfile', profile);
};
