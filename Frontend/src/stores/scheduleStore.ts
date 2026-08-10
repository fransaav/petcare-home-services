import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { ProviderSchedule } from '../types/api';
import * as scheduleService from '../services/scheduleService';

export const useScheduleStore = defineStore('schedule', () => {
  const schedules = ref<ProviderSchedule[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const fetchSchedules = async () => {
    loading.value = true;
    error.value = null;
    try {
      schedules.value = await scheduleService.getSchedules();
    } catch (err: any) {
      error.value = 'Failed to load schedules';
      console.error(err);
    } finally {
      loading.value = false;
    }
  };

  const addSchedule = async (schedule: ProviderSchedule) => {
    try {
      const newSchedule = await scheduleService.createSchedule(schedule);
      schedules.value.push(newSchedule);
      return newSchedule;
    } catch (err: any) {
      error.value = 'Failed to create schedule';
      throw err;
    }
  };

  return { schedules, loading, error, fetchSchedules, addSchedule };
});
