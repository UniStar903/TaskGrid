import { useState, useCallback } from 'react';
import api from '../services/api';

const useApi = () => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const makeRequest = useCallback(async (method, url, data = null) => {
    setLoading(true);
    setError(null);
    try {
      const response = await api[method](url, data);
      return response.data;
    } catch (err) {
      const errorMessage = err.response?.data?.message || err.message || 'An error occurred';
      setError(errorMessage);
      throw err;
    } finally {
      setLoading(false);
    }
  }, []);

  const get = useCallback((url) => makeRequest('get', url), [makeRequest]);
  const post = useCallback((url, data) => makeRequest('post', url, data), [makeRequest]);
  const put = useCallback((url, data) => makeRequest('put', url, data), [makeRequest]);
  const del = useCallback((url) => makeRequest('delete', url), [makeRequest]);

  return { get, post, put, del, loading, error };
};

export default useApi;