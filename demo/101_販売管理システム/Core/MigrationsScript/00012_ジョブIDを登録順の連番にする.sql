BEGIN TRANSACTION;
DROP INDEX "IX_ジョブ_状態_登録日時";

CREATE TEMP TABLE ジョブID対応 AS
    SELECT ジョブID AS 旧ID, ROW_NUMBER() OVER (ORDER BY CreatedAt, ジョブID) AS 新ID FROM ジョブ;
UPDATE ジョブ SET ジョブID = (SELECT 新ID FROM ジョブID対応 WHERE 旧ID = ジョブ.ジョブID);
DROP TABLE ジョブID対応;

CREATE INDEX "IX_ジョブ_状態_ジョブID" ON "ジョブ" ("状態", "ジョブID");

CREATE TABLE "ef_temp_ジョブ" (
    "ジョブID" INTEGER NOT NULL CONSTRAINT "PK_ジョブ" PRIMARY KEY AUTOINCREMENT,
    "種類" TEXT NOT NULL,
    "引数" TEXT NULL,
    "状態" INTEGER NOT NULL,
    "起動したユーザー" TEXT NULL,
    "開始日時" TEXT NULL,
    "終了日時" TEXT NULL,
    "実行したサーバー" TEXT NULL,
    "結果メッセージ" TEXT NULL,
    "CreatedAt" TEXT NULL,
    "CreateUser" TEXT NULL,
    "UpdatedAt" TEXT NULL,
    "UpdateUser" TEXT NULL,
    "Version" INTEGER NOT NULL
);

INSERT INTO "ef_temp_ジョブ" ("ジョブID", "CreateUser", "CreatedAt", "UpdateUser", "UpdatedAt", "Version", "実行したサーバー", "引数", "状態", "種類", "終了日時", "結果メッセージ", "起動したユーザー", "開始日時")
SELECT "ジョブID", "CreateUser", "CreatedAt", "UpdateUser", "UpdatedAt", "Version", "実行したサーバー", "引数", "状態", "種類", "終了日時", "結果メッセージ", "起動したユーザー", "開始日時"
FROM "ジョブ";

COMMIT;

PRAGMA foreign_keys = 0;

BEGIN TRANSACTION;
DROP TABLE "ジョブ";

ALTER TABLE "ef_temp_ジョブ" RENAME TO "ジョブ";

COMMIT;

PRAGMA foreign_keys = 1;

BEGIN TRANSACTION;
CREATE INDEX "IX_ジョブ_状態_ジョブID" ON "ジョブ" ("状態", "ジョブID");

COMMIT;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261220014431_00012_ジョブIDを登録順の連番にする', '10.0.12');

