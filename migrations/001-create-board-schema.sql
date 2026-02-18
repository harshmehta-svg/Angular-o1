-- migrations/001-create-board-schema.sql

-- Create boards table
CREATE TABLE IF NOT EXISTS boards (
  id SERIAL PRIMARY KEY,
  title VARCHAR(255) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on title for efficient lookup
CREATE INDEX idx_boards_title ON boards (title);

-- Create comment to explain the purpose of the table
COMMENT ON TABLE boards IS 'Stores information about boards';

-- Create comment to explain the purpose of each column
COMMENT ON COLUMN boards.id IS 'Unique identifier for the board';
COMMENT ON COLUMN boards.title IS 'Title of the board';
COMMENT ON COLUMN boards.created_at IS 'Timestamp when the board was created';