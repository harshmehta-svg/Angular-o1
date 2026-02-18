-- migrations/004-create-tags-schema.sql

-- Create tags table
CREATE TABLE IF NOT EXISTS tags (
  id SERIAL PRIMARY KEY,
  name VARCHAR(255) NOT NULL UNIQUE,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on name column for efficient lookup
CREATE INDEX idx_tags_name ON tags (name);

-- Create comment to explain the purpose of the table
COMMENT ON TABLE tags IS 'Stores tags that can be associated with cards';

-- Create comment to explain the purpose of each column
COMMENT ON COLUMN tags.id IS 'Unique identifier for the tag';
COMMENT ON COLUMN tags.name IS 'Name of the tag';
COMMENT ON COLUMN tags.created_at IS 'Timestamp when the tag was created';