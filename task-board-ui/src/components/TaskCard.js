import React from 'react';
import PriorityBadge from './PriorityBadge';

const TaskCard = ({ task, onClick }) => {
  const isOverdue = task.dueDate && new Date(task.dueDate) < new Date();

  return (
    <div
      className={`p-4 border rounded-lg cursor-pointer hover:shadow-md transition-shadow ${
        isOverdue ? 'border-red-300 bg-red-50' : 'border-gray-200'
      }`}
      onClick={() => onClick(task)}
    >
      <div className="flex justify-between items-start mb-2">
        <h3 className="font-medium text-gray-900 truncate">{task.title}</h3>
        <PriorityBadge priority={task.priority} />
      </div>
      {task.description && (
        <p className="text-sm text-gray-600 mb-2 line-clamp-2">{task.description}</p>
      )}
      <div className="flex justify-between items-center text-xs text-gray-500">
        <span>Status: {task.status}</span>
        {task.dueDate && (
          <span className={isOverdue ? 'text-red-600 font-medium' : ''}>
            Due: {new Date(task.dueDate).toLocaleDateString()}
          </span>
        )}
      </div>
    </div>
  );
};

export default TaskCard;