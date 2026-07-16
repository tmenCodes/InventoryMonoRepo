INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('0c264941-74de-4ea7-b37a-c730fc16c8a8', 1, 10, 11, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Glucose', 'Glucose', TIMESTAMPTZ '2023-06-07 14:31:18.247611Z', FALSE, TRUE, TIMESTAMPTZ '2025-11-29 14:31:18.247616Z', NULL, '3SK20-BP3D9SK', 25)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('3ed791eb-7570-4fef-9e1b-4dfff5c3565c', 1, 5, 20, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Definitely not VitaminD-25-OH', 'VitD', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, 'QO-2DJ20-SXC-293-DJ', 20)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('41410307-36c0-413a-b1fc-969375427f38', 1, 3, 15, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Hematology', 'DSL Water', 'DSL', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, 'BMNUS-FLK2', 7)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('5247cc46-8559-4bfc-9b74-28b7619c5e84', 3, 4, 22, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Hematology', 'Fluorolyzer', 'Fluorolyzer', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, 'OPLCSI24SJ1ZA', 10)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('52997c4f-5209-4ffa-a54c-3df51f3a58b6', 1, 20, 30, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Calcium', 'Calcium', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, '38DKL-2KD-1AS8DF-DJK2', 20)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('6f8b6617-e2c9-4283-a714-729fd83360b2', 1, 10, 10, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Glucose', 'Glucose', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, TIMESTAMPTZ '2022-12-09 14:31:18.247616Z', TIMESTAMPTZ '2022-12-18 14:31:18.247616Z', 'CNQIDC-JDWUAJD2D7S', 25)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('7f44ed4d-8c47-428f-9115-059550bd0361', 1, 2, 20, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Progeseterone', 'Progesterone', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, 'BVN20S-2JKSD-1J83', 10)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('874eff42-0930-40ca-9199-567c9855ec69', 1, 10, 0, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'Glucose', 'Glucose', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', FALSE, FALSE, TIMESTAMPTZ '2022-11-09 14:31:18.247623Z', TIMESTAMPTZ '2022-11-10 09:31:18.247617-06:00', 'BKDO-ASK29KS', 25)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('b6fa85ed-48b2-4c5b-9deb-c01529527094', 1, 5, 23, '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', 'Chemistry', 'TSH, Total', 'TSH', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, TIMESTAMPTZ '2022-12-16 14:31:18.247614Z', TIMESTAMPTZ '2022-12-12 14:31:18.247614Z', 'ASLKDI2-XK3-SK12', 15)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('b76257e4-056b-43e8-b9c1-b047a1082dc3', 15, 25, 0, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Hematology', 'Coverslips, square', 'Coverslips', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, NULL, NULL, '8739DM2', 50)
ON CONFLICT("ItemId") DO NOTHING;

INSERT INTO "ItemQuantityProjections" ("ItemId", "CountPerShippingBox", "CriticalThreshold", "CurrentQuantity", "DepartmentId", "DepartmentName", "Description", "DisplayName", "Expiration", "IsCurrent", "IsNew", "LastReceived", "LastUsed", "LotNumber", "WarningThreshold")
VALUES ('e3a298ab-6263-4d1b-bcec-9eb15dda3ea1', 1, 5, 4, '10adf7ca-df29-403c-b69b-3af457be5caf', 'Hematology', 'Methanol', 'Methanol', TIMESTAMPTZ '2025-06-07 14:31:18.247611Z', TRUE, FALSE, TIMESTAMPTZ '2022-12-16 14:31:18.247624Z', TIMESTAMPTZ '2023-01-11 14:31:18.247624Z', 'DNVIE-854-DFW-82ZGJ', 30)
ON CONFLICT("ItemId") DO NOTHING;
