using System.Runtime.CompilerServices;
using static System.Net.WebRequestMethods;

using Renci.SshNet;
using System;
using System.IO;
using Batch.Common;
//using Batch.Data;
[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]


internal class Program
{   
    private const string SndDir =@"D:\SystemA\snd";// 送信フォルダ
    private const string RcvDir = @"D:\SystemA\rcv";// 受信フォルダ
    private const string ArcDir = @"D:\SystemA\rcv\archive"; // 処理済み受信フォルダ
    private const string ErrorDir = @"D:\SystemA\rcv\error";    // エラーファイルフォルダ

    
    



    private static void Main(string[] args)
    {
        //log4netの初期化
        log4net.Config.XmlConfigurator.Configure(new System.IO.FileInfo("log4net.config"));

        try
        {
            //パラメーターチェック
            if (args.Length == 0)
            {
                Log.WriteLog("処理区分のパラメータが設定されていません");
                Environment.Exit(1);
            }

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

            ///<summary>
            /// 処理区分
            /// 1:店舗売上データ送信, 2:商品マスタ受信
            /// </summary>
            string mode = args[0];
            switch (mode)
            {
                case "1";
                    //パラメータチェック
                    if (args.Length != 3)
                    {
                        Log.WriteLog("開始年月と終了弦月のパラメータが設定されていません");
                    }

                    //パラメータ妥当性チェック
                    DateTime start = DateTime.MinValue;
                    DateTime end = DateTime.MinValue;

                    if (DateTime.TryParseExact(args[1], "yyyyMM", null, System.Globalization.DateTimeStyles.None, out start) == false ||
                        DateTime.TryParseExact(args[2], "yyyyMM", null, System.Globalization.DateTimeStyles.None, out end) == false)
                    {
                        Log.WriteLog("開始年月の形式が不正です");
                        Environment.Exit(1);
                    }

                    //相関チェック
                    if (start > end)
                    {
                        Log.WriteLog($"開始年月が終了年月を超えています。({args[1]}{args[2]}");
                        Environment.Exit(1);
                    }


                    //店舗売上データ送信バッチ起動
                    SendStoreSales(start, end);

                    break;

                case "2":
                    //商品マスタ受信バッチ起動
                    ReceiveProductMaster();

                    break;

            }
        }
        catch (Exception ex)
        {
            Log.WriteLog({ex.ToString});
            Enviroment.Exit(1);
        }
    }//Main



    //店舗売上データ送信
    private static void SendStoreSales(DateTime _Start, DateTime _End)
    {
        //各クラスのインスタンス作成
        DBUtil db = new DBUtil();
        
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
    private static void ReceiveProductMaster()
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

   
