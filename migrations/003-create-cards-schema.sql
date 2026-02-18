-- migrations/003-create-cards-schema.sql

-- Create cards table
CREATE TABLE IF NOT EXISTS cards (
  id SERIAL PRIMARY KEY,
  column_id INTEGER NOT NULL REFERENCES columns(id) ON DELETE CASCADE,
  title VARCHAR(255) NOT NULL,
  description TEXT,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on column_id for efficient querying
CREATE INDEX idx_cards_column_id ON cards (column_id);

-- Create index on created_at for efficient querying
CREATE INDEX idx_cards_created_at ON cards (created_at);