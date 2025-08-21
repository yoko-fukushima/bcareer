RESTORE DATABASE test2
FROM DISK = 'C:\data\work\backup.bak'
WITH REPLACE, RECOVERY,
MOVE N'develop4' TO 'C:\Users\杉山佑介\test2.mdf',
MOVE N'develop4_log' TO 'C:\Users\杉山佑介\test2.ldf';

-- localdbの場合、ファイルの保存先 'C:\Users\ユーザ名' 
--   ・DB名.mdf -> データベース物理ファイル
--   ・DB名_log.ldf -> トランザクションログ
-- リストアする場合は、パラメータを書き換える必要がある
--   ・バックアップ元のDB名 = develop4
--   ・リストア先のDB名 = test2
