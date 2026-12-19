using Microsoft.EntityFrameworkCore;

namespace MyApp;

partial class OverridedDbContext {

    protected override void OnModelCreating通知(ModelBuilder modelBuilder) {
        base.OnModelCreating通知(modelBuilder);

        // 未読の件数は画面を移動するたびに数えるので、宛先と既読日時で引けるようにする。
        // nijo.xml では一意でないインデックスを定義できないので、ここで定義する
        modelBuilder.Entity<通知DbEntity>()
            .HasIndex(e => new { e.宛先_従業員番号, e.既読日時 })
            .HasDatabaseName("IX_通知_宛先_既読日時");

        // ユーザーを削除したら、そのユーザー宛ての通知も一緒に削除する。
        // nijo.xml の外部参照は削除時に何もしない（NoAction）ので、通知が残っているユーザーを削除できるよう、ここで上書きする
        modelBuilder.Entity<通知DbEntity>()
            .HasOne(e => e.宛先)
            .WithMany(e => e.RefFrom通知_宛先)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
