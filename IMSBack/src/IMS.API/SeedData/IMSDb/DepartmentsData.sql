INSERT INTO "Departments" ("Id", "DisplayName", "TechnicalName")
VALUES ('10adf7ca-df29-403c-b69b-3af457be5caf', 'Hematology', 'Hematology')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Departments" ("Id", "DisplayName", "TechnicalName")
VALUES ('9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Chemistry')
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Departments" ("Id", "DisplayName", "TechnicalName")
VALUES ('fa2cfa0c-9e6c-4500-894a-4b1141248b17', 'Blood Bank', 'Immunohematology')
ON CONFLICT("Id") DO NOTHING;