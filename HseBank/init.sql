CREATE TABLE IF NOT EXISTS accounts (
    id INT PRIMARY KEY,
    name TEXT NOT NULL,
    balance NUMERIC
);

CREATE TABLE IF NOT EXISTS categories (
    id INT PRIMARY KEY,
    name TEXT NOT NULL,
    type TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS operations (
    id INT PRIMARY KEY,
    type TEXT NOT NULL,
    bank_account_id INT REFERENCES accounts(id),
    category_id INT REFERENCES categories(id),
    amount NUMERIC,
    date TIMESTAMP,
    description TEXT
);
