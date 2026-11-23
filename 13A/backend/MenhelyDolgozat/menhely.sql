-- =============================================================
--  Menhely adatbázis – ASP.NET Core MVC gyakorló feladathoz
--  MySQL 8.x / MariaDB 10.x (XAMPP) kompatibilis
-- =============================================================

DROP DATABASE IF EXISTS menhely;
CREATE DATABASE menhely
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_hungarian_ci;

USE menhely;

-- -------------------------------------------------------------
--  fajok
-- -------------------------------------------------------------
CREATE TABLE fajok (
  id   INT          NOT NULL AUTO_INCREMENT,
  nev  VARCHAR(50)  NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_fajok_nev (nev)
) ENGINE=InnoDB;

-- -------------------------------------------------------------
--  allatok
-- -------------------------------------------------------------
CREATE TABLE allatok (
  id             INT          NOT NULL AUTO_INCREMENT,
  nev            VARCHAR(50)  NOT NULL,
  faj_id         INT          NOT NULL,
  szuletesi_ev   INT          NOT NULL,
  nem            CHAR(1)      NOT NULL,          -- 'H' = hím, 'N' = nőstény
  leiras         TEXT         NULL,
  bekerules      DATE         NOT NULL,
  orokbefogadva  TINYINT(1)   NOT NULL DEFAULT 0,
  PRIMARY KEY (id),
  KEY ix_allatok_faj_id (faj_id),
  CONSTRAINT fk_allatok_fajok
    FOREIGN KEY (faj_id) REFERENCES fajok (id)
    ON UPDATE CASCADE ON DELETE RESTRICT
) ENGINE=InnoDB;

-- -------------------------------------------------------------
--  orokbefogadasok  (egy állatnak legfeljebb egy örökbefogadása lehet)
-- -------------------------------------------------------------
CREATE TABLE orokbefogadasok (
  id             INT           NOT NULL AUTO_INCREMENT,
  allat_id       INT           NOT NULL,
  gazdi_nev      VARCHAR(100)  NOT NULL,
  gazdi_telefon  VARCHAR(20)   NOT NULL,
  datum          DATE          NOT NULL,
  PRIMARY KEY (id),
  UNIQUE KEY uq_orokbefogadasok_allat_id (allat_id),
  CONSTRAINT fk_orokbefogadasok_allatok
    FOREIGN KEY (allat_id) REFERENCES allatok (id)
    ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

-- =============================================================
--  Adatok
-- =============================================================

INSERT INTO fajok (id, nev) VALUES
  (1, 'Kutya'),
  (2, 'Macska'),
  (3, 'Nyúl'),
  (4, 'Tengerimalac'),
  (5, 'Papagáj'),
  (6, 'Teknős');          -- ehhez a fajhoz nincs állat (0 db – a Fajok oldal teszteléséhez)

INSERT INTO allatok (id, nev, faj_id, szuletesi_ev, nem, leiras, bekerules, orokbefogadva) VALUES
  ( 1, 'Bodri',   1, 2019, 'H', 'Nyugodt, gyerekbarát keverék. Szeret sétálni.',                 '2024-03-12', 1),
  ( 2, 'Füge',    1, 2022, 'N', 'Energikus fiatal szuka, sok mozgást igényel.',                   '2025-06-02', 0),
  ( 3, 'Rex',     1, 2016, 'H', 'Idősebb németjuhász keverék, nyugodt környezetbe ajánlott.',     '2023-11-20', 0),
  ( 4, 'Maszat',  1, 2023, 'H', 'Kistermetű, kedves, más kutyákkal jól kijön.',                   '2025-09-15', 1),
  ( 5, 'Csoki',   1, 2021, 'N', NULL,                                                              '2026-02-08', 0),
  ( 6, 'Cirmi',   2, 2020, 'N', 'Bújós cica, lakásban tartható.',                                 '2024-08-01', 1),
  ( 7, 'Morzsa',  2, 2024, 'H', 'Játékos kandúr, ivartalanított.',                                '2025-01-19', 0),
  ( 8, 'Pamacs',  2, 2018, 'H', 'Hosszú szőrű, rendszeres fésülést igényel.',                     '2023-05-30', 0),
  ( 9, 'Luna',    2, 2022, 'N', 'Félénk, türelmes gazdit keres.',                                 '2025-10-04', 1),
  (10, 'Tappancs',2, 2025, 'N', 'Kölyök cica, oltva.',                                            '2026-04-22', 0),
  (11, 'Fülöp',   3, 2023, 'H', 'Törpenyúl, szobatiszta.',                                        '2025-03-11', 0),
  (12, 'Hópihe',  3, 2024, 'N', 'Fehér, piros szemű nyuszi.',                                     '2025-12-01', 1),
  (13, 'Répa',    3, 2022, 'H', NULL,                                                              '2026-05-17', 0),
  (14, 'Bolyhos', 4, 2024, 'N', 'Párban tartandó, Cukorkával együtt adható.',                     '2025-07-07', 0),
  (15, 'Cukorka', 4, 2024, 'N', 'Párban tartandó, Bolyhossal együtt adható.',                     '2025-07-07', 0),
  (16, 'Kokó',    5, 2017, 'H', 'Hullámos papagáj, néhány szót beszél.',                          '2024-10-10', 0),
  (17, 'Kiwi',    5, 2021, 'N', 'Nimfapapagáj, kézhez szoktatott.',                               '2026-01-25', 1),
  (18, 'Zsemle',  1, 2020, 'N', 'Labrador keverék, imád apportírozni.',                           '2026-07-03', 0);

INSERT INTO orokbefogadasok (id, allat_id, gazdi_nev, gazdi_telefon, datum) VALUES
  (1,  1, 'Kovács Anna',     '+36 30 123 4567', '2024-05-02'),
  (2,  6, 'Nagy Péter',      '+36 20 987 6543', '2024-09-14'),
  (3,  4, 'Szabó Eszter',    '+36 70 555 1212', '2025-10-30'),
  (4,  9, 'Horváth Gábor',   '+36 30 444 8899', '2025-12-18'),
  (5, 12, 'Tóth Lilla',      '+36 20 321 7654', '2026-02-11'),
  (6, 17, 'Varga Bence',     '+36 70 246 1357', '2026-03-05');
