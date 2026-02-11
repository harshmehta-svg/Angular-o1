-- database/migrations/001-create-users-table.sql

-- Create users table with columns for user ID, username, email, password, and timestamps
CREATE TABLE users (
  id SERIAL PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  email VARCHAR(100) NOT NULL UNIQUE,
  password VARCHAR(255) NOT NULL,
  created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Create index on username for efficient lookup
CREATE INDEX idx_username ON users (username);

-- Create index on email for efficient lookup
CREATE INDEX idx_email ON users (email);

-- Add validation constraint to ensure password length
ALTER TABLE users
ADD CONSTRAINT password_length CHECK (CHAR_LENGTH(password) >= 8);

-- Create trigger to update updated_at timestamp on updates
CREATE OR REPLACE FUNCTION update_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER update_users_updated_at
BEFORE UPDATE ON users
FOR EACH ROW
EXECUTE FUNCTION update_updated_at();