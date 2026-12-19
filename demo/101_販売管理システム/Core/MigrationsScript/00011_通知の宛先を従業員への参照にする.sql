BEGIN TRANSACTION;
ALTER TABLE "通知" RENAME COLUMN "宛先" TO "宛先_従業員番号";

DELETE FROM 通知 WHERE 宛先_従業員番号 NOT IN (SELECT 従業員番号 FROM 従業員);

CREATE TABLE "ef_temp_通知" (
    "通知ID" TEXT NOT NULL CONSTRAINT "PK_通知" PRIMARY KEY,
    "宛先_従業員番号" TEXT NOT NULL,
    "本文" TEXT NOT NULL,
    "リンク先" TEXT NULL,
    "既読日時" TEXT NULL,
    "CreatedAt" TEXT NULL,
    "CreateUser" TEXT NULL,
    "UpdatedAt" TEXT NULL,
    "UpdateUser" TEXT NULL,
    "Version" INTEGER NOT NULL,
    CONSTRAINT "FK_従業員_通知_X4974657" FOREIGN KEY ("宛先_従業員番号") REFERENCES "従業員" ("従業員番号") ON DELETE CASCADE
);

INSERT INTO "ef_temp_通知" ("通知ID", "CreateUser", "CreatedAt", "UpdateUser", "UpdatedAt", "Version", "リンク先", "宛先_従業員番号", "既読日時", "本文")
SELECT "通知ID", "CreateUser", "CreatedAt", "UpdateUser", "UpdatedAt", "Version", "リンク先", "宛先_従業員番号", "既読日時", "本文"
FROM "通知";

COMMIT;

PRAGMA foreign_keys = 0;

BEGIN TRANSACTION;
DROP TABLE "通知";

ALTER TABLE "ef_temp_通知" RENAME TO "通知";

COMMIT;

PRAGMA foreign_keys = 1;

BEGIN TRANSACTION;
CREATE INDEX "IX_通知_宛先_既読日時" ON "通知" ("宛先_従業員番号", "既読日時");

COMMIT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261219065939_00011_通知の宛先を従業員への参照にする', '10.0.12');

