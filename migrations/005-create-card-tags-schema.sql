-- migrations/005-create-card-tags-schema.sql

-- Create the card_tags table to establish a many-to-many relationship between cards and tags
CREATE TABLE IF NOT EXISTS card_tags (
  card_id INTEGER NOT NULL,
  tag_id INTEGER NOT NULL,
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (card_id, tag_id),
  FOREIGN KEY (card_id) REFERENCES cards(id) ON DELETE CASCADE,
  FOREIGN KEY (tag_id) REFERENCES tags(id) ON DELETE CASCADE
);

-- Create an index on card_id for efficient querying
CREATE INDEX idx_card_tags_card_id ON card_tags(card_id);

-- Create an index on tag_id for efficient querying
CREATE INDEX idx_card_tags_tag_id ON card_tags(tag_id);