import React from 'react';
import { Badge } from 'react-bootstrap';

const BugBadge = ({ status }) => {
  // Map the numeric status from .NET Enum to string and color
  // Open = 0, Closed = 1, WIP = 2, Hold = 3, Rejected = 4
  const statusMap = {
    0: { text: 'Open', color: 'secondary' },
    1: { text: 'Closed', color: 'success' },
    2: { text: 'In Progress', color: 'primary' },
    3: { text: 'On Hold', color: 'warning' },
    4: { text: 'Rejected', color: 'danger' },
    // Handle string values if API returns them
    'Open': { text: 'Open', color: 'secondary' },
    'Closed': { text: 'Closed', color: 'success' },
    'WorkInProgress': { text: 'In Progress', color: 'primary' },
    'Hold': { text: 'On Hold', color: 'warning' },
    'Rejected': { text: 'Rejected', color: 'danger' }
  };

  const currentStatus = statusMap[status] || { text: 'Unknown', color: 'dark' };

  return (
    <Badge bg={currentStatus.color}>
      {currentStatus.text}
    </Badge>
  );
};

export default BugBadge;
