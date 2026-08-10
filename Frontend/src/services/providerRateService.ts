import apiClient from './apiClient';
import { ServiceType } from '../types/api';

const API_URL = '/api/ProviderRates';

export interface ProviderServiceRate {
    serviceType: ServiceType;
    rate: number;
}

export const getProviderRates = async (providerId: string): Promise<ProviderServiceRate[]> => {
    const response = await apiClient.get(`${API_URL}/${providerId}`);
    return response.data;
};

export const setProviderRate = async (rate: ProviderServiceRate): Promise<void> => {
    await apiClient.post(API_URL, rate);
};
