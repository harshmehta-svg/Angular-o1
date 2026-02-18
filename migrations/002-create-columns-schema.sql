-- migrations/002-create-columns-schema.sql

-- Create columns table
CREATE TABLE IF NOT EXISTS columns (
  id SERIAL PRIMARY KEY,
  board_id INTEGER NOT NULL REFERENCES boards(id) ON DELETE CASCADE,
  title VARCHAR(255) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on board_id for efficient querying
CREATE INDEX idx_columns_board_id ON columns (board_id);

-- Comment: The ON DELETE CASCADE action ensures that when a board is deleted, 
-- all its associated columns are also deleted to maintain data consistency.