import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useAppContext } from '../context/AppContext';
import useApi from '../hooks/useApi';
import PriorityBadge from '../components/PriorityBadge';
import LoadingSpinner from '../components/LoadingSpinner';
import ErrorMessage from '../components/ErrorMessage';

const TaskDetail = () => {
  const { taskId } = useParams();
  const navigate = useNavigate();
  const { showNotification } = useAppContext();
  const { get, post, put, del, loading, error } = useApi();
  const [task, setTask] = useState(null);
  const [editing, setEditing] = useState(false);
  const [formData, setFormData] = useState({});
  const [newComment, setNewComment] = useState({ author: '', body: '' });
  const [localError, setLocalError] = useState(null);

  useEffect(() => {
    const fetchTask = async () => {
      try {
        const data = await get(`/api/tasks/${taskId}`);
        setTask(data);
        setFormData({
          title: data.title,
          description: data.description || '',
          priority: data.priority,
          status: data.status,
          dueDate: data.dueDate ? data.dueDate.split('T')[0] : ''
        });
      } catch (err) {
        setLocalError('Failed to load task');
      }
    };

    fetchTask();
  }, [taskId, get]);

  const handleEdit = () => {
    setEditing(true);
  };

  const handleCancel = () => {
    setEditing(false);
    setFormData({
      title: task.title,
      description: task.description || '',
      priority: task.priority,
      status: task.status,
      dueDate: task.dueDate ? task.dueDate.split('T')[0] : ''
    });
  };

  const handleSave = async () => {
    try {
      const updatedTask = await put(`/api/tasks/${taskId}`, formData);
      setTask(updatedTask);
      setEditing(false);
      showNotification('Task updated successfully', 'success');
    } catch (err) {
      setLocalError('Failed to update task');
    }
  };

  const handleDelete = async () => {
    if (window.confirm('Are you sure you want to delete this task?')) {
      try {
        await del(`/api/tasks/${taskId}`);
        showNotification('Task deleted successfully', 'success');
        navigate(`/project/${task.projectId}`);
      } catch (err) {
        setLocalError('Failed to delete task');
      }
    }
  };

  const handleAddComment = async () => {
    if (!newComment.author.trim() || !newComment.body.trim()) return;

    try {
      await post(`/api/tasks/${taskId}/comments`, newComment);
      const updatedTask = await get(`/api/tasks/${taskId}`);
      setTask(updatedTask);
      setNewComment({ author: '', body: '' });
      showNotification('Comment added successfully', 'success');
    } catch (err) {
      setLocalError('Failed to add comment');
    }
  };

  const handleDeleteComment = async (commentId) => {
    if (window.confirm('Are you sure you want to delete this comment?')) {
      try {
        await del(`/api/comments/${commentId}`);
        const updatedTask = await get(`/api/tasks/${taskId}`);
        setTask(updatedTask);
        showNotification('Comment deleted successfully', 'success');
      } catch (err) {
        setLocalError('Failed to delete comment');
      }
    }
  };

  if (loading) return <LoadingSpinner size="lg" />;
  if (localError || error) return <ErrorMessage message={localError || error} onRetry={() => window.location.reload()} />;

  return (
    <div className="container mx-auto px-4 py-8 max-w-4xl">
      {task && (
        <>
          <div className="bg-white p-6 rounded-lg shadow mb-6">
            <div className="flex justify-between items-start mb-4">
              {editing ? (
                <input
                  type="text"
                  value={formData.title}
                  onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                  className="text-2xl font-bold text-gray-900 border border-gray-300 rounded px-2 py-1 w-full"
                />
              ) : (
                <h1 className="text-2xl font-bold text-gray-900">{task.title}</h1>
              )}
              <div className="flex gap-2">
                {editing ? (
                  <>
                    <button
                      onClick={handleSave}
                      className="bg-green-600 hover:bg-green-700 text-white px-3 py-1 rounded text-sm"
                    >
                      Save
                    </button>
                    <button
                      onClick={handleCancel}
                      className="bg-gray-600 hover:bg-gray-700 text-white px-3 py-1 rounded text-sm"
                    >
                      Cancel
                    </button>
                  </>
                ) : (
                  <>
                    <button
                      onClick={handleEdit}
                      className="bg-blue-600 hover:bg-blue-700 text-white px-3 py-1 rounded text-sm"
                    >
                      Edit
                    </button>
                    <button
                      onClick={handleDelete}
                      className="bg-red-600 hover:bg-red-700 text-white px-3 py-1 rounded text-sm"
                    >
                      Delete
                    </button>
                  </>
                )}
              </div>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mb-4">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Priority</label>
                {editing ? (
                  <select
                    value={formData.priority}
                    onChange={(e) => setFormData({ ...formData, priority: e.target.value })}
                    className="border border-gray-300 rounded px-2 py-1 w-full"
                  >
                    <option value="Low">Low</option>
                    <option value="Medium">Medium</option>
                    <option value="High">High</option>
                    <option value="Critical">Critical</option>
                  </select>
                ) : (
                  <PriorityBadge priority={task.priority} />
                )}
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Status</label>
                {editing ? (
                  <select
                    value={formData.status}
                    onChange={(e) => setFormData({ ...formData, status: e.target.value })}
                    className="border border-gray-300 rounded px-2 py-1 w-full"
                  >
                    <option value="Todo">Todo</option>
                    <option value="InProgress">In Progress</option>
                    <option value="Review">Review</option>
                    <option value="Done">Done</option>
                  </select>
                ) : (
                  <span className="text-sm text-gray-600">{task.status}</span>
                )}
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Due Date</label>
                {editing ? (
                  <input
                    type="date"
                    value={formData.dueDate}
                    onChange={(e) => setFormData({ ...formData, dueDate: e.target.value })}
                    className="border border-gray-300 rounded px-2 py-1 w-full"
                  />
                ) : (
                  <span className="text-sm text-gray-600">
                    {task.dueDate ? new Date(task.dueDate).toLocaleDateString() : 'No due date'}
                  </span>
                )}
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-1">Created</label>
                <span className="text-sm text-gray-600">{new Date(task.createdAt).toLocaleDateString()}</span>
              </div>
            </div>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">Description</label>
              {editing ? (
                <textarea
                  value={formData.description}
                  onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                  className="border border-gray-300 rounded px-2 py-1 w-full h-24"
                />
              ) : (
                <p className="text-gray-600">{task.description || 'No description'}</p>
              )}
            </div>
          </div>

          <div className="bg-white p-6 rounded-lg shadow">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Comments</h3>

            <div className="space-y-4 mb-6">
              {task.comments.map((comment) => (
                <div key={comment.id} className="border-b border-gray-200 pb-4">
                  <div className="flex justify-between items-start">
                    <div>
                      <p className="font-medium text-gray-900">{comment.author}</p>
                      <p className="text-sm text-gray-600">{new Date(comment.createdAt).toLocaleString()}</p>
                    </div>
                    <button
                      onClick={() => handleDeleteComment(comment.id)}
                      className="text-red-600 hover:text-red-800 text-sm"
                    >
                      Delete
                    </button>
                  </div>
                  <p className="mt-2 text-gray-700">{comment.body}</p>
                </div>
              ))}
            </div>

            <div className="border-t border-gray-200 pt-4">
              <h4 className="text-md font-medium text-gray-900 mb-2">Add Comment</h4>
              <div className="space-y-3">
                <input
                  type="text"
                  placeholder="Your name"
                  value={newComment.author}
                  onChange={(e) => setNewComment({ ...newComment, author: e.target.value })}
                  className="border border-gray-300 rounded px-3 py-2 w-full"
                />
                <textarea
                  placeholder="Write a comment..."
                  value={newComment.body}
                  onChange={(e) => setNewComment({ ...newComment, body: e.target.value })}
                  className="border border-gray-300 rounded px-3 py-2 w-full h-20"
                />
                <button
                  onClick={handleAddComment}
                  className="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded"
                >
                  Add Comment
                </button>
              </div>
            </div>
          </div>
        </>
      )}
    </div>
  );
};

export default TaskDetail;