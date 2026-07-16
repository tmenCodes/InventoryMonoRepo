INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('0c264941-74de-4ea7-b37a-c730fc16c8a8', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Glucose', DATE '2026-06-07', 'Glucose', 'Glucose', FALSE, TRUE, '3SK20-BP3D9SK', 10, 25)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('3ed791eb-7570-4fef-9e1b-4dfff5c3565c', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Definitely not VitaminD-25-OH', DATE '2026-06-07', 'VitD', 'Vitamin D', TRUE, FALSE, 'QO-2DJ20-SXC-293-DJ', 5, 20)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('41410307-36c0-413a-b1fc-969375427f38', 1, '10adf7ca-df29-403c-b69b-3af457be5caf', 'DSL Water', DATE '2025-06-07', 'DSL', 'DSL, Concentrated', TRUE, FALSE, 'BMNUS-FLK2', 3, 7)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('5247cc46-8559-4bfc-9b74-28b7619c5e84', 3, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Fluorolyzer', DATE '2025-06-07', 'Fluorolyzer', 'Fluorolyzer', TRUE, FALSE, 'OPLCSI24SJ1ZA', 4, 10)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('52997c4f-5209-4ffa-a54c-3df51f3a58b6', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Calcium', DATE '2025-06-07', 'Calcium', 'Calcium, Total', TRUE, FALSE, '38DKL-2KD-1AS8DF-DJK2', 20, 40)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('6f8b6617-e2c9-4283-a714-729fd83360b2', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Glucose', DATE '2025-06-07', 'Glucose', 'Glucose', TRUE, FALSE, 'CNQIDC-JDWUAJD2D7S', 10, 25)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('7f44ed4d-8c47-428f-9115-059550bd0361', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Progesterone', DATE '2025-07-07', 'Progesterone', 'Progesterone', TRUE, FALSE, 'BVN20S-2JKSD-1J83', 2, 10)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('874eff42-0930-40ca-9199-567c9855ec69', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Glucose', DATE '2025-08-07', 'Glucose', 'Glucose', FALSE, FALSE, 'BKDO-ASK29KS', 10, 25)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('b6fa85ed-48b2-4c5b-9deb-c01529527094', 1, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'TSH, Total', DATE '2025-06-07', 'TSH', 'Thyroid Stimulating Hormone', TRUE, FALSE, 'ASLKDI2-XK3-SK12', 5, 15)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('b76257e4-056b-43e8-b9c1-b047a1082dc3', 15, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Microscope coverslips, square', DATE '2025-06-07', 'Coverslips', 'Coverslips, square', TRUE, FALSE, '8739DM2', 25, 50)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Items" ("Id", "CountPerShippingBox", "DepartmentId", "Description", "ExpirationDate", "DisplayName", "TechnicalName", "IsCurrent", "IsNew", "LotNumber", "CriticalThreshold", "WarningThreshold")
VALUES ('e3a298ab-6263-4d1b-bcec-9eb15dda3ea1', 1, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Methanol', DATE '2025-06-07', 'Methanol', 'Methanol', TRUE, FALSE, 'DNVIE-854-DFW-82ZGJ', 5, 30)
ON CONFLICT("Id") DO NOTHING;
