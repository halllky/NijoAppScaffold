using System.ComponentModel.DataAnnotations;

namespace MyApp.Core.ジョブ;

/// <summary>
/// appsettings.json のジョブに関する設定。
/// </summary>
public class JobSettings {
    /// <summary>
    /// このサーバーをジョブの実行役にするかどうか。実行役のサーバーだけが、待機中のジョブを実行し、定期実行のジョブを登録する。
    /// サーバーが複数台の場合は、1台だけを true にすること。
    /// 2台以上を true にすると、定期実行のジョブがその台数分だけ登録され、実行中のジョブが別のサーバーの起動時に異常終了と記録される。
    /// 指定を忘れたサーバーが、気付かないまま実行役になったり、実行役から外れたりしないよう、省略はできない。
    /// </summary>
    [Required]
    public bool? ExecutesJobs { get; set; }
    /// <summary>
    /// ジョブごとの作業フォルダを作るフォルダ。相対パスの場合は appsettings.json のあるフォルダからの相対パス。
    /// 作業フォルダは、実行役のサーバーがジョブの実行中だけ使い、ジョブが終わったら削除する。そのため、サーバーが複数台の場合も、このフォルダを共有ストレージにする必要はない。
    /// </summary>
    [Required]
    public string WorkDirectory { get; set; } = string.Empty;
    /// <summary>
    /// ジョブごとのスプールフォルダ（利用者がダウンロードできるファイルを置くフォルダ）を作るフォルダ。相対パスの場合は appsettings.json のあるフォルダからの相対パス。
    /// スプールフォルダはジョブの記録と同じ期間だけ残す。
    /// サーバーが複数台の場合は、どのサーバーからも読み書きできる共有ストレージ（NAS やファイルサーバーなど）にすること。
    /// 共有しないと、実行役のサーバー以外がダウンロードの要求を受けたときに、ファイルが見つからない。
    /// </summary>
    [Required]
    public string SpoolDirectory { get; set; } = string.Empty;
    /// <summary>
    /// 同時に実行するジョブの数。
    /// </summary>
    [Range(1, int.MaxValue)]
    public int MaxConcurrency { get; set; }
    /// <summary>
    /// サーバーの停止時に、実行中のジョブをキャンセルしてから終了を待つ時間（秒）。
    /// この時間内に終わらなかったジョブは、次回の起動時に中断として異常終了にする。
    /// </summary>
    [Range(1, int.MaxValue)]
    public int ShutdownTimeoutSeconds { get; set; }

    /// <summary>
    /// ジョブの作業フォルダの絶対パスを返す。
    /// </summary>
    public string Get作業フォルダ(long ジョブID) => Path.Combine(WorkDirectory, ジョブID.ToString());
    /// <summary>
    /// ジョブのスプールフォルダの絶対パスを返す。
    /// </summary>
    public string Getスプールフォルダ(long ジョブID) => Path.Combine(SpoolDirectory, ジョブID.ToString());

    /// <summary>
    /// 相対パスで指定された項目を、appsettings.json のあるフォルダを基準にした絶対パスにする。
    /// 業務処理の中では基準のフォルダが分からないので、設定を読み込んだときに呼ぶ。
    /// </summary>
    internal void ResolvePaths(string basePath) {
        if (!string.IsNullOrWhiteSpace(WorkDirectory)) {
            WorkDirectory = Path.GetFullPath(WorkDirectory, basePath);
        }
        if (!string.IsNullOrWhiteSpace(SpoolDirectory)) {
            SpoolDirectory = Path.GetFullPath(SpoolDirectory, basePath);
        }
    }
}
