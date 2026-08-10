import { defineStore } from 'pinia';
import { ref } from 'vue';
import type { Pet } from '../types/api';
import * as petService from '../services/petService';

export const usePetStore = defineStore('pet', () => {
  const pets = ref<Pet[]>([]);
  const loading = ref(false);
  const error = ref<string | null>(null);

  const fetchPets = async () => {
    loading.value = true;
    error.value = null;
    try {
      pets.value = await petService.getPets();
    } catch (err: any) {
      error.value = 'Failed to load pets';
      console.error(err);
    } finally {
      loading.value = false;
    }
  };

  const addPet = async (pet: Pet) => {
    try {
      const newPet = await petService.createPet(pet);
      pets.value.push(newPet);
      return newPet;
    } catch (err: any) {
      error.value = 'Failed to create pet';
      throw err;
    }
  };

  return { pets, loading, error, fetchPets, addPet };
});
