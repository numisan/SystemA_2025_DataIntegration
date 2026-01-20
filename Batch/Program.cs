using System.Runtime.CompilerServices;
using static System.Net.WebRequestMethods;

using Renci.SshNet;
using System;
using System.IO;

using log4net;
[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]


internal class Program
{
    static string server = "10.12.200.42";
    static string user = "sftpuser";
    static string keyPath = @"C:\Users\hukur\.ssh\id_ed25519";
    static string passphrase = "ncc";
   

    // 画像のディレクトリ構造に基づいたパス設定
    static string rootDir = @"D:\SystemA";
    static string logDir = Path.Combine(rootDir, "log");

    // 送信関連
    static string sndDir = Path.Combine(rootDir, "snd");
    static string sndArchiveDir = Path.Combine(sndDir, "archive"); // 送信済みフォルダ

    // 受信関連
    static string rcvDir = Path.Combine(rootDir, "rcv");
    static string rcvArchiveDir = Path.Combine(rcvDir, "archive"); // 受信済みフォルダ
    static string rcvErrorDir = Path.Combine(rcvDir, "error");     // エラーファイルフォルダ

    /// <summary>
    /// ログ出力
    /// </summary>
    static public ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().Name);



    private static void Main(string[] args)
    {
        string filePath = @"D:\SystemA\rcv\0000000120260115093000";
        /// <summary>
        /// バイナリファイルの中身をカンマ区切りで出力する
        ///</summary>
        using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        {
            using (BinaryReader reader = new BinaryReader(stream))
            {
                try
                {


                    int count = 0;
                    byte[] record = new byte[20];

                    while (reader.Read(record, 0, 20) > 0)
                    {
                        count++;

                        string col1 = BitConverter.ToString(record, 0, 4).Replace("-", "");
                        Console.Write($"{col1},");

                        string col2 = BitConverter.ToString(record, 4, 2).Replace("-", "");
                        Console.Write($"{col2},");

                        string col3 = BitConverter.ToString(record, 6, 4).Replace("-", "");
                        Console.Write($"{col3},");

                        string col4Hex = BitConverter.ToString(record, 10, 4).Replace("-", "");
                        int col4Int = Convert.ToInt32(col4Hex, 16);
                        Console.Write($"{col4Int},");

                        string col5Hex = BitConverter.ToString(record, 14, 4).Replace("-", "");
                        int col5Int = Convert.ToInt32(col5Hex, 16);
                        Console.Write($"{col5Int},");

                        string col6Hex = BitConverter.ToString(record, 18, 2).Replace("-", "");
                        int col6Int = Convert.ToInt32(col6Hex, 16);
                        Console.WriteLine($"{col6Int}");
                    }
                }
                catch (Exception ex)
                {

                    return;
                }
            }
        }




        // 引数チェック
        if (args.Length < 3) { Environment.Exit(1); }

        string category = args[0]; // 1:店舗売上データ送信, 2:商品マスタ受信
        string start = args[1];
        string end = args[2];

        try
        {
            if (category == "1")
            {
                ExecuteTransmission();
            }
            else if (category == "2")
            {
                ExecuteReception();
            }
            Environment.Exit(0);
        }
        catch (Exception)
        {
            // 例外発生時は異常終了
            Environment.Exit(1);
        }


        
    }

    //店舗売上データ送信
    private static void ExecuteTransmission()
    {
        var keyFile = new PrivateKeyFile(keyPath, passphrase);
        using (var sftp = new SftpClient(server, user, keyFile))
        {
            sftp.Connect();

            // sndフォルダ内のファイルをループ処理
            foreach (var filePath in Directory.GetFiles(sndDir))
            {
                string fileName = Path.GetFileName(filePath);
                try
                {
                    using (var fs = new FileStream(filePath, FileMode.Open))
                    {
                        // リモート側の受信フォルダ(rsv)へアップロード
                        sftp.UploadFile(fs, "/D:/SystemA/rcv/" + fileName);
                    }

                    // 成功：送信済みフォルダ(archive)へ移動
                    string destPath = Path.Combine(sndArchiveDir, fileName);
                    if (System.IO.File.Exists(destPath)) System.IO.File.Delete(destPath);
                    System.IO.File.Move(filePath, destPath);
                }
                catch (Exception ex)
                {
                    // 失敗時はDB記録等の処理（ファイルはsndに残す）
                    Console.WriteLine($"送信失敗: {fileName} {ex.Message}");
                }
            }
            sftp.Disconnect();
        }
    }

    //商品マスタ受信
    private static void ExecuteReception()
    {
        var keyFile = new PrivateKeyFile(keyPath, passphrase);
        using (var sftp = new SftpClient(server, user, keyFile))
        {
            sftp.Connect();

            // 本部側の送信フォルダ(snd)から取得する想定
            var remoteFiles = sftp.ListDirectory("/D:/SystemA/snd/");
            foreach (var file in remoteFiles)
            {
                if (file.IsDirectory || file.Name.StartsWith(".")) continue;

                string localPath = Path.Combine(rcvDir, file.Name);
                try
                {
                    using (var fs = System.IO.File.Create(localPath))
                    {
                        sftp.DownloadFile(file.FullName, fs);
                    }

                    // TODO: フォーマットチェックとDB登録ロジック
                    bool isOk = true;

                    if (isOk)
                    {
                        // 成功：受信済みフォルダ(archive)へ移動
                        System.IO.File.Move(localPath, Path.Combine(rcvArchiveDir, file.Name));
                    }
                    else
                    {
                        // 異常：エラーファイルフォルダ(error)へ移動
                        System.IO.File.Move(localPath, Path.Combine(rcvErrorDir, file.Name));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"受信失敗: {file.Name} {ex.Message}");
                }
            }
            sftp.Disconnect();
        }
    }
}

   
