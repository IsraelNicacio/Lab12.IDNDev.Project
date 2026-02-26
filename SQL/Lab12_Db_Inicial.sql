CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

CREATE TABLE "Pessoas" (
    "Id" uuid NOT NULL,
    "Nome" varchar(60) NOT NULL,
    "Documento" varchar(14) NOT NULL,
    "Email" varchar(120) NOT NULL,
    "Idade" integer NOT NULL,
    CONSTRAINT "PK_Pessoas" PRIMARY KEY ("Id")
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260226215229_Lab12_Db_inicial', '8.0.0');

COMMIT;

