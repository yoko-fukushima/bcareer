Imports System
Imports System.Data.Entity.Migrations
Imports Microsoft.VisualBasic

Namespace Migrations
    Public Partial Class Allowance_Int_To_Decimal
        Inherits DbMigration
    
        Public Overrides Sub Up()
            AlterColumn("dbo.会計連動手当", "労働基準時間", Function(c) c.Decimal(nullable := False, precision := 18, scale := 2))
            AlterColumn("dbo.会計連動手当", "時間外労働時間", Function(c) c.Decimal(nullable := False, precision := 18, scale := 2))
            AlterColumn("dbo.会計連動手当", "時間外労働時間2", Function(c) c.Decimal(nullable := False, precision := 18, scale := 2))
        End Sub
        
        Public Overrides Sub Down()
            AlterColumn("dbo.会計連動手当", "時間外労働時間2", Function(c) c.Int(nullable := False))
            AlterColumn("dbo.会計連動手当", "時間外労働時間", Function(c) c.Int(nullable := False))
            AlterColumn("dbo.会計連動手当", "労働基準時間", Function(c) c.Int(nullable := False))
        End Sub
    End Class
End Namespace
