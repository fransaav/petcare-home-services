import apiClient from './apiClient';
import type { ProviderSchedule } from '../types/api';

export const getSchedules = async () => {
  const response = await apiClient.get<ProviderSchedule[]>('/api/ProviderSchedules');
  return response.data;
};

export const createSchedule = async (schedule: ProviderSchedule) => {
  const response = await apiClient.post<ProviderSchedule>('/api/ProviderSchedules', schedule);
  return response.data;
};

export const getAvailableSlots = async (providerId: string, date: string) => {
  const response = await apiClient.get<string[]>(`/api/ProviderSchedules/${providerId}/available-slots`, {
    params: { date }
  });
  return response.data;
};
