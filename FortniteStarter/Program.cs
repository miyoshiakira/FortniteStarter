using System;
using System.Diagnostics;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main(string[] args)
    {
        var keyStr = "何かキーを入力してください。";

        Console.WriteLine("Fortnite起動準備開始");
        Console.WriteLine($"今から確認作業に入ります。{keyStr}");
        Console.ReadKey();

        Console.WriteLine("Windowsキーは無効化しましたか？");
        Console.WriteLine($"Windowsキーを無効化したら、{keyStr}");
        Console.ReadKey();

        Console.WriteLine("モニターの赤い点は有効化しましたか？");
        Console.WriteLine($"モニターの赤い点を有効化したら、{keyStr}");
        Console.ReadKey();

        Console.WriteLine($"Fortniteを起動します。よろしければ{keyStr}");
        Console.ReadKey();

        Console.WriteLine("OBSをインスタントリプレイとして起動します");
        Console.ReadKey();

        var obsl = new ObsReplayBufferLauncher();
        await obsl.LaunchAndStartReplayBuffer();

        try
        {
            // URIを実行
            string uri = "com.epicgames.launcher://apps/fn%3A4fe75bbc5a674f4f9b356b5c90567da5%3AFortnite?action=launch&silent=true";
            // ProcessStartInfo を使用して、明示的に設定
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = uri,
                UseShellExecute = true, // シェルを使って起動することを明示的に指示
                WorkingDirectory = "" // 作業ディレクトリを空にするか、指定しない
            };
            Process.Start(psi);
            Console.WriteLine($"Fortniteを実行しました。");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"URIの実行中にエラーが発生しました: {ex.Message}");
            Console.WriteLine("Epic Games Launcherがインストールされているか、またはURIスキーマが正しく関連付けられているか確認してください。");
        }

        Console.WriteLine("何かキーを押すと終了します...");
        Console.ReadKey();
    }
}