-- CREATE DATABASE contoso

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_roles
        WHERE rolname = 'appuser'
    ) THEN
        CREATE USER appuser WITH PASSWORD 'pass@word';
    END IF;
END
$$;

CREATE SCHEMA IF NOT EXISTS contosopay;

/*
CREATE TABLE IF NOT EXISTS payment.transactions
(
    id UUID PRIMARY KEY,
    amount NUMERIC(18, 2) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- ============================================================
-- PERMISSIONS
-- ============================================================

GRANT CONNECT ON DATABASE PaymentGateway TO appuser;

GRANT USAGE ON SCHEMA payment TO appuser;

GRANT SELECT, INSERT, UPDATE, DELETE
    ON ALL TABLES IN SCHEMA payment
    TO appuser;

GRANT USAGE, SELECT
    ON ALL SEQUENCES IN SCHEMA payment
    TO appuser;
*/