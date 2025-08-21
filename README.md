# インストール

* IPAフォントの設定

```
1) IPAゴシックのTTCファイルをダウンロード
https://ipafont.ipa.go.jp/old/ipafont/download.html

2) 配置
App_Data/fonts/ipag.ttc
```

* 住所DBの更新

```
1) CSVをダウンロード
https://www.post.japanpost.jp/zipcode/dl/kogaki-zip.html

2) CSVのデータを変換
misc/replace_zipcode.py

3) DBに格納
BULK INSERT 住所
FROM 'C:\data\tmp\a.CSV'
WITH
(
   FIELDTERMINATOR = ',',
   ROWTERMINATOR = '\n'
);

※ エンコードをsjis
※ 改行文字"/r/n"
※ 改行文字が"\r\n"の場合でも「ROWTERMINATOR = '\n'」を指定
```

* パッケージのインストール

```
ツール->NuGET パッケージ マネージャ->パッケージ マネジャー コンソール
$  Update-Package -reinstall
```

# デプロイ

* Visual Studioの発行から実行する
* App_Data/img/employeesフォルダが存在しない場合があるため、存在しない場合は作成する

# テスト

* 「PersonnelAssessmentSystemTests」プロジェクトを実行する

# マイグレーション

* マイグレーションを作成する

```sh
Add-Migration リビジョン名(一意になるように指定)
```

* マイグレーションを適用する

```sh
Update-Database
```

* マイグレーションを指定のリビジョンまで戻す

```sh
Update-Database -TargetMigration:"リビジョン名"
```

## マイグレーション作成時の注意

* デフォルト値

```sh
# マイグレーション作成時
デフォルト値は利用しているEntityFrameworkではサポートされていないため、
マイグレーションファイルを直接編集する必要がある。

# マイグレーションをダウングレードする際
デフォルト値を持ったカラムを削除仕様とするとエラーとなるため、
ダウングレードする前にデフォルト値を手動で空にする必要がある。
```
