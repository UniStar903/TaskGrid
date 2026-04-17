import React, { useEffect, useState } from 'react';
import { useAppContext } from '../context/AppContext';
import useApi from '../hooks/useApi';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const Dashboard = () => {
  const { dashboardData, setDashboardData } = useAppContext();
  const { get, loading, error } = useApi();
  const [localError, setLocalError] = useState(null);

  useEffect(() => {
    const fetchDashboard = async () => {
      try {
        const data = await get('/api/dashboard');
        setDashboardData(data);
      } catch (err) {
        setLocalError('Failed to load dashboard data');
      }
    };

    fetchDashboard();
  }, [get, setDashboardData]);

  if (loading) return <LoadingSpinner size="lg" />;
  if (localError || error) return <ErrorMessage message={localError || error} onRetry={() => window.location.reload()} />;

  return (
    <div className="container mx-auto px-4 py-8">
      <h1 className="text-3xl font-bold text-gray-900 mb-8">Dashboard</h1>

      {dashboardData && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
          <div className="bg-white p-6 rounded-lg shadow">
            <h3 className="text-lg font-medium text-gray-900">Total Projects</h3>
            <p className="text-3xl font-bold text-blue-600">{dashboardData.totalProjects}</p>
          </div>

          <div className="bg-white p-6 rounded-lg shadow">
            <h3 className="text-lg font-medium text-gray-900">Total Tasks</h3>
            <p className="text-3xl font-bold text-green-600">
              {Object.values(dashboardData.tasksByStatus).reduce((a, b) => a + b, 0)}
            </p>
          </div>

          <div className="bg-white p-6 rounded-lg shadow">
            <h3 className="text-lg font-medium text-gray-900">Overdue Tasks</h3>
            <p className="text-3xl font-bold text-red-600">{dashboardData.overdueTasks}</p>
          </div>

          <div className="bg-white p-6 rounded-lg shadow">
            <h3 className="text-lg font-medium text-gray-900">Due in 7 Days</h3>
            <p className="text-3xl font-bold text-orange-600">{dashboardData.dueWithin7Days}</p>
          </div>
        </div>
      )}

      {dashboardData && (
        <div className="bg-white p-6 rounded-lg shadow">
          <h3 className="text-lg font-medium text-gray-900 mb-4">Tasks by Status</h3>
          <div className="space-y-2">
            {Object.entries(dashboardData.tasksByStatus).map(([status, count]) => (
              <div key={status} className="flex justify-between items-center">
                <span className="text-sm text-gray-600">{status}</span>
                <div className="flex items-center">
                  <div className="w-32 bg-gray-200 rounded-full h-2 mr-2">
                    <div
                      className="bg-blue-600 h-2 rounded-full"
                      style={{ width: `${(count / Math.max(...Object.values(dashboardData.tasksByStatus))) * 100}%` }}
                    ></div>
                  </div>
                  <span className="text-sm font-medium">{count}</span>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}
    </div>
  );
};

export default Dashboard;