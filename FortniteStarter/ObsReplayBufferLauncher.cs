using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using OBSWebsocketDotNet;
using OBSWebsocketDotNet.Communication; // ライブラリのusing宣言

public class ObsReplayBufferLauncher
{
    // OBSの実行ファイルパス（ご自身の環境に合わせてください）
    private const string ObsExePath = @"C:\Program Files\obs-studio\bin\64bit\obs64.exe";
    public OBSWebsocket obs = new OBSWebsocket();
    public async Task LaunchAndStartReplayBuffer()
    {
        // 1. OBSを起動する
        if (!LaunchObs())
        {
            return; // 起動に失敗したら終了
        }

        // 2. OBSの初期化を待つ (少し待機しないとWebSocket接続に失敗することがある)
        int max = 5;
        for (int i = 0; i < max; i++)
        {
            Console.WriteLine(@$"OBSの起動を待っています ({max - i}秒)...");
            await Task.Delay(1000);
        }

        // 3. obs-websocket経由でリプレイバッファを開始する
        StartReplayBufferAsync();
    }

    private static bool LaunchObs()
    {
        if (!File.Exists(ObsExePath))
        {
            Console.WriteLine($"エラー: OBSの実行ファイルが見つかりません。パス: {ObsExePath}");
            return false;
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = ObsExePath,
                WorkingDirectory = Path.GetDirectoryName(ObsExePath), // 作業ディレクトリを正しく設定
                UseShellExecute = true
            };

            Process.Start(startInfo);
            Console.WriteLine("OBSを起動しました。");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OBSの起動中にエラーが発生しました: {ex.Message}");
            return false;
        }
    }

    private void StartReplayBufferAsync()
    {
        // 1. イベントが発生した時に呼び出すメソッドを「購読」登録します。
        obs.Connected += OnObsConnected; // 接続成功時にOnObsConnectedを呼び出す
        obs.Disconnected += OnObsDisConnected; // 接続成功時にOnObsConnectedを呼び出す
        // 正しい形式のWebSocket URL
        string websocketUrl = "ws://127.0.0.1:4455";

        // 提供されたパスワード
        string websocketPassword = "musi1379";
        try
        {
            // OBSに接続
            obs.ConnectAsync(websocketUrl, websocketPassword);
        }
        catch (AuthFailureException)
        {
            Console.WriteLine("OBSへの接続に失敗: 認証エラー。パスワードを確認してください。");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"OBSへの接続または操作中にエラーが発生しました: {ex.Message}");
        }
    }

    private void OnObsConnected(object? sender, EventArgs e)
    {
        Console.WriteLine("★★ 接続成功！ ★★");
        // ここでリプレイバッファ開始など、接続後にやりたい処理を記述します。
        // _obs.StartReplayBuffer(); // メソッド名はバージョンにより異なります
        Console.WriteLine("OBSに接続しました。リプレイバッファを開始します。");

        // ★ リプレイバッファを開始するAPIを呼び出す
        obs.StartReplayBuffer();

        Console.WriteLine("リプレイバッファを開始しました。");
        obs.Disconnect();
    }

    /// <summary>
    /// 接続切断時に発動するメソッド
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void OnObsDisConnected(object? sender, ObsDisconnectionInfo e)
    {
        Console.WriteLine("OBSから切断されました。");
    }
}