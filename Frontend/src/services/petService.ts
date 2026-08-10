import apiClient from './apiClient';
import type { Pet } from '../types/api';

export const getPets = async () => {
  const response = await apiClient.get<Pet[]>('/api/Pets');
  return response.data;
};

export const getPet = async (id: number) => {
  const response = await apiClient.get<Pet>(`/api/Pets/${id}`);
  return response.data;
};

export const createPet = async (pet: Pet) => {
  const response = await apiClient.post<Pet>('/api/Pets', pet);
  return response.data;
};

export const uploadVaccinationRecord = async (petId: number, file: File) => {
  const formData = new FormData();
  formData.append('file', file);
  
  const response = await apiClient.post(`/api/Pets/${petId}/vaccination-record`, formData, {
    headers: {
      'Content-Type': 'multipart/form-data'
    }
  });
  return response.data;
};
