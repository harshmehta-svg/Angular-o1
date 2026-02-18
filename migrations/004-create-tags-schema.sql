-- migrations/004-create-tags-schema.sql

-- Create tags table
CREATE TABLE IF NOT EXISTS tags (
  id SERIAL PRIMARY KEY,
  name VARCHAR(255) NOT NULL UNIQUE,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on name for efficient lookup
CREATE INDEX idx_tags_name ON tags (name);

-- Comment to explain the purpose of the table and its fields
-- The tags table stores unique tags that can be associated with cards.
-- The id field is a unique identifier for each tag.
-- The name field stores the actual tag name.
-- The created_at field stores the timestamp when the tag was created.