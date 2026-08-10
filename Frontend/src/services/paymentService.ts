import apiClient from './apiClient';
import type { Payment } from '../types/api';

export const processPayment = async (payment: Payment) => {
  const response = await apiClient.post<Payment>('/api/Payments', payment);
  return response.data;
};

export const confirmPayment = async (bookingId: number) => {
  const response = await apiClient.patch(`/api/Payments/confirm/${bookingId}`);
  return response.data;
};
