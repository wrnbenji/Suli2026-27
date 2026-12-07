-- =============================================================
--  Autókölcsönző adatbázis – GUID + DTO gyakorló feladathoz
--  MySQL 8.x / MariaDB 10.x (XAMPP) kompatibilis
--
--  Minden táblában két azonosító van:
--    id   : belső, auto increment elsődleges kulcs (idegen kulcsokhoz)
--    guid : külső azonosító (URL-ekben, űrlapokon ezt használjuk)
-- =============================================================

DROP DATABASE IF EXISTS autokolcsonzo;
CREATE DATABASE autokolcsonzo
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_hungarian_ci;

USE autokolcsonzo;

-- -------------------------------------------------------------
--  autok
-- -------------------------------------------------------------
CREATE TABLE autok (
  id          INT           NOT NULL AUTO_INCREMENT,
  guid        CHAR(36)      NOT NULL,
  rendszam    VARCHAR(10)   NOT NULL,
  marka       VARCHAR(50)   NOT NULL,
  modell      VARCHAR(50)   NOT NULL,
  evjarat     INT           NOT NULL,
  uzemanyag   VARCHAR(20)   NOT NULL,          -- benzin / dízel / hibrid / elektromos
  napi_dij    INT           NOT NULL,          -- Ft / nap
  PRIMARY KEY (id),
  UNIQUE KEY uq_autok_guid (guid),
  UNIQUE KEY uq_autok_rendszam (rendszam)
) ENGINE=InnoDB;

-- -------------------------------------------------------------
--  ugyfelek
-- -------------------------------------------------------------
CREATE TABLE ugyfelek (
  id             INT           NOT NULL AUTO_INCREMENT,
  guid           CHAR(36)      NOT NULL,
  nev            VARCHAR(100)  NOT NULL,
  email          VARCHAR(100)  NOT NULL,
  telefon        VARCHAR(20)   NOT NULL,
  varos          VARCHAR(50)   NOT NULL,
  regisztracio   DATE          NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_ugyfelek_guid (guid),
  UNIQUE KEY uq_ugyfelek_email (email)
) ENGINE=InnoDB;

-- -------------------------------------------------------------
--  kolcsonzesek  (a későbbi feladatokhoz; a kiinduló kód még nem használja)
-- -------------------------------------------------------------
CREATE TABLE kolcsonzesek (
  id          INT       NOT NULL AUTO_INCREMENT,
  guid        CHAR(36)  NOT NULL,
  auto_id     INT       NOT NULL,
  ugyfel_id   INT       NOT NULL,
  kezdet      DATE      NOT NULL,
  napok       INT       NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_kolcsonzesek_guid (guid),
  KEY ix_kolcsonzesek_auto (auto_id),
  KEY ix_kolcsonzesek_ugyfel (ugyfel_id),
  CONSTRAINT fk_kolcsonzesek_autok   FOREIGN KEY (auto_id)   REFERENCES autok (id),
  CONSTRAINT fk_kolcsonzesek_ugyfelek FOREIGN KEY (ugyfel_id) REFERENCES ugyfelek (id)
) ENGINE=InnoDB;

-- =============================================================
--  Adatok
-- =============================================================

INSERT INTO autok (id, guid, rendszam, marka, modell, evjarat, uzemanyag, napi_dij) VALUES
  (1, '6513270e-269e-4d37-b2a7-4de452e6b438', 'ABC-123', 'Toyota', 'Corolla', 2019, 'benzin', 12000),
  (2, 'd23f0824-128b-4f33-8c5c-7fd0a6a3a450', 'AEX-457', 'Suzuki', 'Vitara', 2021, 'hibrid', 14500),
  (3, '9531985d-5d9d-49f8-9818-e811892f902b', 'MKT-902', 'Skoda', 'Octavia', 2018, 'dízel', 11000),
  (4, '36f675cc-81e7-4ef5-a8e2-5d940ed90475', 'AA-BC-101', 'Volkswagen', 'ID.3', 2023, 'elektromos', 18000),
  (5, '6b0d549b-6f03-475a-9600-a35a099950d8', 'RTZ-318', 'Opel', 'Astra', 2017, 'benzin', 9500),
  (6, '8d116ece-1738-47d9-bd9c-172411e20b8f', 'AB-CD-202', 'Tesla', 'Model 3', 2024, 'elektromos', 25000),
  (7, '90c192cf-d3ac-44af-8f21-ddb66cad4a26', 'PLM-640', 'Ford', 'Focus', 2020, 'dízel', 11500),
  (8, 'a170b338-3926-4059-b28c-105d1fb17c23', 'AA-XY-303', 'Dacia', 'Spring', 2022, 'elektromos', 10000);

INSERT INTO ugyfelek (id, guid, nev, email, telefon, varos, regisztracio) VALUES
  (1, '0fd630f1-f29d-4da9-953f-48f1a09f76b5', 'Kiss Péter', 'kiss.peter@example.hu', '+36 30 111 2233', 'Sopron', '2025-02-14'),
  (2, '0cb1e29c-658c-4a14-95e6-0af593bd04cf', 'Nagy Éva', 'nagy.eva@example.hu', '+36 20 444 5566', 'Győr', '2025-04-03'),
  (3, '8e81973e-0bec-47b0-b898-d190f9ebdacc', 'Horváth Bence', 'horvath.bence@example.hu', '+36 70 777 8899', 'Sopron', '2025-06-21'),
  (4, '6b4cb242-4a23-4596-a217-beaddbc496cb', 'Szabó Anna', 'szabo.anna@example.hu', '+36 30 222 3344', 'Fertőd', '2025-09-09'),
  (5, '92276658-1e27-41c0-8a6a-63ec24ede6a4', 'Tóth Gergely', 'toth.gergely@example.hu', '+36 20 555 6677', 'Kapuvár', '2026-01-17'),
  (6, 'ae97ba94-d0ed-482f-8f6d-05584ef8aa38', 'Varga Réka', 'varga.reka@example.hu', '+36 70 888 9900', 'Sopron', '2026-03-30');

INSERT INTO kolcsonzesek (id, guid, auto_id, ugyfel_id, kezdet, napok) VALUES
  (1, '923a7369-94e3-4f91-9a61-dbe22e44158b', 1, 1, '2025-07-01', 3),
  (2, '18f135d2-5f55-4203-b018-50c5a38fd547', 4, 2, '2025-08-12', 5),
  (3, '907a70c3-1012-4037-b64c-e4228c38fb29', 2, 3, '2025-12-05', 6),
  (4, '7f150524-34b9-45df-9e77-69b10f4205b4', 6, 4, '2026-12-07', 7),
  (5, 'c6f87718-6d76-407e-881e-d162ae2eb154', 1, 5, '2026-04-02', 1),
  (6, 'ec66a787-95e7-41d1-b731-af10506bf2ef', 7, 1, '2026-12-05', 4),
  (7, '3f98e277-4cbd-47ad-9c90-a9587403e430', 4, 6, '2026-06-01', 2),
  (8, 'c7a2ea20-b2f1-4c94-ae05-319acb5c7427', 3, 2, '2026-09-10', 3);
