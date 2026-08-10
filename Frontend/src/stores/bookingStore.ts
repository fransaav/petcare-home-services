import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { ServiceBooking } from '../types/api';
import * as bookingService from '../services/bookingService';

export const useBookingStore = defineStore('booking', () => {
  const bookings = ref<ServiceBooking[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const fetchBookings = async () => {
    loading.value = true;
    error.value = null;
    try {
      bookings.value = await bookingService.getBookings();
    } catch (err: any) {
      error.value = 'Failed to load bookings';
      console.error(err);
    } finally {
      loading.value = false;
    }
  };

  const addBooking = async (booking: ServiceBooking) => {
    try {
      const newBooking = await bookingService.createBooking(booking);
      bookings.value.push(newBooking);
      return newBooking;
    } catch (err: any) {
      error.value = 'Failed to create booking';
      throw err;
    }
  };

  return { bookings, loading, error, fetchBookings, addBooking };
});
