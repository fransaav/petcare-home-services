import apiClient from './apiClient';

export interface Promotion {
  id?: number;
  code: string;
  discountPercentage: number;
  city: string | null;
  startDate: string;
  endDate: string;
  isActive: boolean;
}

export const getPromotions = async (): Promise<Promotion[]> => {
  const response = await apiClient.get('/api/Promotions');
  return response.data;
};

export const createPromotion = async (promotion: Promotion): Promise<Promotion> => {
  const response = await apiClient.post('/api/Promotions', promotion);
  return response.data;
};
