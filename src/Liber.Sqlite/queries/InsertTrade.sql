-- InsertTrade.sql
-- Copyright (c) 2023-2026 Ishan Pranav. All rights reserved.
-- Licensed under the MIT License.

INSERT INTO "main"."Trade" (
    "Id",
    "SecurityId",
    "Posted",
    "Type",
    "Quantity",
    "Cost",
    "Commission"
) VALUES (
    @securityId,    
    @posted,
    @type,
    @quantity,
    @cost,
    @commission
);
