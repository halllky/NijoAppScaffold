using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo101.Migrations {
    /// <inheritdoc />
    public partial class _00011_通知の宛先を従業員への参照にする : Migration {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder) {
            migrationBuilder.RenameColumn(
                name: "宛先",
                table: "通知",
                newName: "宛先_従業員番号");

            // 外部キーを張る前に、存在しないユーザー宛ての通知を消しておく
            migrationBuilder.Sql("DELETE FROM 通知 WHERE 宛先_従業員番号 NOT IN (SELECT 従業員番号 FROM 従業員);");

            migrationBuilder.AddForeignKey(
                name: "FK_従業員_通知_X4974657",
                table: "通知",
                column: "宛先_従業員番号",
                principalTable: "従業員",
                principalColumn: "従業員番号",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder) {
            migrationBuilder.DropForeignKey(
                name: "FK_従業員_通知_X4974657",
                table: "通知");

            migrationBuilder.RenameColumn(
                name: "宛先_従業員番号",
                table: "通知",
                newName: "宛先");
        }
    }
}
