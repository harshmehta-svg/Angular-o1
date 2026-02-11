-- database/migrations/002-add-indexes.sql

-- Purpose: Create indexes on username and email columns for efficient querying.

-- Create index on username column
CREATE INDEX idx_username ON users (username);

-- Create index on email column
CREATE INDEX idx_email ON users (email);

-- Create a unique index on email to prevent duplicate emails
CREATE UNIQUE INDEX idx_unique_email ON users (email);

-- Create a comment to explain the purpose of this migration
COMMENT ON TABLE users IS 'User management table with indexes for efficient querying';