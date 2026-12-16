DROP TABLE IF EXISTS karyawan, departemen, jabatan CASCADE;
DROP SEQUENCE IF EXISTS karyawan_seq;

CREATE TABLE departemen (
    id_dep          SERIAL PRIMARY KEY,
    nama_departemen VARCHAR(50) NOT NULL
);

CREATE TABLE jabatan (
    id_jabatan   SERIAL PRIMARY KEY,
    nama_jabatan VARCHAR(50) NOT NULL,
    salary       NUMERIC(12,2) NOT NULL
);

CREATE SEQUENCE karyawan_seq;

CREATE TABLE karyawan (
    id_karyawan   CHAR(10) PRIMARY KEY DEFAULT 'K' || nextval('karyawan_seq'),
    nama_karyawan VARCHAR(50) NOT NULL,
    id_dep        INT NOT NULL REFERENCES departemen(id_dep),
    id_jabatan    INT NOT NULL REFERENCES jabatan(id_jabatan)
);

INSERT INTO departemen (nama_departemen) VALUES
('HR'), ('Engineer'), ('Developer'), ('Product Manager'), ('Finance');

INSERT INTO jabatan (nama_jabatan, salary) VALUES
('Staff', 5000000),
('Supervisor', 8000000),
('Manager', 12000000);

CREATE OR REPLACE FUNCTION kr_select()
RETURNS TABLE (id_karyawan VARCHAR, nama_karyawan VARCHAR, id_dep INT, nama_departemen VARCHAR,
               id_jabatan INT, nama_jabatan VARCHAR, salary NUMERIC)
LANGUAGE sql AS $$
    SELECT k.id_karyawan::VARCHAR, k.nama_karyawan, d.id_dep, d.nama_departemen,
           j.id_jabatan, j.nama_jabatan, j.salary
    FROM karyawan k
    JOIN departemen d ON d.id_dep = k.id_dep
    JOIN jabatan j ON j.id_jabatan = k.id_jabatan
    ORDER BY length(trim(k.id_karyawan)), k.id_karyawan;
$$;

CREATE OR REPLACE FUNCTION kr_insert(p_nama VARCHAR, p_id_dep INT, p_id_jabatan INT)
RETURNS VARCHAR
LANGUAGE sql AS $$
    INSERT INTO karyawan (nama_karyawan, id_dep, id_jabatan)
    VALUES (p_nama, p_id_dep, p_id_jabatan)
    RETURNING id_karyawan::VARCHAR;
$$;

CREATE OR REPLACE FUNCTION kr_update(p_id VARCHAR, p_nama VARCHAR, p_id_dep INT, p_id_jabatan INT)
RETURNS VARCHAR
LANGUAGE sql AS $$
    UPDATE karyawan
    SET nama_karyawan = p_nama, id_dep = p_id_dep, id_jabatan = p_id_jabatan
    WHERE id_karyawan = p_id
    RETURNING id_karyawan::VARCHAR;
$$;

CREATE OR REPLACE FUNCTION kr_delete(p_id VARCHAR)
RETURNS VARCHAR
LANGUAGE sql AS $$
    DELETE FROM karyawan WHERE id_karyawan = p_id
    RETURNING id_karyawan::VARCHAR;
$$;
