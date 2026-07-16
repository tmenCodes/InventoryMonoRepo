INSERT INTO "Instruments" ("Id", "DepartmentId", "DisplayName", "TechnicalName")
VALUES ('21354cb9-6032-44fc-9d5a-b80b1c1ffb3f', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Cobas e602', 'Cobas e602')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Instruments" ("Id", "DepartmentId", "DisplayName", "TechnicalName")
VALUES ('3432e0b1-1bc0-4780-b1ff-77fcfa7c4ecc', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Cobas 8100', 'Cobas 8100')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Instruments" ("Id", "DepartmentId", "DisplayName", "TechnicalName")
VALUES ('957d8fdc-0643-435a-8bfd-adc35b1e5e74', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Cobas c502', 'Cobas c502')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Instruments" ("Id", "DepartmentId", "DisplayName", "TechnicalName")
VALUES ('988be50d-4f80-4963-81d9-2a41714269c7', '10adf7ca-df29-403c-b69b-3af457be5caf', 'XN-1000 A', 'XN-1000 A')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Instruments" ("Id", "DepartmentId", "DisplayName", "TechnicalName")
VALUES ('c1551ac5-1296-4b8a-b526-8728725b37be', '10adf7ca-df29-403c-b69b-3af457be5caf', 'XN-1000 B', 'XN-1000 B')
ON CONFLICT("Id") DO NOTHING;
