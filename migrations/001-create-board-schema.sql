-- migrations/001-create-board-schema.sql

-- Create boards table
CREATE TABLE IF NOT EXISTS boards (
  id SERIAL PRIMARY KEY,
  title VARCHAR(255) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on title for efficient lookup
CREATE INDEX idx_boards_title ON boards (title);

-- Comment: The boards table is a foundational entity, 
-- so its table needs to be created first.

-- Create columns table
CREATE TABLE IF NOT EXISTS columns (
  id SERIAL PRIMARY KEY,
  board_id INTEGER NOT NULL,
  title VARCHAR(255) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (board_id) REFERENCES boards(id) ON DELETE CASCADE
);

-- Create index on board_id for efficient lookup
CREATE INDEX idx_columns_board_id ON columns (board_id);

-- Create cards table
CREATE TABLE IF NOT EXISTS cards (
  id SERIAL PRIMARY KEY,
  column_id INTEGER NOT NULL,
  title VARCHAR(255) NOT NULL,
  description TEXT,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (column_id) REFERENCES columns(id) ON DELETE CASCADE
);

-- Create index on column_id for efficient lookup
CREATE INDEX idx_cards_column_id ON cards (column_id);

-- Create tags table
CREATE TABLE IF NOT EXISTS tags (
  id SERIAL PRIMARY KEY,
  name VARCHAR(255) NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Create index on name for efficient lookup
CREATE INDEX idx_tags_name ON tags (name);

-- Create many-to-many relationship table for cards and tags
CREATE TABLE IF NOT EXISTS card_tags (
  card_id INTEGER NOT NULL,
  tag_id INTEGER NOT NULL,
  PRIMARY KEY (card_id, tag_id),
  FOREIGN KEY (card_id) REFERENCES cards(id) ON DELETE CASCADE,
  FOREIGN KEY (tag_id) REFERENCES tags(id) ON DELETE CASCADE
);

-- Create index on card_id and tag_id for efficient lookup
CREATE INDEX idx_card_tags_card_id ON card_tags (card_id);
CREATE INDEX idx_card_tags_tag_id ON card_tags (tag_id);