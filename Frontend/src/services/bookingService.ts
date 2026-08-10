import apiClient from './apiClient';
import type { ServiceBooking, BookingStatus } from '../types/api';

export const getBookings = async () => {
  const response = await apiClient.get<ServiceBooking[]>('/api/ServiceBookings');
  return response.data;
};

export const createBooking = async (booking: ServiceBooking) => {
  const response = await apiClient.post<ServiceBooking>('/api/ServiceBookings', booking);
  return response.data;
};

export const updateBookingStatus = async (id: number, status: BookingStatus, providerId?: string) => {
  const payload = {
    id,
    status,
    providerId
  };
  const response = await apiClient.patch(`/api/ServiceBookings/${id}/status`, payload);
  return response.data;
};
