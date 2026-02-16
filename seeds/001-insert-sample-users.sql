-- seeds/001-insert-sample-users.sql

-- Insert sample users into the users table.
-- This script assumes the users table already exists with the following schema:
-- CREATE TABLE users (
--   id SERIAL PRIMARY KEY,
--   username VARCHAR(255) UNIQUE NOT NULL,
--   email VARCHAR(255) UNIQUE NOT NULL,
--   password VARCHAR(255) NOT NULL, -- Ideally, this would be a hashed password
--   first_name VARCHAR(255),
--   last_name VARCHAR(255),
--   is_active BOOLEAN DEFAULT TRUE,
--   created_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP,
--   updated_at TIMESTAMP WITH TIME ZONE DEFAULT CURRENT_TIMESTAMP
-- );
-- CREATE INDEX idx_users_username ON users (username);
-- CREATE INDEX idx_users_email ON users (email);

INSERT INTO users (username, email, password, first_name, last_name) VALUES
  ('john_doe', 'john.doe@example.com', 'password123', 'John', 'Doe'),
  ('jane_doe', 'jane.doe@example.com', 'password456', 'Jane', 'Doe'),
  ('peter_pan', 'peter.pan@neverland.com', 'flyaway789', 'Peter', 'Pan'),
  ('alice_wonder', 'alice.wonder@wonderland.com', 'rabbitHole', 'Alice', 'Wonderland');

-- Example with an inactive user
INSERT INTO users (username, email, password, first_name, last_name, is_active) VALUES
  ('sleepy_joe', 'sleepy.joe@example.com', 'zzz123', 'Joe', 'Sleepy', FALSE);

-- Add more users as needed for testing and demonstration