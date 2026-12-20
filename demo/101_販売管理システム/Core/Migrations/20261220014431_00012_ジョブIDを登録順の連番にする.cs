using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo101.Migrations {
    /// <inheritdoc />
    public partial class _00012_ジョブIDを登録順の連番にする : Migration {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder) {
            migrationBuilder.DropIndex(
                name: "IX_ジョブ_状態_登録日時",
                table: "ジョブ");

            // 列の型を変えると、今の値がそのまま新しい列に入る。今のジョブ ID は GUID の文字列で整数の列に入らないので、先に登録順の連番に振り直しておく。
            // 作業フォルダの直下にある、振り直す前の ID の名前のフォルダは、クリーンナップで削除される
            migrationBuilder.Sql("""
                CREATE TEMP TABLE ジョブID対応 AS
                    SELECT ジョブID AS 旧ID, ROW_NUMBER() OVER (ORDER BY CreatedAt, ジョブID) AS 新ID FROM ジョブ;
                UPDATE ジョブ SET ジョブID = (SELECT 新ID FROM ジョブID対応 WHERE 旧ID = ジョブ.ジョブID);
                DROP TABLE ジョブID対応;
                """);

            migrationBuilder.AlterColumn<long>(
                name: "ジョブID",
                table: "ジョブ",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "TEXT")
                .Annotation("Sqlite:Autoincrement", true);

            migrationBuilder.CreateIndex(
                name: "IX_ジョブ_状態_ジョブID",
                table: "ジョブ",
                columns: new[] { "状態", "ジョブID" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) {
            migrationBuilder.DropIndex(
                name: "IX_ジョブ_状態_ジョブID",
                table: "ジョブ");

            migrationBuilder.AlterColumn<string>(
                name: "ジョブID",
                table: "ジョブ",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(long),
                oldType: "INTEGER")
                .OldAnnotation("Sqlite:Autoincrement", true);

            migrationBuilder.CreateIndex(
                name: "IX_ジョブ_状態_登録日時",
                table: "ジョブ",
                columns: new[] { "状態", "CreatedAt" });
        }
    }
}
