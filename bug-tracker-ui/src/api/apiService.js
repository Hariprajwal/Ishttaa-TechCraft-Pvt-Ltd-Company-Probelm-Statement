import axios from 'axios';

// The URL of our .NET API (running via Docker)
const API_URL = 'http://localhost:5000/api/bugs';

const apiService = {
  // Get all bugs with optional search and status filter
  getBugs: async (search = '', status = '') => {
    const response = await axios.get(API_URL, {
      params: { search, status }
    });
    return response.data;
  },

  // Get a single bug by ID
  getBugById: async (id) => {
    const response = await axios.get(`${API_URL}/${id}`);
    return response.data;
  },

  // Create a new bug
  createBug: async (bugData) => {
    const response = await axios.post(API_URL, bugData);
    return response.data;
  },

  // Update an existing bug
  updateBug: async (id, bugData) => {
    const response = await axios.put(`${API_URL}/${id}`, bugData);
    return response.data;
  },

  // Delete a bug
  deleteBug: async (id) => {
    const response = await axios.delete(`${API_URL}/${id}`);
    return response.data;
  }
};

export default apiService;
