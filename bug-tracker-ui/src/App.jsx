import React, { useState, useEffect, useCallback } from 'react';
import { Container, Row, Col, Card, Form, InputGroup, Button } from 'react-bootstrap';
import { FaSearch, FaPlus, FaBug } from 'react-icons/fa';
import apiService from './api/apiService';
import BugTable from './components/BugTable';
import BugModal from './components/BugModal';

const App = () => {
  // State for bugs data
  const [bugs, setBugs] = useState([]);
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState('');
  const [filterStatus, setFilterStatus] = useState('');
  
  // Modal state
  const [showModal, setShowModal] = useState(false);
  const [bugToEdit, setBugToEdit] = useState(null);

  // Fetch bugs from API
  const fetchBugs = useCallback(async () => {
    setLoading(true);
    try {
      const data = await apiService.getBugs(search, filterStatus);
      setBugs(data);
    } catch (error) {
      console.error('Error loading bugs:', error);
      alert('Failed to load bugs from the server.');
    } finally {
      setLoading(false);
    }
  }, [search, filterStatus]);

  // Load bugs on mount and when filters change
  useEffect(() => {
    fetchBugs();
  }, [fetchBugs]);

  // Handle Add/Edit
  const handleShowModal = (bug = null) => {
    setBugToEdit(bug);
    setShowModal(true);
  };

  const handleCloseModal = () => {
    setShowModal(false);
    setBugToEdit(null);
  };

  const handleSaveBug = async (formData) => {
    try {
      if (bugToEdit) {
        await apiService.updateBug(bugToEdit.id, formData);
      } else {
        await apiService.createBug(formData);
      }
      handleCloseModal();
      fetchBugs(); // Refresh list
    } catch (error) {
      console.error('Error saving bug:', error);
      alert('Failed to save bug. Please try again.');
    }
  };

  const handleDeleteBug = async (id) => {
    if (window.confirm('Are you sure you want to delete this bug?')) {
      try {
        await apiService.deleteBug(id);
        fetchBugs(); // Refresh list
      } catch (error) {
        console.error('Error deleting bug:', error);
        alert('Failed to delete bug.');
      }
    }
  };

  return (
    <div className="bg-light min-vh-100 d-flex flex-column">
      <Container className="py-4 flex-grow-1">
        {/* Header Section */}
        <header className="mb-4">
          <Row className="align-items-center">
            <Col>
              <h1 className="display-5 text-dark fw-bold">
                <FaBug className="me-2 text-danger" />
                Bug Management Dashboard
              </h1>
              <p className="text-muted">Track and manage software defects efficiently.</p>
            </Col>
            <Col xs="auto">
              <Button variant="primary" onClick={() => handleShowModal()} className="px-4 py-2">
                <FaPlus className="me-2" /> Add Bug
              </Button>
            </Col>
          </Row>
        </header>

        {/* Filters & Table Card */}
        <Card className="border-0 shadow-sm">
          <Card.Body className="p-4">
            <Row className="mb-4 g-3">
              <Col md={8}>
                <InputGroup>
                  <InputGroup.Text className="bg-white border-end-0">
                    <FaSearch className="text-muted" />
                  </InputGroup.Text>
                  <Form.Control
                    placeholder="Search bugs by title or description..."
                    className="border-start-0"
                    value={search}
                    onChange={(e) => setSearch(e.target.value)}
                  />
                </InputGroup>
              </Col>
              <Col md={4}>
                <Form.Select 
                  value={filterStatus}
                  onChange={(e) => setFilterStatus(e.target.value)}
                >
                  <option value="">All Statuses</option>
                  <option value="Open">Open</option>
                  <option value="WorkInProgress">In Progress</option>
                  <option value="Hold">On Hold</option>
                  <option value="Closed">Closed</option>
                  <option value="Rejected">Rejected</option>
                </Form.Select>
              </Col>
            </Row>

            {/* Bugs List Table */}
            <BugTable 
              bugs={bugs} 
              onEdit={handleShowModal} 
              onDelete={handleDeleteBug} 
              loading={loading}
            />
          </Card.Body>
        </Card>

        {/* Footer */}
        <footer className="text-center mt-auto py-5 text-muted small border-top bg-white w-100">
          <p className="mb-0">&copy; {new Date().getFullYear()} BugTracker Portal - Created by Hari Prajwal</p>
        </footer>

        {/* Add/Edit Modal (Placed here, outside the main flow) */}
        <BugModal 
          show={showModal} 
          handleClose={handleCloseModal} 
          handleSave={handleSaveBug}
          bugToEdit={bugToEdit}
        />
      </Container>
    </div>
  );
};

export default App;
