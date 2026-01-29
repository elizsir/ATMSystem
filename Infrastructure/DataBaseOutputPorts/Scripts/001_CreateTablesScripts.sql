CREATE TABLE IF NOT EXISTS accounts(
    id UUID PRIMARY KEY,
    password VARCHAR(100),
    balance DECIMAL(18, 2) DEFAULT 0.00
);

CREATE TABLE IF NOT EXISTS system_password(
    password VARCHAR(100) PRIMARY KEY
);

CREATE TABLE IF NOT EXISTS admins(
    id UUID PRIMARY KEY,
    password VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS users(
    id UUID PRIMARY KEY,
    account_id UUID REFERENCES accounts(id) ON DELETE CASCADE,
    password VARCHAR(100)
);

CREATE TABLE IF NOT EXISTS transactions(
    account_id UUID REFERENCES accounts(id) ON DELETE CASCADE,
    amount  DECIMAL(18, 2),
    operation VARCHAR(100)
);

INSERT INTO system_password(password) VALUES ('1234');