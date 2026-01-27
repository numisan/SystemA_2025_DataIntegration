using Renci.SshNet;
using System;
using System.Collections.Generic;
using System.Configuration;


namespace Batch.Common
{
    /// <summary>
    /// SFTP操作クラス
    /// </summary>
    public class SFTPUtil
    {
        private string SFTPServer;

        private string SFTPUser;

        private string KeyPath;

        private string PassPhrase;

        private string ShopCode;


        /// <summary>
        /// コンストラクタ
        /// </summary>
        public SFTPUtil()
        {
            SFTPServer = ConfigurationManager.AppSettings["SFTP_SERVER"];
            SFTPUser = ConfigurationManager.AppSettings["SFTP_USER"];
            KeyPath = ConfigurationManager.AppSettings["SFTP_PATH"];
            PassPhrase = ConfigurationManager.AppSettings["PASSPHRASE"];
            ShopCode = ConfigurationManager.AppSettings["SHOP_CODE"];
        }


        /// <summary>
        /// 商品マスタファイル取得
        /// </summary>
        public void GetProductMaster()
        {
            //ダウンロード元フォルダ
            string sndFolder = $@"D:\SystemA\{ShopCode}\snd";

            //ダウンロード先フォルダ
            string rcvFolder = $@"D:\SystemA\rcv";

            try
            {
                //秘密鍵の作成
                PrivateKeyFile keyFile = new PrivateKeyFile(KeyPath, PassPhrase);

                using (var sftp = new SftpClient(SFTPServer, SFTPUser, keyFile))
                {
                    //SFTP接続
                    sftp.Connect();

                    //先頭ディレクトリに移動
                    sftp.ChangeDirectory("/");

                    //リモートディレクトリのファイル一覧を取得
                    var files = sftp.ListDirectory(sndFolder);

                    foreach (var file in files)
                    {
                        //ディレクトリは除外
                        if (!file.IsDirectory && !file.IsSymbolicLink)
                        {
                            continue;
                        }


                        //ダウンロード先ファイルパス
                        string rcvFilePath = Path.Combine(rcvFolder, file.Name);

                        //ファイルダウンロード
                        using (var stream = new FileStream(rcvFilePath, FileMode.Create))
                        {
                            sftp.DownloadFile(file.FullName, stream);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                throw;
            }
        }


        /// <summary>
        /// 店舗売上データ送信
        /// </summary>
        public void PutSalesFile()
        {
            //アップロード元フォルダ
            string sndFolder = $@"D:\SystemA\snd";

            //アップロード先フォルダ
            string rcvFolder = $@"D:\SystemA\{ShopCode}\rcv";

            try
            {
                //秘密鍵の作成
                PrivateKeyFile keyFile = new PrivateKeyFile(KeyPath, PassPhrase);

                using (var sftp = new SftpClient(SFTPServer, SFTPUser, keyFile))
                {
                    //SFTP接続
                    sftp.Connect();

                    //先頭ディレクトリに移動
                    sftp.ChangeDirectory("/");

                    //リモートディレクトリのファイル一覧を取得
                    string[] files = Directory.GetFiles(sndFolder);

                    foreach (var file in files)
                    {
                        //送信ファイル名を取得
                        string sndFileName = Path.GetFileName(file);

                        //送信ファイルパスを作成
                        string sndFilePath = Path.Combine(rcvFolder, sndFileName);

                        //ファイルアップロード
                        using (var stream = new FileStream(file,FileMode.Open))
                        {
                            sftp.UploadFile(stream,sndFilePath);
                        }

                        //再送待ちのステータスを更新
                        DBUtil dB = new DBUtil();
                        dB.UpDate_Transmission(sndFileName);

                        //処理済みフォルダに移動
                        string archivePathr = Path.Combine(sndFolder, "archive", sndFileName);
                        File.Move(file, archivePath, true);
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }

        }




    }
}
