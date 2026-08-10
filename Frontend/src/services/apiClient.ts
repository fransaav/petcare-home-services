import axios from 'axios';

const apiClient = axios.create({
  // Using the Vite proxy to avoid CORS issues locally
  baseURL: '/',
  headers: {
    'Content-Type': 'application/json'
  }
});

apiClient.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

export default apiClient;
