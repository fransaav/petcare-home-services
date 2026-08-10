import { defineStore } from 'pinia';
import { ref } from 'vue';
import { login as loginService, register as registerService, getMe } from '../services/authService';
import { getProfile, ProviderProfile } from '../services/providerService';

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem('token'));
  const user = ref<any>(JSON.parse(localStorage.getItem('user') || 'null'));
  const userRoles = ref<string[]>(JSON.parse(localStorage.getItem('roles') || '[]'));
  const profile = ref<ProviderProfile | null>(null);
  const error = ref<string | null>(null);

  const isAuthenticated = () => !!token.value;

  const getUserRoles = () => {
    return userRoles.value;
  };

  const isProvider = () => getUserRoles().includes('Proveedor');
  const isOwner = () => getUserRoles().includes('Dueño');
  const isAdmin = () => getUserRoles().includes('Administrador');

  const login = async (credentials: any) => {
    try {
      error.value = null;
      const data = await loginService(credentials);
      // Assuming the API returns { token: "..." }
      if (data.token || data.accessToken) {
        const tokenValue = data.token || data.accessToken;
        token.value = tokenValue;
        localStorage.setItem('token', tokenValue);

        // Fetch User Info from backend
        try {
          const meData = await getMe();
          user.value = {
            id: meData.id,
            email: meData.email,
            firstName: meData.firstName,
            lastName: meData.lastName
          };
          userRoles.value = meData.roles || [];
          localStorage.setItem('user', JSON.stringify(user.value));
          localStorage.setItem('roles', JSON.stringify(userRoles.value));
        } catch (e) {
          console.error("Could not fetch user details", e);
        }
        
        if (isProvider()) {
          try {
            profile.value = await getProfile();
          } catch (e) {
            console.error("Could not fetch profile", e);
          }
        }
      }
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Login failed';
      throw err;
    }
  };

  const register = async (userData: any) => {
    try {
      error.value = null;
      await registerService(userData);
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Registration failed';
      throw err;
    }
  };

  const logout = () => {
    token.value = null;
    user.value = null;
    profile.value = null;
    userRoles.value = [];
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    localStorage.removeItem('roles');
  };

  return { token, user, profile, error, isAuthenticated, isProvider, isOwner, isAdmin, login, register, logout };
});
