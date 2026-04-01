import React, { useState, useEffect } from 'react';
import { Modal, Button, Form, Row, Col } from 'react-bootstrap';

const BugModal = ({ show, handleClose, handleSave, bugToEdit }) => {
  const [formData, setFormData] = useState({
    title: '',
    description: '',
    status: 0 // Default to Open (0)
  });

  const [validated, setValidated] = useState(false);

  // When the modal opens to edit a bug, populate the form
  useEffect(() => {
    if (bugToEdit) {
      setFormData({
        title: bugToEdit.title,
        description: bugToEdit.description,
        status: bugToEdit.status
      });
    } else {
      // Clear form for new bug
      setFormData({
        title: '',
        description: '',
        status: 0
      });
    }
    setValidated(false); // Reset validation on open
  }, [bugToEdit, show]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData({
      ...formData,
      [name]: name === 'status' ? parseInt(value) : value
    });
  };

  const handleSubmit = (event) => {
    const form = event.currentTarget;
    event.preventDefault();
    
    if (form.checkValidity() === false) {
      event.stopPropagation();
      setValidated(true);
      return;
    }

    handleSave(formData);
  };

  return (
    <Modal show={show} onHide={handleClose} centered size="lg">
      <Modal.Header closeButton className="bg-light">
        <Modal.Title>{bugToEdit ? 'Edit Bug' : 'Add New Bug'}</Modal.Title>
      </Modal.Header>
      <Form noValidate validated={validated} onSubmit={handleSubmit}>
        <Modal.Body>
          <Row className="mb-3">
            <Form.Group as={Col} controlId="formBugTitle">
              <Form.Label className="fw-bold">Title</Form.Label>
              <Form.Control
                required
                type="text"
                placeholder="Enter bug title"
                name="title"
                value={formData.title}
                onChange={handleChange}
                autoFocus
              />
              <Form.Control.Feedback type="invalid">
                Please provide a title.
              </Form.Control.Feedback>
            </Form.Group>
          </Row>

          <Row className="mb-3">
            <Form.Group as={Col} controlId="formBugDescription">
              <Form.Label className="fw-bold">Description</Form.Label>
              <Form.Control
                required
                as="textarea"
                rows={3}
                placeholder="Describe the bug..."
                name="description"
                value={formData.description}
                onChange={handleChange}
              />
              <Form.Control.Feedback type="invalid">
                Please provide a description.
              </Form.Control.Feedback>
            </Form.Group>
          </Row>

          <Row className="mb-3">
            <Form.Group as={Col} controlId="formBugStatus">
              <Form.Label className="fw-bold">Status</Form.Label>
              <Form.Select
                name="status"
                value={formData.status}
                onChange={handleChange}
              >
                <option value={0}>Open</option>
                <option value={2}>In Progress</option>
                <option value={3}>On Hold</option>
                <option value={1}>Closed</option>
                <option value={4}>Rejected</option>
              </Form.Select>
            </Form.Group>
          </Row>
        </Modal.Body>
        <Modal.Footer className="bg-light">
          <Button variant="secondary" onClick={handleClose}>
            Cancel
          </Button>
          <Button variant="primary" type="submit">
            {bugToEdit ? 'Update Bug' : 'Save Bug'}
          </Button>
        </Modal.Footer>
      </Form>
    </Modal>
  );
};

export default BugModal;
