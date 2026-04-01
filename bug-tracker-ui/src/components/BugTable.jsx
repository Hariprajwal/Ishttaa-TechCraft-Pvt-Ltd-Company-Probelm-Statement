import React from 'react';
import { Table, Button, ButtonGroup } from 'react-bootstrap';
import { FaEdit, FaTrash } from 'react-icons/fa';
import BugBadge from './BugBadge';

const BugTable = ({ bugs, onEdit, onDelete, loading }) => {
  if (loading) {
    return (
      <div className="text-center p-5">
        <div className="spinner-border text-primary" role="status">
          <span className="visually-hidden">Loading...</span>
        </div>
      </div>
    );
  }

  if (bugs.length === 0) {
    return (
      <div className="alert alert-info mt-4" role="alert">
        No bugs found. Add one to get started!
      </div>
    );
  }

  return (
    <div className="table-responsive shadow-sm rounded">
      <Table hover className="align-middle bg-white mb-0">
        <thead className="table-dark">
          <tr>
            <th>ID</th>
            <th>Title</th>
            <th>Description</th>
            <th>Status</th>
            <th>Created</th>
            <th className="text-end">Actions</th>
          </tr>
        </thead>
        <tbody>
          {bugs.map((bug) => (
            <tr key={bug.id}>
              <td className="fw-bold text-muted">#{bug.id}</td>
              <td>{bug.title}</td>
              <td className="text-truncate" style={{ maxWidth: '200px' }}>
                {bug.description}
              </td>
              <td>
                <BugBadge status={bug.status} />
              </td>
              <td>{new Date(bug.createdDate).toLocaleDateString()}</td>
              <td className="text-end">
                <ButtonGroup size="sm">
                  <Button 
                    variant="outline-primary" 
                    onClick={() => onEdit(bug)}
                    title="Edit Bug"
                  >
                    <FaEdit />
                  </Button>
                  <Button 
                    variant="outline-danger" 
                    onClick={() => onDelete(bug.id)}
                    title="Delete Bug"
                  >
                    <FaTrash />
                  </Button>
                </ButtonGroup>
              </td>
            </tr>
          ))}
        </tbody>
      </Table>
    </div>
  );
};

export default BugTable;
