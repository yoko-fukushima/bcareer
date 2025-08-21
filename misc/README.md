# DB

## テスト

### テスト用DB生成クエリを作成

* Microsoft SQL Server management Studio をインストールする
* DBにコネクトする
* 右クリックして Task -> Generate Scripts
* 全テーブルを指定
* Advanced -> Types of data to script を　Schema and data に変更する

### クエリを反映

* Visual Studio の　SQL Server オブジェクトエクスプローラー から　生成したクエリを実行する

## バックアップ

* バックアップ元とリストア先のDBのバージョンが異なるとリストアできない

### DBバックアップ

* バックアップ用のコマンドは misc\sql\backup.sql を参照すること

### DBリストア

* リストア用のコマンドは misc\sql\restore.sql を参照すること