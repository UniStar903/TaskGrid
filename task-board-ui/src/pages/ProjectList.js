import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import useApi from '../hooks/useApi';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const ProjectList = () => {
  const navigate = useNavigate();
  const { get, loading, error } = useApi();
  const [projects, setProjects] = useState([]);
  const [localError, setLocalError] = useState(null);

  useEffect(() => {
    const fetchProjects = async () => {
      try {
        const data = await get('/api/projects');
        setProjects(data);
      } catch (err) {
        setLocalError('Failed to load projects');
      }
    };

    fetchProjects();
  }, [get]);

  const handleProjectClick = (projectId) => {
    navigate(`/project/${projectId}`);
  };

  if (loading) return <LoadingSpinner size="lg" />;
  if (localError || error) return <ErrorMessage message={localError || error} onRetry={() => window.location.reload()} />;

  return (
    <div className="container mx-auto px-4 py-8">
      <div className="flex justify-between items-center mb-8">
        <h1 className="text-3xl font-bold text-gray-900">Projects</h1>
        <button
          onClick={() => navigate('/project/new')}
          className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-md"
        >
          New Project
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {projects.map((project) => (
          <div
            key={project.id}
            className="bg-white p-6 rounded-lg shadow cursor-pointer hover:shadow-md transition-shadow"
            onClick={() => handleProjectClick(project.id)}
          >
            <h3 className="text-xl font-semibold text-gray-900 mb-2">{project.name}</h3>
            {project.description && (
              <p className="text-gray-600 mb-4">{project.description}</p>
            )}
            <div className="text-sm text-gray-500">
              {project.taskCount} tasks
            </div>
          </div>
        ))}
      </div>

      {projects.length === 0 && (
        <div className="text-center py-12">
          <p className="text-gray-500 text-lg">No projects found. Create your first project!</p>
        </div>
      )}
    </div>
  );
};

export default ProjectList;