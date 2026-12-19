using System.ComponentModel.DataAnnotations;

namespace MyApp.Core.通知;

/// <summary>
/// appsettings.json の通知に関する設定。
/// </summary>
public class NotificationSettings {
    /// <summary>
    /// 既読になった通知を、クリーンナップで削除するまで残しておく日数。
    /// 未読の通知は日数によらず削除しない。
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ReadRetentionDays { get; set; }
}
