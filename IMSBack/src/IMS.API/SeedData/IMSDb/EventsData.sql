INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('2820295a-6332-4a9f-b451-0e06d27ce310', '{"ItemId":"e3a298ab-6263-4d1b-bcec-9eb15dda3ea1","Quantity":1}', '10adf7ca-df29-403c-b69b-3af457be5caf', TIMESTAMPTZ '2025-12-21 14:31:08.732006Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('2e5fe4d2-9f51-42ec-b109-0f49c2b1b59a', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":15,"Reason":5}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-15 14:31:08.731959Z', 'item_adjusted'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('4df4242a-feed-4d51-a0c4-3d9362107626', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":9}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-17 14:31:08.731978Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('606ab626-ca60-4f12-968a-141f3cdbd7fc', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":21,"Reason":7}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-19 14:31:08.731985Z', 'item_adjusted'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('68db7137-4b6a-4a46-991f-ade3750c3a75', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":21}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-13 14:31:08.731946Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('6cc97a6c-df9e-4bac-9fac-18627d6b7bd3', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":23}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-14 14:31:08.731952Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('739f7631-e054-4c29-8a80-d80c64819c52', '{"ItemId":"e3a298ab-6263-4d1b-bcec-9eb15dda3ea1","Quantity":14}', '10adf7ca-df29-403c-b69b-3af457be5caf', TIMESTAMPTZ '2025-12-16 14:31:08.731999Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('75205a6f-f306-46ee-a283-e53ce77e2c50', '{"ItemId":"6f8b6617-e2c9-4283-a714-729fd83360b2","Quantity":1}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-10 14:31:08.731904Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('76a30618-87ca-45ab-b31a-8e89d54a28da', '{"ItemId":"e3a298ab-6263-4d1b-bcec-9eb15dda3ea1","Quantity":5,"Reason":2}', '10adf7ca-df29-403c-b69b-3af457be5caf', TIMESTAMPTZ '2025-01-08 14:31:08.732019Z', 'item_adjusted'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('797a5b4e-3f7c-44a9-841b-9c089bc4b7ae', '{"ItemId":"874eff42-0930-40ca-9199-567c9855ec69","Quantity":7}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-11-09 14:31:08.731925Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('988da57c-8cf7-437b-9704-9290272ce511', '{"ItemId":"e3a298ab-6263-4d1b-bcec-9eb15dda3ea1","Quantity":1}', '10adf7ca-df29-403c-b69b-3af457be5caf', TIMESTAMPTZ '2025-01-11 14:31:08.732026Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('a078855c-f632-40cd-9bf2-9498b11e8b1f', '{"ItemId":"874eff42-0930-40ca-9199-567c9855ec69","Quantity":7}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-11-10 14:31:08.731932Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('b06f3831-706a-42a3-94a9-68929819be6f', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":2}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-01-01 14:31:08.731993Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('d88ec12d-1556-479a-953f-e26e91f5623a', '{"ItemId":"e3a298ab-6263-4d1b-bcec-9eb15dda3ea1","Quantity":2}', '10adf7ca-df29-403c-b69b-3af457be5caf', TIMESTAMPTZ '2025-12-28 14:31:08.732012Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('d9c7c997-a895-4e55-9b65-1227dbdcd21a', '{"ItemId":"6f8b6617-e2c9-4283-a714-729fd83360b2","Quantity":8}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-18 14:31:08.731913Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('de5ea1d7-5f8c-4f6b-a75d-d08f2a40435a', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":3}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-16 14:31:08.731972Z', 'item_used'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('e1581da9-c257-4859-b97a-a8df121938af', '{"ItemId":"6f8b6617-e2c9-4283-a714-729fd83360b2","Quantity":17}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-09 14:31:08.731878Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('ed663a95-bb19-476d-b776-00db82e83453', '{"ItemId":"0c264941-74de-4ea7-b37a-c730fc16c8a8","Quantity":11}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-11-29 14:31:08.731919Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;

INSERT INTO "Events" ("Id", "Metadata", "StreamId", "Timestamp", "Type")
VALUES ('f4ef67b1-6c0b-4f9c-a243-9f833b4e2aa5', '{"ItemId":"b6fa85ed-48b2-4c5b-9deb-c01529527094","Quantity":23}', '9d2fbeac-d014-4710-b39c-9f3e5611d6f7', TIMESTAMPTZ '2025-12-12 14:31:08.73194Z', 'item_received'::e_item_event_types)
ON CONFLICT("Id") DO NOTHING;
